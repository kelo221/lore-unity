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
        private LoreMergePlanService mergePlanService;
        private LoreEditorSettings settings;
        private LoreRepositorySnapshot snapshot;
        private VisualElement content;
        private VisualElement operationArea;
        private VisualElement navigationArea;
        private TextField repositoryField;
        private Label statusLabel;
        private ProgressBar progress;
        private VisualElement errorBox;
        private Label errorLabel;
        private TextField errorDetails;
        private bool mutationActive;
        private LoreOperationSessionManager operationSessions;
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
            operationSessions?.CancelAll();
            operationSessions = new LoreOperationSessionManager();
            mutationActive = false;
            settings = new LoreEditorSettings();
            if (client != null)
                client.ProgressChanged -= OnClientProgress;
            client = ClientFactory();
            client.ProgressChanged += OnClientProgress;
            mergePlanService = new LoreMergePlanService(client);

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
            navigationArea = new VisualElement();
            BuildHeader(navigationArea);
            BuildTabs(navigationArea);
            root.Add(navigationArea);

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
            operationSessions?.CancelAll();
            mutationActive = false;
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
            if (mutationActive)
                return;

            repositoryPath = repositoryPath ?? string.Empty;
            repositoryField.value = repositoryPath;
            if (remember && LoreEditorUtilities.IsRepository(repositoryPath))
                settings.SetActiveRepository(repositoryPath);

            snapshot = null;
            InvalidateMergePlan();
            SelectTab(selectedTab);
        }

        private void SelectTab(LoreWindowTab tab)
        {
            if (mutationActive)
                return;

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

        private void RunRead<T>(
            string operationName,
            Func<Task<T>> operation,
            Action<T> apply)
        {
            _ = RunReadAsync(operationName, operation, apply);
        }

        private async Task RunReadAsync<T>(
            string operationName,
            Func<Task<T>> operation,
            Action<T> apply)
        {
            var sessions = operationSessions;
            if (sessions == null)
                return;

            var repositoryPath = repositoryField?.value ?? string.Empty;
            var session = await sessions.BeginReadAsync(
                repositoryPath,
                operationName);
            if (session == null)
                return;

            SetOperation(operationName, false);
            try
            {
                var result = await operation();
                if (!IsCurrentSession(sessions, session))
                    return;
                apply(result);
                ClearError();
                statusLabel.text = operationName + " complete";
            }
            catch (Exception exception)
            {
                if (IsCurrentSession(sessions, session))
                    ShowException(exception);
            }
            finally
            {
                var wasCurrent = IsCurrentSession(sessions, session);
                sessions.Complete(session);
                if (wasCurrent)
                    ClearOperation(false);
            }
        }

        private void RunMutation(
            string operationName,
            Func<Task> operation,
            Action onComplete = null)
        {
            _ = RunMutationAsync(operationName, operation, onComplete);
        }

        private async Task RunMutationAsync(
            string operationName,
            Func<Task> operation,
            Action onComplete = null)
        {
            var sessions = operationSessions;
            if (sessions == null)
                return;

            mutationActive = true;
            SetMutationUiLocked(true);
            var repositoryPath = repositoryField?.value ?? string.Empty;
            var session = await sessions.BeginMutationAsync(
                repositoryPath,
                operationName);
            if (session == null)
            {
                if (windowAlive &&
                    ReferenceEquals(operationSessions, sessions))
                {
                    mutationActive = sessions.HasMutation;
                    SetMutationUiLocked(mutationActive);
                }
                return;
            }

            var succeeded = false;
            SetOperation(operationName, true);
            try
            {
                await operation();
                if (!IsCurrentSession(sessions, session))
                    return;
                ClearError();
                statusLabel.text = operationName + " complete";
                succeeded = true;
            }
            catch (Exception exception)
            {
                if (IsCurrentSession(sessions, session))
                    ShowException(exception);
            }
            finally
            {
                var wasCurrent = IsCurrentSession(sessions, session);
                sessions.Complete(session);
                if (windowAlive &&
                    ReferenceEquals(operationSessions, sessions))
                {
                    mutationActive = sessions.HasMutation;
                    SetMutationUiLocked(mutationActive);
                    if (wasCurrent)
                        ClearOperation(false);
                }
            }

            if (succeeded && windowAlive)
                onComplete?.Invoke();
        }

        private void SetOperation(string name, bool mutation)
        {
            statusLabel.text = name + "...";
            progress.title = name;
            progress.style.display = DisplayStyle.Flex;
            if (mutation)
                SetMutationUiLocked(true);
        }

        private void ClearOperation(bool mutation)
        {
            progress.style.display = DisplayStyle.None;
            if (mutation)
                SetMutationUiLocked(false);
        }

        private void SetMutationUiLocked(bool locked)
        {
            navigationArea?.SetEnabled(!locked);
            operationArea?.SetEnabled(!locked);
        }

        private void OnClientProgress(string message)
        {
            var sessions = operationSessions;
            var sessionId = sessions?.ActiveSessionId ?? 0;
            if (sessionId == 0)
                return;
            EditorApplication.delayCall += () =>
            {
                ApplyProgress(sessions, sessionId, message);
            };
        }

        private bool ApplyProgress(long sessionId, string message)
        {
            return ApplyProgress(operationSessions, sessionId, message);
        }

        private bool ApplyProgress(
            LoreOperationSessionManager sessions,
            long sessionId,
            string message)
        {
            if (!windowAlive ||
                sessions == null ||
                !ReferenceEquals(operationSessions, sessions) ||
                string.IsNullOrWhiteSpace(message) ||
                !sessions.IsActive(sessionId))
            {
                return false;
            }
            statusLabel.text = message;
            progress.title = message;
            return true;
        }

        private bool IsCurrentSession(
            LoreOperationSessionManager sessions,
            LoreOperationSession session)
        {
            return windowAlive &&
                ReferenceEquals(operationSessions, sessions) &&
                sessions.IsActive(session);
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
        internal bool NavigationEnabledForTests =>
            navigationArea != null && navigationArea.enabledSelf;
        internal string RepositoryForTests => repositoryField?.value ?? string.Empty;
        internal long ActiveOperationIdForTests =>
            operationSessions?.ActiveSessionId ?? 0;

        internal void SelectTabForTests(LoreWindowTab tab)
        {
            SelectTab(tab);
        }

        internal Task RunMutationForTests(Func<Task> operation)
        {
            return RunMutationAsync("Test mutation", operation);
        }

        internal Task RunReadForTests(Func<Task<int>> operation)
        {
            return RunReadAsync("Test read", operation, _ => { });
        }

        internal void SetRepositoryForTests(string repositoryPath)
        {
            SetRepository(repositoryPath, false);
        }

        internal bool ApplyProgressForTests(long sessionId, string message)
        {
            return ApplyProgress(sessionId, message);
        }
    }
}
