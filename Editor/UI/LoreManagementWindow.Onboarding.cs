using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    internal enum LoreOnboardingAction
    {
        None,
        TestConnection,
        SignIn,
        ChooseAccount,
        ManageConnections
    }

    internal sealed class LoreOnboardingPresentation
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string ActionLabel { get; set; } = string.Empty;
        public string ToneClass { get; set; } =
            "lore-onboarding-status--pending";
        public LoreOnboardingAction Action { get; set; }
        public bool CanCreate { get; set; }
    }

    internal static class LoreOnboardingPresenter
    {
        public static LoreOnboardingPresentation Present(
            LoreServerProfile profile,
            LoreConnectionResult connection)
        {
            if (profile == null)
            {
                return new LoreOnboardingPresentation
                {
                    Title = "Add a Lore server",
                    Message =
                        "Create a server profile before initializing this Unity project.",
                    ActionLabel = "Add Server",
                    Action = LoreOnboardingAction.ManageConnections
                };
            }

            if (connection == null ||
                !string.Equals(
                    connection.Endpoint,
                    profile.Endpoint,
                    StringComparison.OrdinalIgnoreCase))
            {
                return new LoreOnboardingPresentation
                {
                    Title = "Test " + profile.Name,
                    Message = string.IsNullOrWhiteSpace(profile.SelectedUserId)
                        ? "Verify that the server is reachable. If sign-in is required, " +
                          "the next action will guide you through it."
                        : "A Lore account is selected. Verify the server and account " +
                          "before creating the repository.",
                    ActionLabel = "Test Server",
                    Action = LoreOnboardingAction.TestConnection
                };
            }

            switch (connection.State)
            {
                case LoreConnectionState.Unreachable:
                    return new LoreOnboardingPresentation
                    {
                        Title = "Server unavailable",
                        Message = string.IsNullOrWhiteSpace(connection.Message)
                            ? "Lore could not reach this server. Check its endpoint or " +
                              "choose another profile."
                            : connection.Message + " Check the endpoint or choose " +
                              "another profile.",
                        ActionLabel = "Try Again",
                        Action = LoreOnboardingAction.TestConnection,
                        ToneClass = "lore-onboarding-status--error"
                    };
                case LoreConnectionState.ReachableAuthenticationNotConfigured:
                case LoreConnectionState.ReachableSignedOut:
                    return new LoreOnboardingPresentation
                    {
                        Title = "Server reachable — sign-in required",
                        Message =
                            "Sign in with a Lore account to continue. Credentials stay " +
                            "in Lore's credential store and are not saved in Unity.",
                        ActionLabel = "Sign In",
                        Action = LoreOnboardingAction.SignIn,
                        ToneClass = "lore-onboarding-status--warning"
                    };
                case LoreConnectionState.AccountSelectionRequired:
                    return new LoreOnboardingPresentation
                    {
                        Title = "Choose a Lore account",
                        Message =
                            "More than one cached account can use this server. Select " +
                            "the account for this profile, then return here.",
                        ActionLabel = "Choose Account",
                        Action = LoreOnboardingAction.ChooseAccount,
                        ToneClass = "lore-onboarding-status--warning"
                    };
                case LoreConnectionState.AuthenticatedUnauthorized:
                    return new LoreOnboardingPresentation
                    {
                        Title = "Repository access required",
                        Message =
                            "The selected account is signed in but cannot access " +
                            "repositories on this Lore server. Choose another account " +
                            "or ask the server administrator for access.",
                        ActionLabel = "Review Account",
                        Action = LoreOnboardingAction.ChooseAccount,
                        ToneClass = "lore-onboarding-status--error"
                    };
                case LoreConnectionState.Ready:
                    var identity = !string.IsNullOrWhiteSpace(connection.UserName)
                        ? connection.UserName
                        : connection.UserId;
                    return new LoreOnboardingPresentation
                    {
                        Title = string.IsNullOrWhiteSpace(identity)
                            ? "Lore server ready"
                            : "Connected as " + identity,
                        Message =
                            "The server and account are ready. Review the repository " +
                            "details below, then create it for this Unity project.",
                        Action = LoreOnboardingAction.None,
                        CanCreate = true,
                        ToneClass = "lore-onboarding-status--ready"
                    };
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(connection.State),
                        connection.State,
                        "Unsupported Lore connection state.");
            }
        }
    }

    public sealed partial class LoreManagementWindow
    {
        private const string OnboardingPendingClass =
            "lore-onboarding-status--pending";
        private const string OnboardingWarningClass =
            "lore-onboarding-status--warning";
        private const string OnboardingErrorClass =
            "lore-onboarding-status--error";
        private const string OnboardingReadyClass =
            "lore-onboarding-status--ready";

        private readonly List<LoreServerProfile> onboardingProfiles =
            new List<LoreServerProfile>();
        private PopupField<string> onboardingProfile;
        private TextField onboardingRepositoryUrl;
        private TextField onboardingDescription;
        private TextField onboardingIdentity;
        private Label onboardingEndpoint;
        private Label onboardingConnectionTitle;
        private Label onboardingConnectionState;
        private VisualElement onboardingConnectionPanel;
        private Button onboardingNextAction;
        private Button onboardingCreateButton;
        private LoreConnectionResult onboardingConnectionResult;
        private string onboardingConnectionEndpoint = string.Empty;

        private void BuildProjectOnboarding()
        {
            var page = new VisualElement();
            page.AddToClassList("lore-onboarding");

            var title = new Label("Set up Lore for this Unity project");
            title.AddToClassList("lore-page-title");
            page.Add(title);

            var description = new Label(
                "Choose a server, connect a Lore account when required, and " +
                "then create the repository for the open Unity project.");
            description.AddToClassList("lore-page-description");
            page.Add(description);

            var card = new VisualElement();
            card.AddToClassList("lore-card");
            card.AddToClassList("lore-onboarding-card");

            AddOnboardingStepHeader(card, "1", "Choose a server");
            onboardingProfiles.Clear();
            onboardingProfiles.AddRange(settings.Data.Profiles);
            var profileChoices = new List<string>();
            var selectedIndex = 0;
            for (var i = 0; i < onboardingProfiles.Count; i++)
            {
                var profile = onboardingProfiles[i];
                profileChoices.Add(profile.Name);
                if (profile.Id == settings.Data.ActiveProfileId)
                    selectedIndex = i;
            }

            onboardingProfile = new PopupField<string>(
                "Server profile",
                profileChoices,
                selectedIndex);
            onboardingProfile.RegisterValueChangedCallback(_ =>
            {
                var index = onboardingProfile.index;
                if (index < 0 || index >= onboardingProfiles.Count)
                    return;
                var selected = onboardingProfiles[index];
                settings.SetActiveProfile(selected.Id);
                client.ConfigureAuthentication(
                    selected.BrokerAuthUrl,
                    selected.SelectedUserId,
                    selected.TrustedLoginHost);
                onboardingRepositoryUrl.SetValueWithoutNotify(
                    projectContext.DefaultRepositoryUrl(selected));
                onboardingIdentity.SetValueWithoutNotify(selected.SelectedUserId);
                onboardingEndpoint.text = selected.Endpoint;
                onboardingConnectionResult = null;
                onboardingConnectionEndpoint = selected.Endpoint;
                UpdateOnboardingPresentation();
            });
            card.Add(onboardingProfile);

            onboardingEndpoint = new Label(
                settings.ActiveProfile?.Endpoint ?? "No server selected");
            onboardingEndpoint.AddToClassList("lore-onboarding-endpoint");
            card.Add(onboardingEndpoint);

            AddOnboardingStepHeader(card, "2", "Connect and sign in");
            onboardingConnectionPanel = new VisualElement();
            onboardingConnectionPanel.AddToClassList("lore-onboarding-status");
            onboardingConnectionTitle = new Label();
            onboardingConnectionTitle.AddToClassList(
                "lore-onboarding-status-title");
            onboardingConnectionPanel.Add(onboardingConnectionTitle);
            onboardingConnectionState = new Label();
            onboardingConnectionState.AddToClassList(
                "lore-onboarding-status-message");
            onboardingConnectionPanel.Add(onboardingConnectionState);
            card.Add(onboardingConnectionPanel);

            var connectionActions = new VisualElement();
            connectionActions.AddToClassList("lore-toolbar");
            onboardingNextAction = new Button(RunOnboardingNextAction);
            onboardingNextAction.AddToClassList("lore-primary-button");
            onboardingNextAction.AddToClassList("lore-onboarding-next-action");
            connectionActions.Add(onboardingNextAction);
            connectionActions.Add(new Button(OpenOnboardingConnections)
            {
                text = "Connections..."
            });
            card.Add(connectionActions);

            AddOnboardingStepHeader(card, "3", "Create the project repository");
            onboardingRepositoryUrl = new TextField("Repository URL")
            {
                value = projectContext.DefaultRepositoryUrl(settings.ActiveProfile)
            };
            card.Add(onboardingRepositoryUrl);

            onboardingDescription = new TextField("Description")
            {
                value = projectContext.ProjectName + " Unity project"
            };
            card.Add(onboardingDescription);

            onboardingIdentity = new TextField("Identity (optional)")
            {
                value = settings.ActiveProfile?.SelectedUserId ?? string.Empty
            };
            onboardingIdentity.tooltip =
                "Leave blank to use the selected Lore account. On protected " +
                "servers, an explicit value must be the Lore user ID. Tokens " +
                "remain in Lore's credential store.";
            card.Add(onboardingIdentity);

            var repositoryNotice = new Label(
                "Creating the repository adds .lore/config.toml to this project. " +
                "Existing files are not staged or committed automatically.");
            repositoryNotice.AddToClassList("lore-onboarding-repository-notice");
            card.Add(repositoryNotice);

            onboardingCreateButton = new Button(CreateProjectRepository)
            {
                text = "Create Lore Repository"
            };
            onboardingCreateButton.AddToClassList("lore-primary-button");
            onboardingCreateButton.AddToClassList("lore-onboarding-create");
            card.Add(onboardingCreateButton);

            page.Add(card);
            content.Add(page);

            var activeEndpoint = settings.ActiveProfile?.Endpoint ?? string.Empty;
            if (!string.Equals(
                onboardingConnectionEndpoint,
                activeEndpoint,
                StringComparison.OrdinalIgnoreCase))
            {
                onboardingConnectionResult = null;
                onboardingConnectionEndpoint = activeEndpoint;
            }
            UpdateOnboardingPresentation();
        }

        private static void AddOnboardingStepHeader(
            VisualElement parent,
            string number,
            string title)
        {
            var header = new VisualElement();
            header.AddToClassList("lore-onboarding-step-header");
            var badge = new Label(number);
            badge.AddToClassList("lore-onboarding-step-number");
            header.Add(badge);
            var label = new Label(title);
            label.AddToClassList("lore-onboarding-step-title");
            header.Add(label);
            parent.Add(header);
        }

        private void UpdateOnboardingPresentation()
        {
            if (onboardingConnectionPanel == null)
                return;

            var presentation = LoreOnboardingPresenter.Present(
                settings.ActiveProfile,
                onboardingConnectionResult);
            onboardingConnectionTitle.text = presentation.Title;
            onboardingConnectionState.text = presentation.Message;
            onboardingConnectionPanel.RemoveFromClassList(
                OnboardingPendingClass);
            onboardingConnectionPanel.RemoveFromClassList(
                OnboardingWarningClass);
            onboardingConnectionPanel.RemoveFromClassList(
                OnboardingErrorClass);
            onboardingConnectionPanel.RemoveFromClassList(
                OnboardingReadyClass);
            onboardingConnectionPanel.AddToClassList(presentation.ToneClass);

            onboardingNextAction.userData = presentation.Action;
            onboardingNextAction.text = presentation.ActionLabel;
            onboardingNextAction.style.display =
                presentation.Action == LoreOnboardingAction.None
                    ? DisplayStyle.None
                    : DisplayStyle.Flex;

            onboardingCreateButton.SetEnabled(presentation.CanCreate);
            onboardingCreateButton.tooltip = presentation.CanCreate
                ? "Create the Lore repository for this Unity project."
                : "Complete the connection step before creating the repository.";
        }

        private void RunOnboardingNextAction()
        {
            var action = onboardingNextAction?.userData is LoreOnboardingAction value
                ? value
                : LoreOnboardingAction.None;
            switch (action)
            {
                case LoreOnboardingAction.TestConnection:
                    TestOnboardingConnection();
                    break;
                case LoreOnboardingAction.SignIn:
                    LoginFromOnboarding();
                    break;
                case LoreOnboardingAction.ChooseAccount:
                case LoreOnboardingAction.ManageConnections:
                    OpenOnboardingConnections();
                    break;
            }
        }

        private void OpenOnboardingConnections()
        {
            statusLabel.text =
                "Choose or add a server profile, sign in, and select an account.";
            SelectTab(LoreWindowTab.Connections);
        }

        private void TestOnboardingConnection()
        {
            var profile = settings.ActiveProfile;
            if (profile == null)
            {
                OpenOnboardingConnections();
                return;
            }

            RunRead(
                "Testing " + profile.Name,
                () => client.TestConnectionAsync(profile.Endpoint),
                result => ApplyOnboardingConnectionResult(profile, result));
        }

        private void LoginFromOnboarding()
        {
            var profile = settings.ActiveProfile;
            if (profile == null)
            {
                OpenOnboardingConnections();
                return;
            }

            RunMutation(
                "Signing in to " + profile.Name,
                async () =>
                {
                    var result = await client.LoginAsync(profile.Endpoint);
                    ApplyOnboardingConnectionResult(profile, result);
                });
        }

        private void ApplyOnboardingConnectionResult(
            LoreServerProfile profile,
            LoreConnectionResult result)
        {
            if (profile == null || result == null)
                return;

            var active = BindConnectionIdentity(profile, result);
            if (active != null)
            {
                onboardingIdentity?.SetValueWithoutNotify(
                    active.SelectedUserId);
            }
            onboardingConnectionResult = result;
            onboardingConnectionEndpoint = profile.Endpoint;
            UpdateOnboardingPresentation();
        }

        private void CreateProjectRepository()
        {
            var presentation = LoreOnboardingPresenter.Present(
                settings.ActiveProfile,
                onboardingConnectionResult);
            if (!presentation.CanCreate)
            {
                ShowError(
                    "Connect to Lore before creating the repository.",
                    presentation.Message);
                return;
            }

            var url = onboardingRepositoryUrl.value?.Trim() ?? string.Empty;
            if (!Uri.TryCreate(url, UriKind.Absolute, out var parsed) ||
                !string.Equals(parsed.Scheme, "lore", StringComparison.OrdinalIgnoreCase))
            {
                ShowError(
                    "Enter a valid Lore repository URL.",
                    "Expected a URL such as lore://127.0.0.1:41337/GoreGrind.");
                return;
            }

            if (!EditorUtility.DisplayDialog(
                "Create Lore repository?",
                "Create " + url + " and initialize .lore in:\n\n" +
                projectContext.ProjectRoot +
                "\n\nExisting files are not staged or committed automatically.",
                "Create Repository",
                "Cancel"))
            {
                return;
            }

            var request = new LoreRepositoryCreateRequest
            {
                ProjectPath = projectContext.ProjectRoot,
                RepositoryUrl = url,
                Description = onboardingDescription.value?.Trim() ?? string.Empty,
                Identity = onboardingIdentity.value?.Trim() ?? string.Empty
            };
            RunMutation(
                "Creating Lore repository",
                () => client.CreateRepositoryAsync(request),
                () =>
                {
                    projectContext = LoreProjectRepositoryContext.Resolve(
                        projectContext.ProjectRoot);
                    snapshot = null;
                    InvalidateMergePlan();
                    UpdateProjectHeader();
                    SelectTab(LoreWindowTab.Changes);
                });
        }

        internal LoreOnboardingPresentation OnboardingPresentationForTests =>
            LoreOnboardingPresenter.Present(
                settings?.ActiveProfile,
                onboardingConnectionResult);

        internal void SetOnboardingConnectionForTests(
            LoreConnectionResult result)
        {
            onboardingConnectionResult = result;
            onboardingConnectionEndpoint = result?.Endpoint ?? string.Empty;
            UpdateOnboardingPresentation();
        }
    }
}
