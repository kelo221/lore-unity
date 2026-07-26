using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    internal enum LoreWindowTab
    {
        Changes,
        Branches,
        History,
        Locks,
        Connections,
        CompareMerge
    }

    public sealed partial class LoreManagementWindow : EditorWindow
    {
        private const string UxmlPath =
            "Packages/com.kelo221.lore-editor/Editor/UI/Resources/LoreManagementWindow.uxml";
        private const string UssPath =
            "Packages/com.kelo221.lore-editor/Editor/UI/Resources/LoreManagementWindow.uss";

        internal static Func<ILoreEditorClient> ClientFactory =
            () => new LoreEditorClient();

        [SerializeField] private LoreWindowTab selectedTab;
        [SerializeField] private string selectedFilePath = string.Empty;
        [SerializeField] private string selectedBranchName = string.Empty;
        [SerializeField] private string selectedRevision = string.Empty;
        [SerializeField] private string selectedLockPath = string.Empty;

        private readonly Dictionary<LoreWindowTab, ToolbarButton> tabButtons =
            new Dictionary<LoreWindowTab, ToolbarButton>();
        private ILoreEditorClient client;
        private LoreEditorSettings settings;
        private LoreRepositorySnapshot snapshot;
        private VisualElement content;
        private VisualElement operationArea;
        private TextField repositoryField;
        private Label statusLabel;
        private ProgressBar progress;
        private VisualElement errorBox;
        private Label errorLabel;
        private TextField errorDetails;
        private bool mutationActive;
        private readonly LoreStaleOperationGuard staleGuard =
            new LoreStaleOperationGuard();
        private bool windowAlive;

        [MenuItem("Window/Version Control/Lore")]
        public static void Open()
        {
            var window = GetWindow<LoreManagementWindow>();
            window.titleContent = new GUIContent("Lore");
            window.minSize = new Vector2(420f, 280f);
            window.Show();
        }

        public void CreateGUI()
        {
            windowAlive = true;
            staleGuard.Invalidate();
            settings = new LoreEditorSettings();
            client = ClientFactory();
            client.ProgressChanged += OnClientProgress;

            rootVisualElement.Clear();
            var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            if (tree != null)
                tree.CloneTree(rootVisualElement);
            else
                rootVisualElement.Add(new VisualElement { name = "lore-root" });

            var style = AssetDatabase.LoadAssetAtPath<StyleSheet>(UssPath);
            if (style != null)
                rootVisualElement.styleSheets.Add(style);

            var root = rootVisualElement.Q<VisualElement>("lore-root");
            root.AddToClassList("lore-root");
            BuildHeader(root);
            BuildTabs(root);

            errorBox = BuildErrorBox();
            errorBox.style.display = DisplayStyle.None;
            root.Add(errorBox);

            operationArea = new VisualElement();
            operationArea.AddToClassList("lore-content");
            operationArea.AddToClassList("lore-grow");
            content = operationArea;
            root.Add(operationArea);
            BuildStatus(root);

            var detected = DetectInitialRepository();
            SetRepository(detected, false);
            SelectTab(selectedTab);
        }

        private void OnDisable()
        {
            windowAlive = false;
            staleGuard.Invalidate();
            if (client != null)
                client.ProgressChanged -= OnClientProgress;
        }

        private void BuildHeader(VisualElement root)
        {
            var header = new VisualElement();
            header.AddToClassList("lore-header");
            var row = new VisualElement();
            row.AddToClassList("lore-repository-row");
            repositoryField = new TextField("Repository");
            repositoryField.isReadOnly = true;
            repositoryField.AddToClassList("lore-repository-field");
            row.Add(repositoryField);

            var recent = new ToolbarMenu { text = "Recent" };
            var recentPaths = settings.Data.RecentRepositories;
            for (var i = 0; i < recentPaths.Count; i++)
            {
                var path = recentPaths[i];
                recent.menu.AppendAction(path, _ => SetRepository(path, true));
            }
            row.Add(recent);
            row.Add(new Button(BrowseRepository) { text = "Browse..." });
            header.Add(row);
            root.Add(header);
        }

        private void BuildTabs(VisualElement root)
        {
            var tabs = new VisualElement();
            tabs.AddToClassList("lore-tabs");
            AddTabButton(tabs, LoreWindowTab.Changes, "Changes");
            AddTabButton(tabs, LoreWindowTab.Branches, "Branches");
            AddTabButton(tabs, LoreWindowTab.History, "History");
            AddTabButton(tabs, LoreWindowTab.Locks, "Locks");
            AddTabButton(tabs, LoreWindowTab.Connections, "Connections");
            AddTabButton(tabs, LoreWindowTab.CompareMerge, "Compare & Merge");
            root.Add(tabs);
        }

        private void AddTabButton(
            VisualElement parent,
            LoreWindowTab tab,
            string text)
        {
            var button = new ToolbarButton(() => SelectTab(tab)) { text = text };
            button.AddToClassList("lore-tab-button");
            tabButtons[tab] = button;
            parent.Add(button);
        }

        private void BuildStatus(VisualElement root)
        {
            var footer = new VisualElement();
            footer.AddToClassList("lore-status");
            statusLabel = new Label("Ready");
            statusLabel.AddToClassList("lore-status-label");
            progress = new ProgressBar
            {
                lowValue = 0f,
                highValue = 100f,
                value = 50f
            };
            progress.style.width = 180f;
            progress.style.display = DisplayStyle.None;
            footer.Add(statusLabel);
            footer.Add(progress);
            root.Add(footer);
        }

        private VisualElement BuildErrorBox()
        {
            var box = new VisualElement();
            box.AddToClassList("lore-error");
            errorLabel = new Label();
            box.Add(errorLabel);
            var details = new Foldout { text = "Details" };
            errorDetails = new TextField
            {
                multiline = true,
                isReadOnly = true
            };
            errorDetails.style.height = 90f;
            details.Add(errorDetails);
            box.Add(details);
            return box;
        }

        private string DetectInitialRepository()
        {
            var configured = settings.Data.ActiveRepository;
            if (LoreEditorUtilities.IsRepository(configured))
                return configured;

            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            return LoreEditorUtilities.FindRepositoryRoot(projectRoot);
        }

        private void BrowseRepository()
        {
            var start = string.IsNullOrWhiteSpace(repositoryField.value)
                ? Directory.GetParent(Application.dataPath)?.FullName
                : repositoryField.value;
            var selected = EditorUtility.OpenFolderPanel(
                "Select Lore working tree",
                start,
                string.Empty);
            if (string.IsNullOrWhiteSpace(selected))
                return;

            var root = LoreEditorUtilities.FindRepositoryRoot(selected);
            if (string.IsNullOrWhiteSpace(root))
            {
                ShowError(
                    "The selected folder is not inside a Lore working tree.",
                    "Expected .lore/config.toml in the folder or a parent.");
                return;
            }
            SetRepository(root, true);
        }

        private void SetRepository(string repositoryPath, bool remember)
        {
            repositoryPath = repositoryPath ?? string.Empty;
            repositoryField.value = repositoryPath;
            if (remember && LoreEditorUtilities.IsRepository(repositoryPath))
                settings.SetActiveRepository(repositoryPath);

            snapshot = null;
            staleGuard.Invalidate();
            SelectTab(selectedTab);
        }

        private void SelectTab(LoreWindowTab tab)
        {
            selectedTab = tab;
            foreach (var pair in tabButtons)
            {
                pair.Value.EnableInClassList(
                    "lore-tab-button--active",
                    pair.Key == tab);
            }

            if (content == null)
                return;
            content.Clear();
            ClearError();
            switch (tab)
            {
                case LoreWindowTab.Changes:
                    BuildChangesTab();
                    break;
                case LoreWindowTab.Branches:
                    BuildBranchesTab();
                    break;
                case LoreWindowTab.History:
                    BuildHistoryTab();
                    break;
                case LoreWindowTab.Locks:
                    BuildLocksTab();
                    break;
                case LoreWindowTab.Connections:
                    BuildConnectionsTab();
                    break;
                case LoreWindowTab.CompareMerge:
                    BuildCompareMergeTab();
                    break;
            }
        }

        private bool HasRepository()
        {
            if (LoreEditorUtilities.IsRepository(repositoryField.value))
                return true;
            ShowError(
                "Select a Lore working tree to use this tab.",
                "A Lore working tree contains .lore/config.toml.");
            return false;
        }

        private async void RunRead<T>(
            string operationName,
            Func<Task<T>> operation,
            Action<T> apply)
        {
            var version = staleGuard.Begin();
            SetOperation(operationName, false);
            try
            {
                var result = await operation();
                if (!windowAlive || !staleGuard.IsCurrent(version))
                    return;
                apply(result);
                ClearError();
                statusLabel.text = operationName + " complete";
            }
            catch (Exception exception)
            {
                if (windowAlive && staleGuard.IsCurrent(version))
                    ShowException(exception);
            }
            finally
            {
                if (windowAlive && staleGuard.IsCurrent(version))
                    ClearOperation(false);
            }
        }

        private async void RunMutation(
            string operationName,
            Func<Task> operation,
            Action onComplete = null)
        {
            var version = staleGuard.Begin();
            mutationActive = true;
            SetOperation(operationName, true);
            try
            {
                await operation();
                if (!windowAlive || !staleGuard.IsCurrent(version))
                    return;
                mutationActive = false;
                ClearOperation(true);
                ClearError();
                statusLabel.text = operationName + " complete";
                onComplete?.Invoke();
            }
            catch (Exception exception)
            {
                if (windowAlive && staleGuard.IsCurrent(version))
                    ShowException(exception);
            }
            finally
            {
                if (windowAlive && staleGuard.IsCurrent(version) && mutationActive)
                {
                    mutationActive = false;
                    ClearOperation(true);
                }
            }
        }

        private void SetOperation(string name, bool mutation)
        {
            statusLabel.text = name + "...";
            progress.title = name;
            progress.style.display = DisplayStyle.Flex;
            if (mutation)
                operationArea.SetEnabled(false);
        }

        private void ClearOperation(bool mutation)
        {
            progress.style.display = DisplayStyle.None;
            if (mutation)
                operationArea.SetEnabled(true);
        }

        private void OnClientProgress(string message)
        {
            EditorApplication.delayCall += () =>
            {
                if (!windowAlive || string.IsNullOrWhiteSpace(message))
                    return;
                statusLabel.text = message;
                progress.title = message;
            };
        }

        private void ShowException(Exception exception)
        {
            var operationException = exception as LoreOperationException;
            var userMessage = operationException != null
                ? operationException.UserMessage
                : LoreEditorUtilities.FriendlyError(exception);
            ShowError(userMessage, exception.ToString());
            statusLabel.text = "Lore operation failed";
        }

        private void ShowError(string message, string details)
        {
            errorLabel.text = message;
            errorDetails.value = details ?? string.Empty;
            errorBox.style.display = DisplayStyle.Flex;
        }

        private void ClearError()
        {
            if (errorBox == null)
                return;
            errorBox.style.display = DisplayStyle.None;
            errorLabel.text = string.Empty;
            errorDetails.value = string.Empty;
        }

        private static Label CellLabel()
        {
            return new Label
            {
                style =
                {
                    unityTextAlign = TextAnchor.MiddleLeft,
                    overflow = Overflow.Hidden
                }
            };
        }

        private static void BindLabel(VisualElement element, string text)
        {
            ((Label)element).text = text ?? string.Empty;
        }

        private static string ShortHash(string value)
        {
            return !string.IsNullOrEmpty(value) && value.Length > 12
                ? value.Substring(0, 12)
                : value ?? string.Empty;
        }

        internal LoreWindowTab SelectedTabForTests => selectedTab;
        internal bool MutationActiveForTests => mutationActive;
        internal bool OperationAreaEnabledForTests =>
            operationArea != null && operationArea.enabledSelf;

        internal void SelectTabForTests(LoreWindowTab tab)
        {
            SelectTab(tab);
        }

        internal void RunMutationForTests(Func<Task> operation)
        {
            RunMutation("Test mutation", operation);
        }
    }
}
