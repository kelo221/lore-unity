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
        [SerializeField] private string changesFilterState = string.Empty;
        [SerializeField] private string commitSummaryState = string.Empty;
        [SerializeField] private string commitDescriptionState = string.Empty;
        [SerializeField] private float changesSidebarWidth = 336f;

        private readonly Dictionary<LoreWindowTab, ToolbarButton> tabButtons =
            new Dictionary<LoreWindowTab, ToolbarButton>();
        private ILoreEditorClient client;
        private LoreMergePlanService mergePlanService;
        private LoreEditorSettings settings;
        private LoreRepositorySnapshot snapshot;
        private LoreProjectRepositoryContext projectContext;
        private VisualElement root;
        private VisualElement content;
        private VisualElement operationArea;
        private VisualElement navigationArea;
        private VisualElement topCommandBar;
        private Label projectNameLabel;
        private Label repositoryNameLabel;
        private Label branchNameLabel;
        private Label revisionNameLabel;
        private Button syncButton;
        private Button pushButton;
        private Label statusLabel;
        private ProgressBar progress;
        private VisualElement errorBox;
        private Label errorLabel;
        private TextField errorDetails;
        private bool mutationActive;
        private LoreOperationSessionManager operationSessions;
        private bool windowAlive;
        private bool compactLayout;
        private bool pendingLayoutRebuild;

        private string RepositoryPath =>
            projectContext?.RepositoryRoot ?? string.Empty;

        [MenuItem("Window/Version Control/Lore")]
        public static void Open()
        {
            var window = GetWindow<LoreManagementWindow>();
            window.titleContent = new GUIContent("Lore");
            window.minSize = new Vector2(620f, 360f);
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
            var activeProfile = settings.ActiveProfile;
            client.ConfigureAuthentication(
                activeProfile?.BrokerAuthUrl,
                activeProfile?.SelectedUserId,
                activeProfile?.TrustedLoginHost);
            mergePlanService = new LoreMergePlanService(client);
            projectContext = LoreProjectRepositoryContext.Resolve(
                Directory.GetParent(Application.dataPath)?.FullName ??
                Application.dataPath);
            compactLayout = position.width > 0f && position.width < 760f;

            rootVisualElement.Clear();
            tabButtons.Clear();
            var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            if (tree != null)
                tree.CloneTree(rootVisualElement);
            else
                rootVisualElement.Add(new VisualElement { name = "lore-root" });

            var style = AssetDatabase.LoadAssetAtPath<StyleSheet>(UssPath);
            if (style != null)
                rootVisualElement.styleSheets.Add(style);

            root = rootVisualElement.Q<VisualElement>("lore-root");
            root.AddToClassList("lore-root");
            root.EnableInClassList(
                "lore-theme--dark",
                EditorGUIUtility.isProSkin);
            root.EnableInClassList(
                "lore-theme--light",
                !EditorGUIUtility.isProSkin);
            root.EnableInClassList("lore-compact", compactLayout);

            topCommandBar = root.Q<VisualElement>("top-command-bar");
            navigationArea = root.Q<VisualElement>("workflow-navigation");
            operationArea = root.Q<VisualElement>("content");
            content = operationArea;
            projectNameLabel = root.Q<Label>("project-name");
            repositoryNameLabel = root.Q<Label>("repository-name");
            branchNameLabel = root.Q<Label>("branch-name");
            revisionNameLabel = root.Q<Label>("revision-name");
            syncButton = root.Q<Button>("sync-button");
            pushButton = root.Q<Button>("push-button");
            statusLabel = root.Q<Label>("status-label");
            progress = root.Q<ProgressBar>("operation-progress");
            progress.style.display = DisplayStyle.None;
            syncButton.clicked += Sync;
            pushButton.clicked += PushCurrentBranch;
            root.Q<VisualElement>("branch-tile")
                .RegisterCallback<ClickEvent>(_ => SelectTab(LoreWindowTab.Branches));
            root.Q<VisualElement>("project-tile")
                .RegisterCallback<ClickEvent>(_ => EditorUtility.RevealInFinder(
                    projectContext.IsRepository
                        ? projectContext.RepositoryRoot
                        : projectContext.ProjectRoot));

            BuildTabs(navigationArea);
            UpdateProjectHeader();

            errorBox = BuildErrorBox();
            errorBox.style.display = DisplayStyle.None;
            root.Q<VisualElement>("error-slot").Add(errorBox);

            root.RegisterCallback<GeometryChangedEvent>(OnRootGeometryChanged);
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

        private void BuildTabs(VisualElement root)
        {
            root.Clear();
            AddTabButton(root, LoreWindowTab.Changes, "Changes");
            AddTabButton(root, LoreWindowTab.History, "History");
            AddTabButton(root, LoreWindowTab.Branches, "Branches");
            AddTabButton(root, LoreWindowTab.CompareMerge, "Compare & Merge");
            AddTabButton(root, LoreWindowTab.Locks, "Locks");
            AddTabButton(root, LoreWindowTab.Connections, "Connections");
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

        private VisualElement BuildErrorBox()
        {
            var box = new VisualElement();
            box.AddToClassList("lore-error");
            errorLabel = new Label();
            box.Add(errorLabel);
            var details = new Foldout
            {
                text = "Details",
                value = false
            };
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
            if (!projectContext.IsRepository &&
                tab != LoreWindowTab.Connections)
            {
                BuildProjectOnboarding();
                return;
            }
            if (projectContext.IsRepository &&
                snapshot == null &&
                tab != LoreWindowTab.Changes)
            {
                var loading = new Label("Loading project status…");
                loading.AddToClassList("lore-empty-state");
                content.Add(loading);
                var repositoryPath = RepositoryPath;
                RunRead(
                    "Loading project status",
                    () => client.GetStatusAsync(repositoryPath, false),
                    result =>
                    {
                        snapshot = result;
                        UpdateProjectHeader();
                        SelectTab(tab);
                    });
                return;
            }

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
            if (projectContext != null && projectContext.IsRepository)
                return true;
            ShowError(
                "This Unity project is not a Lore working tree.",
                "Create a Lore repository for the open Unity project first.");
            return false;
        }

        private void UpdateProjectHeader()
        {
            projectNameLabel.text = projectContext.ProjectName;
            if (projectContext.IsRepository)
            {
                repositoryNameLabel.text =
                    projectContext.RepositoryName +
                    (projectContext.ProjectRelativePath == "."
                        ? string.Empty
                        : "  ·  " + projectContext.ProjectRelativePath);
            }
            else
            {
                repositoryNameLabel.text = "Not initialized";
            }

            branchNameLabel.text = snapshot?.BranchName ?? "—";
            revisionNameLabel.text = snapshot == null
                ? (projectContext.IsRepository
                    ? "Status not loaded"
                    : "No Lore working tree")
                : "Revision " + snapshot.RevisionNumber;
            syncButton.SetEnabled(
                projectContext.IsRepository && !mutationActive);
            pushButton.SetEnabled(
                projectContext.IsRepository &&
                !mutationActive &&
                snapshot != null &&
                snapshot.LocalAhead);
        }

        private void OnRootGeometryChanged(GeometryChangedEvent change)
        {
            var compact = change.newRect.width < 760f;
            if (compact == compactLayout)
                return;

            compactLayout = compact;
            root.EnableInClassList("lore-compact", compactLayout);
            if (mutationActive)
            {
                pendingLayoutRebuild = true;
                return;
            }
            SelectTab(selectedTab);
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

            var repositoryPath = RepositoryPath;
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
            var repositoryPath = RepositoryPath;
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
                    UpdateProjectHeader();
                    if (!mutationActive && pendingLayoutRebuild)
                    {
                        pendingLayoutRebuild = false;
                        SelectTab(selectedTab);
                    }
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
            topCommandBar?.SetEnabled(!locked);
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
            var details = exception.ToString();
            if (operationException != null)
            {
                if (operationException.ErrorCode != 0)
                    details += "\nLore error code: " + operationException.ErrorCode;
                if (operationException.ErrorCategory != 0)
                    details += "\nLore error category: " +
                        operationException.ErrorCategory;
                if (!string.IsNullOrWhiteSpace(operationException.CorrelationId))
                    details += "\nCorrelation ID: " +
                        operationException.CorrelationId;
                for (var i = 0; i < operationException.Details.Count; i++)
                    details += "\n" + operationException.Details[i];
            }
            ShowError(
                LoreSecretRedactor.Redact(userMessage),
                LoreSecretRedactor.Redact(details));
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

        private static VisualElement CreatePageHeader(string title)
        {
            var header = new VisualElement();
            header.AddToClassList("lore-page-header");
            var label = new Label(title);
            label.AddToClassList("lore-page-title");
            header.Add(label);
            var spacer = new VisualElement();
            spacer.AddToClassList("lore-grow");
            header.Add(spacer);
            return header;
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
        internal string RepositoryForTests => RepositoryPath;
        internal bool CompactLayoutForTests => compactLayout;
        internal bool DarkThemeForTests =>
            root != null && root.ClassListContains("lore-theme--dark");
        internal string CommitSummaryForTests => commitSummaryState;
        internal string CommitDescriptionForTests => commitDescriptionState;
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
            if (mutationActive)
                return;
            projectContext = LoreProjectRepositoryContext.Resolve(repositoryPath);
            snapshot = null;
            InvalidateMergePlan();
            UpdateProjectHeader();
            SelectTab(selectedTab);
        }

        internal void SetCompactLayoutForTests(bool compact)
        {
            compactLayout = compact;
            root?.EnableInClassList("lore-compact", compact);
        }

        internal void SetCommitDraftForTests(string summary, string description)
        {
            commitSummaryState = summary ?? string.Empty;
            commitDescriptionState = description ?? string.Empty;
        }

        internal bool ApplyProgressForTests(long sessionId, string message)
        {
            return ApplyProgress(sessionId, message);
        }
    }
}
