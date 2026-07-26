using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    public sealed partial class LoreManagementWindow
    {
        private readonly List<LoreServerProfile> profileItems =
            new List<LoreServerProfile>();
        private readonly List<LoreRemoteRepository> remoteRepositoryItems =
            new List<LoreRemoteRepository>();
        private readonly List<LoreAccountItem> accountItems =
            new List<LoreAccountItem>();
        private ListView profilesList;
        private MultiColumnListView remoteRepositoriesList;
        private TextField profileName;
        private TextField profileEndpoint;
        private DropdownField accountDropdown;
        private Button logoutButton;
        private Button logoutAllButton;
        private Label connectionSummary;
        private TextField cloneUrl;
        private TextField cloneDestination;
        private LoreServerProfile selectedProfile;

        private void BuildConnectionsTab()
        {
            content.Add(CreatePageHeader("Connections"));
            var split = new TwoPaneSplitView(
                0,
                compactLayout ? 180f : 260f,
                compactLayout
                    ? TwoPaneSplitViewOrientation.Vertical
                    : TwoPaneSplitViewOrientation.Horizontal);
            split.AddToClassList("lore-main-split");
            profileItems.Clear();
            profileItems.AddRange(settings.Data.Profiles);
            profilesList = new ListView
            {
                itemsSource = profileItems,
                selectionType = SelectionType.Single,
                fixedItemHeight = 24f,
                makeItem = CellLabel,
                bindItem = (element, index) =>
                    BindLabel(element, profileItems[index].Name)
            };
            profilesList.AddToClassList("lore-list");
            profilesList.AddToClassList("lore-card");
            profilesList.selectionChanged += selected =>
            {
                foreach (var value in selected)
                {
                    if (value is LoreServerProfile profile)
                        SelectProfile(profile);
                }
            };
            split.Add(profilesList);

            var form = new ScrollView();
            form.AddToClassList("lore-form");
            form.AddToClassList("lore-card");
            form.Add(new Label("Server Profile") { name = "profile-title" });
            var profileGuidance = new Label(
                "Choose an existing server or create a new profile. Test the " +
                "connection, then sign in if Lore requests authentication.");
            profileGuidance.AddToClassList("lore-page-description");
            form.Add(profileGuidance);
            profileName = new TextField("Name");
            profileEndpoint = new TextField("Endpoint");
            form.Add(profileName);
            form.Add(profileEndpoint);
            var profileActions = new VisualElement();
            profileActions.AddToClassList("lore-toolbar");
            profileActions.Add(new Button(SaveProfile) { text = "Save" });
            profileActions.Add(new Button(NewProfile) { text = "New" });
            profileActions.Add(new Button(RemoveProfile) { text = "Remove" });
            form.Add(profileActions);

            connectionSummary = new Label(
                "Choose a profile, then test the server connection.");
            connectionSummary.AddToClassList("lore-notice");
            form.Add(connectionSummary);
            accountDropdown = new DropdownField("Account");
            accountDropdown.choices = new List<string>
            {
                "No account selected"
            };
            accountDropdown.index = 0;
            accountDropdown.RegisterValueChangedCallback(
                _ => SelectAccountFromDropdown());
            form.Add(accountDropdown);
            form.Add(new Button(RefreshAccounts) { text = "Refresh Accounts" });
            var authActions = new VisualElement();
            authActions.AddToClassList("lore-toolbar");
            authActions.Add(new Button(TestConnection)
            {
                text = "Test Connection"
            });
            authActions.Add(new Button(Login) { text = "Sign In" });
            logoutButton = new Button(Logout) { text = "Sign Out" };
            authActions.Add(logoutButton);
            logoutAllButton = new Button(LogoutAll)
            {
                text = "Sign Out All..."
            };
            authActions.Add(logoutAllButton);
            authActions.Add(new Button(ListRemoteRepositories)
            {
                text = "List Repositories"
            });
            form.Add(authActions);

            remoteRepositoriesList = new MultiColumnListView
            {
                itemsSource = remoteRepositoryItems,
                selectionType = SelectionType.Single,
                fixedItemHeight = 22f
            };
            remoteRepositoriesList.style.height = 160f;
            remoteRepositoriesList.columns.Add(new Column
            {
                title = "Repository",
                stretchable = true,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, remoteRepositoryItems[index].Name)
            });
            remoteRepositoriesList.columns.Add(new Column
            {
                title = "ID",
                width = 110f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, ShortHash(remoteRepositoryItems[index].Id))
            });
            remoteRepositoriesList.selectionChanged += selected =>
            {
                foreach (var value in selected)
                {
                    if (value is LoreRemoteRepository repository)
                    {
                        cloneUrl.value =
                            profileEndpoint.value.TrimEnd('/') + "/" + repository.Name;
                    }
                }
            };
            form.Add(remoteRepositoriesList);

            cloneUrl = new TextField("Clone URL");
            cloneDestination = new TextField("Destination");
            form.Add(cloneUrl);
            form.Add(cloneDestination);
            var cloneActions = new VisualElement();
            cloneActions.AddToClassList("lore-toolbar");
            cloneActions.Add(new Button(BrowseCloneDestination) { text = "Browse..." });
            var clone = new Button(CloneRepository) { text = "Clone" };
            clone.AddToClassList("lore-primary-button");
            cloneActions.Add(clone);
            form.Add(cloneActions);
            form.Add(new Label(
                "Profile names, server endpoints, and discovered broker endpoints " +
                "are stored per user in EditorPrefs. Authentication tokens remain " +
                "only in Lore's credential store."));

            split.Add(form);
            content.Add(split);

            selectedProfile = settings.ActiveProfile;
            SelectProfile(selectedProfile);
            RestoreSelection<LoreServerProfile>(
                profilesList,
                selectedProfile?.Id,
                item => item.Id);
        }

        private void SelectProfile(LoreServerProfile profile)
        {
            selectedProfile = profile;
            profileName.value = profile?.Name ?? string.Empty;
            profileEndpoint.value = profile?.Endpoint ?? string.Empty;
            client.ConfigureAuthentication(
                profile?.BrokerAuthUrl,
                profile?.SelectedUserId,
                profile?.TrustedLoginHost);
            accountItems.Clear();
            if (profile != null &&
                !string.IsNullOrWhiteSpace(profile.SelectedUserId))
            {
                accountItems.Add(new LoreAccountItem
                {
                    BrokerAuthUrl = profile.BrokerAuthUrl,
                    UserId = profile.SelectedUserId,
                    DisplayName = profile.SelectedUserId
                });
            }
            RefreshAccountChoices();
            if (profile != null)
            {
                settings.SetActiveProfile(profile.Id);
                connectionSummary.text =
                    string.IsNullOrWhiteSpace(profile.SelectedUserId)
                        ? "Profile selected. Test the connection to continue."
                        : "Account selected. Test the connection to verify access.";
            }
            else
            {
                connectionSummary.text =
                    "Enter a profile name and Lore server endpoint, then Save.";
            }
        }

        private void NewProfile()
        {
            selectedProfile = null;
            profileName.value = string.Empty;
            profileEndpoint.value = string.Empty;
            connectionSummary.text = "Enter a name and endpoint.";
        }

        private void SaveProfile()
        {
            if (string.IsNullOrWhiteSpace(profileEndpoint.value))
                return;
            if (!LoreEndpointPolicy.TryValidateServerEndpoint(
                profileEndpoint.value,
                out _,
                out var error))
            {
                ShowError(error, error);
                return;
            }
            settings.UpsertProfile(
                selectedProfile?.Id,
                profileName.value,
                profileEndpoint.value);
            selectedProfile = settings.ActiveProfile;
            SelectProfile(selectedProfile);
            RebuildProfileList();
        }

        private void RemoveProfile()
        {
            if (selectedProfile == null ||
                !EditorUtility.DisplayDialog(
                    "Remove server profile?",
                    $"Remove '{selectedProfile.Name}'? Lore credentials are not changed.",
                    "Remove",
                    "Cancel"))
            {
                return;
            }
            settings.RemoveProfile(selectedProfile.Id);
            selectedProfile = settings.ActiveProfile;
            RebuildProfileList();
            SelectProfile(selectedProfile);
        }

        private void RebuildProfileList()
        {
            profileItems.Clear();
            profileItems.AddRange(settings.Data.Profiles);
            profilesList.Rebuild();
            RestoreSelection<LoreServerProfile>(
                profilesList,
                selectedProfile?.Id,
                item => item.Id);
        }

        private void TestConnection()
        {
            var endpoint = profileEndpoint.value;
            if (string.IsNullOrWhiteSpace(endpoint))
                return;
            RunRead(
                "Testing Lore connection",
                () => client.TestConnectionAsync(endpoint),
                ApplyConnectionResult);
        }

        private void Login()
        {
            var endpoint = profileEndpoint.value;
            if (string.IsNullOrWhiteSpace(endpoint))
                return;
            RunMutation(
                "Authenticating with Lore",
                async () =>
                {
                    var state = await client.LoginAsync(endpoint);
                    ApplyConnectionResult(state);
                });
        }

        private void RefreshAccounts()
        {
            var endpoint = profileEndpoint.value;
            if (string.IsNullOrWhiteSpace(endpoint))
                return;
            RunRead(
                "Loading Lore accounts",
                () => client.GetAccountsAsync(endpoint),
                accounts =>
                {
                    accountItems.Clear();
                    accountItems.AddRange(accounts);
                    RefreshAccountChoices();
                    connectionSummary.text = accountItems.Count == 0
                        ? "No cached Lore accounts were found for this server."
                        : accountItems.Count + " Lore account(s) available.";
                });
        }

        private void SelectAccountFromDropdown()
        {
            if (selectedProfile == null ||
                accountDropdown == null)
            {
                return;
            }

            if (accountDropdown.index <= 0)
            {
                settings.ClearAccount(selectedProfile.Id);
                selectedProfile = settings.ActiveProfile;
                client.ConfigureAuthentication(
                    selectedProfile.BrokerAuthUrl,
                    string.Empty,
                    selectedProfile.TrustedLoginHost);
                UpdateLogoutLabel(null);
                connectionSummary.text = "No Lore account selected.";
                return;
            }

            if (accountDropdown.index > accountItems.Count)
                return;

            var account = accountItems[accountDropdown.index - 1];
            settings.BindAccount(
                selectedProfile.Id,
                account.BrokerAuthUrl,
                account.UserId,
                selectedProfile.TrustedLoginHost);
            selectedProfile = settings.ActiveProfile;
            client.ConfigureAuthentication(
                selectedProfile.BrokerAuthUrl,
                selectedProfile.SelectedUserId,
                selectedProfile.TrustedLoginHost);
            UpdateLogoutLabel(account);
            connectionSummary.text = "Selected " + account.Label + ".";
        }

        private void Logout()
        {
            var endpoint = profileEndpoint.value;
            if (string.IsNullOrWhiteSpace(endpoint))
                return;
            RunMutation(
                "Signing out of Lore account",
                () => client.LogoutAsync(endpoint),
                () =>
                {
                    settings.ClearAccount(selectedProfile?.Id);
                    SelectProfile(settings.ActiveProfile);
                    connectionSummary.text = "Selected Lore account signed out.";
                });
        }

        private void LogoutAll()
        {
            var endpoint = profileEndpoint.value;
            if (string.IsNullOrWhiteSpace(endpoint) ||
                !CanSignOutAll(selectedProfile) ||
                !EditorUtility.DisplayDialog(
                    "Sign out all Lore accounts?",
                    "Remove every cached account for broker '" +
                    LoreConnectionClassifier.BrokerHost(
                        selectedProfile.BrokerAuthUrl) +
                    "'? Other Lore profiles using this broker will also be signed out.",
                    "Sign Out All",
                    "Cancel"))
            {
                return;
            }

            var brokerAuthUrl = selectedProfile.BrokerAuthUrl;
            RunMutation(
                "Signing out all Lore accounts",
                () => client.LogoutAllAsync(endpoint),
                () =>
                {
                    settings.ClearBrokerAccounts(brokerAuthUrl);
                    SelectProfile(settings.ActiveProfile);
                    connectionSummary.text = "All accounts for the Lore broker signed out.";
                });
        }

        private void ListRemoteRepositories()
        {
            var endpoint = profileEndpoint.value;
            if (string.IsNullOrWhiteSpace(endpoint))
                return;
            RunRead(
                "Listing remote repositories",
                () => client.ListRepositoriesAsync(endpoint),
                result =>
                {
                    remoteRepositoryItems.Clear();
                    remoteRepositoryItems.AddRange(result);
                    remoteRepositoriesList.Rebuild();
                    connectionSummary.text =
                        $"{result.Count} repository/repositories available.";
                });
        }

        private void BrowseCloneDestination()
        {
            var selected = EditorUtility.OpenFolderPanel(
                "Select clone destination",
                string.IsNullOrWhiteSpace(cloneDestination.value)
                    ? Directory.GetParent(UnityEngine.Application.dataPath)?.FullName
                    : cloneDestination.value,
                string.Empty);
            if (!string.IsNullOrWhiteSpace(selected))
                cloneDestination.value = selected;
        }

        private void CloneRepository()
        {
            if (string.IsNullOrWhiteSpace(cloneUrl.value) ||
                string.IsNullOrWhiteSpace(cloneDestination.value))
            {
                return;
            }
            var url = cloneUrl.value.Trim();
            var destination = Path.GetFullPath(cloneDestination.value);
            RunMutation(
                "Cloning " + url,
                () => client.CloneAsync(url, destination),
                () =>
                {
                    statusLabel.text =
                        "Clone complete. Open the cloned Unity project to manage it.";
                    EditorUtility.RevealInFinder(destination);
                });
        }

        private void ApplyConnectionResult(LoreConnectionResult state)
        {
            if (connectionSummary != null)
                connectionSummary.text = state.Message;
            if (selectedProfile == null)
                return;

            selectedProfile = BindConnectionIdentity(selectedProfile, state);
            if (!string.IsNullOrWhiteSpace(state.BrokerAuthUrl) &&
                !string.IsNullOrWhiteSpace(state.UserId))
            {
                accountItems.Clear();
                accountItems.Add(new LoreAccountItem
                {
                    BrokerAuthUrl = state.BrokerAuthUrl,
                    UserId = state.UserId,
                    DisplayName = state.UserName
                });
                RefreshAccountChoices();
            }

            if (state.State == LoreConnectionState.AccountSelectionRequired &&
                accountDropdown != null)
                RefreshAccounts();
        }

        private LoreServerProfile BindConnectionIdentity(
            LoreServerProfile profile,
            LoreConnectionResult state)
        {
            if (profile == null || state == null)
                return profile;

            if (!string.IsNullOrWhiteSpace(state.BrokerAuthUrl) &&
                !string.IsNullOrWhiteSpace(state.UserId))
            {
                settings.BindAccount(
                    profile.Id,
                    state.BrokerAuthUrl,
                    state.UserId,
                    state.LoginHost);
            }
            if (!string.Equals(
                settings.Data.ActiveProfileId,
                profile.Id,
                System.StringComparison.Ordinal))
            {
                settings.SetActiveProfile(profile.Id);
            }

            var active = settings.ActiveProfile;
            client.ConfigureAuthentication(
                active?.BrokerAuthUrl,
                active?.SelectedUserId,
                active?.TrustedLoginHost);
            return active;
        }

        private void RefreshAccountChoices()
        {
            if (accountDropdown == null)
                return;

            var choices = new List<string> { "No account selected" };
            var selectedIndex = 0;
            for (var i = 0; i < accountItems.Count; i++)
            {
                choices.Add(accountItems[i].Label);
                if (selectedProfile != null &&
                    string.Equals(
                        accountItems[i].UserId,
                        selectedProfile.SelectedUserId,
                        System.StringComparison.Ordinal) &&
                    string.Equals(
                        accountItems[i].BrokerAuthUrl,
                        selectedProfile.BrokerAuthUrl,
                        System.StringComparison.OrdinalIgnoreCase))
                {
                    selectedIndex = i + 1;
                }
            }

            accountDropdown.choices = choices;
            accountDropdown.SetValueWithoutNotify(choices[selectedIndex]);
            UpdateLogoutLabel(
                selectedIndex > 0 ? accountItems[selectedIndex - 1] : null);
        }

        private void UpdateLogoutLabel(LoreAccountItem account)
        {
            if (logoutButton == null)
                return;
            logoutButton.text = account == null
                ? "Sign Out"
                : "Sign Out " +
                  (string.IsNullOrWhiteSpace(account.DisplayName)
                      ? account.UserId
                      : account.DisplayName);
            logoutButton.SetEnabled(
                selectedProfile != null &&
                !string.IsNullOrWhiteSpace(selectedProfile.SelectedUserId));
            if (logoutAllButton != null)
            {
                var hasBroker = CanSignOutAll(selectedProfile);
                logoutAllButton.text = hasBroker
                    ? "Sign Out All from " +
                      LoreConnectionClassifier.BrokerHost(
                          selectedProfile.BrokerAuthUrl) + "..."
                    : "Sign Out All...";
                logoutAllButton.SetEnabled(hasBroker);
            }
        }

        internal static bool CanSignOutAll(LoreServerProfile profile)
        {
            return profile != null &&
                !string.IsNullOrWhiteSpace(profile.BrokerAuthUrl);
        }
    }
}
