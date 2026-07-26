using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    public sealed partial class LoreManagementWindow
    {
        private readonly List<LoreServerProfile> onboardingProfiles =
            new List<LoreServerProfile>();
        private PopupField<string> onboardingProfile;
        private TextField onboardingRepositoryUrl;
        private TextField onboardingDescription;
        private TextField onboardingIdentity;
        private Label onboardingConnectionState;

        private void BuildProjectOnboarding()
        {
            var page = new VisualElement();
            page.AddToClassList("lore-onboarding");

            var title = new Label("Create a Lore repository for this Unity project");
            title.AddToClassList("lore-page-title");
            page.Add(title);

            var description = new Label(
                "Lore is scoped to the open Unity project. Creating the repository " +
                "adds .lore/config.toml to this project but does not stage or commit files.");
            description.AddToClassList("lore-page-description");
            page.Add(description);

            var card = new VisualElement();
            card.AddToClassList("lore-card");
            card.AddToClassList("lore-onboarding-card");

            onboardingProfiles.Clear();
            onboardingProfiles.AddRange(settings.Data.Profiles);
            var profileChoices = new List<string>();
            var selectedIndex = 0;
            for (var i = 0; i < onboardingProfiles.Count; i++)
            {
                var profile = onboardingProfiles[i];
                profileChoices.Add(profile.Name + "  ·  " + profile.Endpoint);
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
                onboardingConnectionState.text = "Connection not tested";
            });
            card.Add(onboardingProfile);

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
                "Leave blank to use the cached Lore sign-in. On protected servers, " +
                "an explicit value must be the Lore user ID. Tokens remain in " +
                "Lore's credential store.";
            card.Add(onboardingIdentity);

            onboardingConnectionState = new Label("Connection not tested");
            onboardingConnectionState.AddToClassList("lore-muted");
            card.Add(onboardingConnectionState);

            var actions = new VisualElement();
            actions.AddToClassList("lore-toolbar");
            actions.Add(new Button(TestOnboardingConnection) { text = "Test connection" });
            actions.Add(new Button(() => SelectTab(LoreWindowTab.Connections))
            {
                text = "Manage connections"
            });
            var create = new Button(CreateProjectRepository)
            {
                text = "Create Lore Repository"
            };
            create.AddToClassList("lore-primary-button");
            actions.Add(create);
            card.Add(actions);
            page.Add(card);
            content.Add(page);
        }

        private void TestOnboardingConnection()
        {
            var profile = settings.ActiveProfile;
            if (profile == null)
                return;

            RunRead(
                "Testing " + profile.Name,
                () => client.TestConnectionAsync(profile.Endpoint),
                result =>
                {
                    onboardingConnectionState.text = result.Message;
                    ApplyConnectionResult(result);
                });
        }

        private void CreateProjectRepository()
        {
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
    }
}
