using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using LoreVcs.Unity.Editor.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LoreVcs.Unity.Editor.Tests
{
    public sealed class LoreEditorUnitTests
    {
        private string temporaryRoot;

        [SetUp]
        public void SetUp()
        {
            temporaryRoot = Path.Combine(
                Path.GetTempPath(),
                "lore-unity-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temporaryRoot);
            LoreEditorSettings.ClearForTests();
        }

        [TearDown]
        public void TearDown()
        {
            LoreEditorSettings.ClearForTests();
            LoreManagementWindow.ClientFactory = () => new LoreEditorClient();
            if (Directory.Exists(temporaryRoot))
                Directory.Delete(temporaryRoot, true);
        }

        [Test]
        public void FindsNearestLoreRepository()
        {
            var loreDirectory = Path.Combine(temporaryRoot, ".lore");
            var nested = Path.Combine(temporaryRoot, "Assets", "Nested");
            Directory.CreateDirectory(loreDirectory);
            Directory.CreateDirectory(nested);
            File.WriteAllText(Path.Combine(loreDirectory, "config.toml"), string.Empty);

            Assert.That(
                LoreEditorUtilities.FindRepositoryRoot(nested),
                Is.EqualTo(temporaryRoot));
        }

        [Test]
        public void ProjectContextUsesUnityProjectAndNearestLoreParent()
        {
            var loreDirectory = Path.Combine(temporaryRoot, ".lore");
            var projectRoot = Path.Combine(temporaryRoot, "Unity Game #1");
            Directory.CreateDirectory(loreDirectory);
            Directory.CreateDirectory(projectRoot);
            File.WriteAllText(
                Path.Combine(loreDirectory, "config.toml"),
                string.Empty);

            var context = LoreProjectRepositoryContext.Resolve(projectRoot);
            var profile = new LoreServerProfile
            {
                Name = "Studio",
                Endpoint = "lore://server.example:41337/"
            };

            Assert.That(context.ProjectRoot, Is.EqualTo(projectRoot));
            Assert.That(context.RepositoryRoot, Is.EqualTo(temporaryRoot));
            Assert.That(context.ProjectRelativePath, Is.EqualTo("Unity Game #1"));
            Assert.That(
                context.DefaultRepositoryUrl(profile),
                Is.EqualTo(
                    "lore://server.example:41337/Unity%20Game%20%231"));
        }

        [Test]
        public void SettingsNoLongerPersistRepositoryOverrides()
        {
            var fields = Array.ConvertAll(
                typeof(LoreEditorSettingsData).GetFields(),
                field => field.Name);

            Assert.That(fields, Does.Not.Contain("ActiveRepository"));
            Assert.That(fields, Does.Not.Contain("RecentRepositories"));
        }

        [Test]
        public void ParsesUnifiedDiffKindsAndLineNumbers()
        {
            var patch =
                "diff --git a/test.txt b/test.txt\n" +
                "--- a/test.txt\n" +
                "+++ b/test.txt\n" +
                "@@ -2,2 +2,3 @@ section\n" +
                " context\n" +
                "-old\n" +
                "+new\n" +
                "+extra\n" +
                "\\ No newline at end of file\n";

            var document = LoreUnifiedDiffParser.Parse(patch);

            Assert.That(document.Lines[0].Kind, Is.EqualTo(LoreDiffLineKind.FileHeader));
            Assert.That(document.Lines[3].Kind, Is.EqualTo(LoreDiffLineKind.Hunk));
            Assert.That(document.Lines[4].OldLineNumber, Is.EqualTo(2));
            Assert.That(document.Lines[4].NewLineNumber, Is.EqualTo(2));
            Assert.That(document.Lines[5].Kind, Is.EqualTo(LoreDiffLineKind.Deleted));
            Assert.That(document.Lines[5].OldLineNumber, Is.EqualTo(3));
            Assert.That(document.Lines[6].Kind, Is.EqualTo(LoreDiffLineKind.Added));
            Assert.That(document.Lines[6].NewLineNumber, Is.EqualTo(3));
            Assert.That(document.Lines[7].NewLineNumber, Is.EqualTo(4));
            Assert.That(document.Lines[8].Kind, Is.EqualTo(LoreDiffLineKind.NoNewline));
        }

        [Test]
        public void StageAllAndCommitPresentationHandleMixedAndConflicts()
        {
            var snapshot = new LoreRepositorySnapshot();
            snapshot.Files.Add(new LoreFileStatusItem
            {
                Path = "Assets/A.asset",
                Dirty = true
            });
            snapshot.Files.Add(new LoreFileStatusItem
            {
                Path = "Assets/B.asset",
                Dirty = true,
                Staged = true
            });
            snapshot.Files.Add(new LoreFileStatusItem
            {
                Path = "Assets/C.asset",
                Conflict = true,
                Unresolved = true
            });

            Assert.That(
                LoreChangesPresentation.StageAllState(snapshot),
                Is.EqualTo(LoreStageAllState.Mixed));
            Assert.That(
                LoreChangesPresentation.EligiblePaths(snapshot),
                Is.EquivalentTo(new[] { "Assets/A.asset", "Assets/B.asset" }));
            Assert.That(
                LoreChangesPresentation.CanCommit(snapshot, "Summary"),
                Is.True);
            Assert.That(
                LoreChangesPresentation.CanCommit(snapshot, " "),
                Is.False);
            Assert.That(
                LoreManagementWindow.ComposeCommitMessage(
                    " Summary ",
                    " Description "),
                Is.EqualTo("Summary\n\nDescription"));
        }

        [Test]
        public void GroupsDirtyStagedAndConflictStatus()
        {
            var snapshot = new LoreRepositorySnapshot();
            snapshot.Files.Add(new LoreFileStatusItem { Dirty = true });
            snapshot.Files.Add(new LoreFileStatusItem { Staged = true, Dirty = true });
            snapshot.Files.Add(new LoreFileStatusItem
            {
                Conflict = true,
                Unresolved = true
            });

            Assert.That(snapshot.HasDirtyFiles, Is.True);
            Assert.That(snapshot.Files[0].State, Is.EqualTo("Dirty"));
            Assert.That(snapshot.Files[1].State, Is.EqualTo("Staged + dirty"));
            Assert.That(snapshot.Files[2].State, Is.EqualTo("Conflict"));
        }

        [Test]
        public void PersistsProfilesWithoutCredentialFields()
        {
            var settings = new LoreEditorSettings();
            settings.UpsertProfile(
                string.Empty,
                "Studio",
                "lore://source.example:41337");

            var reloaded = new LoreEditorSettings();
            Assert.That(reloaded.ActiveProfile.Name, Is.EqualTo("Studio"));
            Assert.That(
                reloaded.ActiveProfile.Endpoint,
                Is.EqualTo("lore://source.example:41337"));
            Assert.That(
                Array.ConvertAll(
                    typeof(LoreServerProfile).GetFields(),
                    field => field.Name),
                Does.Not.Contain("Token"));
        }

        [Test]
        public void PersistsNonSecretAccountBindingAndClearsItOnEndpointChange()
        {
            var settings = new LoreEditorSettings();
            settings.UpsertProfile(
                settings.ActiveProfile.Id,
                "Studio",
                "lore://source.example:41337");
            settings.BindAccount(
                settings.ActiveProfile.Id,
                "https://broker.example",
                "entra:tenant:user",
                "login.example");

            var reloaded = new LoreEditorSettings();
            Assert.That(
                reloaded.ActiveProfile.BrokerAuthUrl,
                Is.EqualTo("https://broker.example"));
            Assert.That(
                reloaded.ActiveProfile.SelectedUserId,
                Is.EqualTo("entra:tenant:user"));
            Assert.That(
                reloaded.ActiveProfile.TrustedLoginHost,
                Is.EqualTo("login.example"));

            reloaded.UpsertProfile(
                reloaded.ActiveProfile.Id,
                "Other",
                "lore://other.example:41337");
            Assert.That(reloaded.ActiveProfile.BrokerAuthUrl, Is.Empty);
            Assert.That(reloaded.ActiveProfile.SelectedUserId, Is.Empty);
            Assert.That(reloaded.ActiveProfile.TrustedLoginHost, Is.Empty);
        }

        [Test]
        public void RemovingLastProfileKeepsOnboardingDefault()
        {
            var settings = new LoreEditorSettings();
            var originalId = settings.ActiveProfile.Id;
            var originalEndpoint = settings.ActiveProfile.Endpoint;
            LoreAuthEndpointCache.Set(
                originalEndpoint,
                "ucs-auth://broker.example");

            settings.RemoveProfile(originalId);

            Assert.That(settings.ActiveProfile, Is.Not.Null);
            Assert.That(settings.Data.Profiles, Has.Count.EqualTo(1));
            Assert.That(settings.ActiveProfile.Id, Is.Not.EqualTo(originalId));
            Assert.That(
                LoreAuthEndpointCache.Get(originalEndpoint),
                Is.Empty);
        }

        [Test]
        public void ConvertsKnownErrorsToActionableMessages()
        {
            Assert.That(
                LoreEditorUtilities.FriendlyError(new DllNotFoundException()),
                Does.Contain("native library"));
            Assert.That(
                LoreEditorUtilities.FriendlyError(
                    new LoreError(1, new[] { "authentication required" })),
                Does.Contain("authentication"));
            Assert.That(
                LoreEditorUtilities.FriendlyError(
                    new LoreError(1, new[] { "protected branch" })),
                Does.Contain("protected"));
            Assert.That(
                LoreEditorUtilities.FriendlyError(
                    new LoreError(1, new[] { "merge conflict" })),
                Does.Contain("conflict"));
        }

        [Test]
        public void ClassifiesAllConnectionStatesWithoutMessageParsing()
        {
            const string endpoint = "lore://server.example:41337";
            var identity = new LoreAuthIdentityRecord
            {
                AuthUrl = "ucs-auth://broker.example",
                UserId = "entra:tenant:user"
            };

            var unreachable = LoreConnectionClassifier.Classify(
                endpoint,
                false,
                LoreRepositoryAuthorizationOutcome.ServerUnavailable,
                null,
                string.Empty,
                "corr-unreachable");
            var open = LoreConnectionClassifier.Classify(
                endpoint,
                true,
                LoreRepositoryAuthorizationOutcome.Available,
                null,
                string.Empty,
                "corr-open");
            var signedOut = LoreConnectionClassifier.Classify(
                endpoint,
                true,
                LoreRepositoryAuthorizationOutcome.SignInRequired,
                null,
                string.Empty,
                "corr-signed-out");
            var unauthorized = LoreConnectionClassifier.Classify(
                endpoint,
                true,
                LoreRepositoryAuthorizationOutcome.NoAccess,
                identity,
                "V",
                "corr-unauthorized");
            var ready = LoreConnectionClassifier.Classify(
                endpoint,
                true,
                LoreRepositoryAuthorizationOutcome.Available,
                identity,
                "V",
                "corr-ready");

            Assert.That(
                unreachable.State,
                Is.EqualTo(LoreConnectionState.Unreachable));
            Assert.That(
                open.State,
                Is.EqualTo(
                    LoreConnectionState.ReachableAuthenticationNotConfigured));
            Assert.That(
                signedOut.State,
                Is.EqualTo(LoreConnectionState.ReachableSignedOut));
            Assert.That(
                unauthorized.State,
                Is.EqualTo(
                    LoreConnectionState.AuthenticatedUnauthorized));
            Assert.That(ready.State, Is.EqualTo(LoreConnectionState.Ready));
            Assert.That(ready.UserName, Is.EqualTo("V"));
            Assert.That(ready.BrokerHost, Is.EqualTo("broker.example"));
            Assert.That(ready.Message, Does.Contain("broker.example"));
            Assert.That(ready.Message, Does.Not.Contain("eyJ"));
            Assert.That(ready.Authenticated, Is.True);
            Assert.That(unauthorized.Authenticated, Is.True);

            var readyWithoutIdentity = LoreConnectionClassifier.Classify(
                endpoint,
                true,
                LoreRepositoryAuthorizationOutcome.Available,
                new LoreAuthIdentityRecord
                {
                    AuthUrl = "ucs-auth://broker.example"
                },
                string.Empty,
                "corr-ready-no-identity");
            Assert.That(
                readyWithoutIdentity.State,
                Is.EqualTo(LoreConnectionState.AccountSelectionRequired));

            var readyWithAmbiguousIdentity =
                LoreConnectionClassifier.Classify(
                    endpoint,
                    true,
                    LoreRepositoryAuthorizationOutcome.Available,
                    null,
                    string.Empty,
                    "corr-ready-ambiguous",
                    true);
            Assert.That(
                readyWithAmbiguousIdentity.State,
                Is.EqualTo(LoreConnectionState.AccountSelectionRequired));
            Assert.That(
                readyWithAmbiguousIdentity.Message,
                Does.Contain("selection"));
        }

        [Test]
        public void OnboardingAlwaysPresentsTheNextRequiredAction()
        {
            const string endpoint = "lore://server.example:41337";
            var profile = new LoreServerProfile
            {
                Name = "Studio Lore",
                Endpoint = endpoint
            };

            var initial = LoreOnboardingPresenter.Present(profile, null);
            Assert.That(
                initial.Action,
                Is.EqualTo(LoreOnboardingAction.TestConnection));
            Assert.That(initial.ActionLabel, Is.EqualTo("Test Server"));
            Assert.That(initial.CanCreate, Is.False);

            var signedOut = LoreOnboardingPresenter.Present(
                profile,
                new LoreConnectionResult
                {
                    Endpoint = endpoint,
                    State = LoreConnectionState.ReachableSignedOut
                });
            Assert.That(
                signedOut.Action,
                Is.EqualTo(LoreOnboardingAction.SignIn));
            Assert.That(signedOut.ActionLabel, Is.EqualTo("Sign In"));
            Assert.That(signedOut.CanCreate, Is.False);

            var chooseAccount = LoreOnboardingPresenter.Present(
                profile,
                new LoreConnectionResult
                {
                    Endpoint = endpoint,
                    State = LoreConnectionState.AccountSelectionRequired
                });
            Assert.That(
                chooseAccount.Action,
                Is.EqualTo(LoreOnboardingAction.ChooseAccount));
            Assert.That(chooseAccount.Message, Does.Contain("Select"));

            var unauthorized = LoreOnboardingPresenter.Present(
                profile,
                new LoreConnectionResult
                {
                    Endpoint = endpoint,
                    State = LoreConnectionState.AuthenticatedUnauthorized
                });
            Assert.That(
                unauthorized.Action,
                Is.EqualTo(LoreOnboardingAction.ChooseAccount));
            Assert.That(
                unauthorized.ToneClass,
                Is.EqualTo("lore-onboarding-status--error"));

            var ready = LoreOnboardingPresenter.Present(
                profile,
                new LoreConnectionResult
                {
                    Endpoint = endpoint,
                    State = LoreConnectionState.Ready,
                    UserName = "V"
                });
            Assert.That(ready.Action, Is.EqualTo(LoreOnboardingAction.None));
            Assert.That(ready.CanCreate, Is.True);
            Assert.That(ready.Title, Does.Contain("V"));

            var staleReady = LoreOnboardingPresenter.Present(
                profile,
                new LoreConnectionResult
                {
                    Endpoint = "lore://other.example:41337",
                    State = LoreConnectionState.Ready
                });
            Assert.That(
                staleReady.Action,
                Is.EqualTo(LoreOnboardingAction.TestConnection));
            Assert.That(staleReady.CanCreate, Is.False);
        }

        [Test]
        public void MapsStableLoreAuthenticationErrorCodes()
        {
            Assert.That(
                LoreSdkErrorCapture.UserMessage(
                    LoreFfiErrorCodes.Disconnected,
                    LoreFailureTarget.Server),
                Does.Contain("Lore server"));
            Assert.That(
                LoreSdkErrorCapture.UserMessage(
                    LoreFfiErrorCodes.Disconnected,
                    LoreFailureTarget.Broker),
                Does.Contain("authentication broker"));
            Assert.That(
                LoreSdkErrorCapture.UserMessage(
                    LoreFfiErrorCodes.NotAuthenticated,
                    LoreFailureTarget.Credentials),
                Does.Contain("sign-in"));
            Assert.That(
                LoreSdkErrorCapture.UserMessage(
                    LoreFfiErrorCodes.NotAuthorized,
                    LoreFailureTarget.Server),
                Does.Contain("no repository access"));
        }

        [Test]
        public void InvalidServerEndpointIsRejected()
        {
            Assert.Throws<ArgumentException>(() =>
                new LoreEditorClient()
                    .TestConnectionAsync("not a Lore endpoint"));
        }

        [Test]
        public void AuthEndpointCacheStoresOnlyNonSecretBrokerLocation()
        {
            var endpoint = "lore://cache-" + Guid.NewGuid().ToString("N") +
                ".example:41337";
            var broker = "ucs-auth://broker.example";
            try
            {
                LoreAuthEndpointCache.Set(endpoint, broker);

                Assert.That(LoreAuthEndpointCache.Get(endpoint), Is.EqualTo(broker));
                Assert.That(
                    EditorPrefs.GetString(LoreAuthEndpointCache.Key(endpoint)),
                    Is.EqualTo(broker));
                Assert.That(
                    LoreAuthEndpointCache.Key(endpoint),
                    Does.Not.Contain(endpoint));
            }
            finally
            {
                LoreAuthEndpointCache.Clear(endpoint);
            }
        }

        [Test]
        public void MatchesCachedIdentityToAuthorizedLoreDomain()
        {
            var identity = new LoreAuthIdentityRecord
            {
                AuthUrl = "ucs-auth://broker.example",
                AuthorizedDomains = "example.net, *.studio.example"
            };

            Assert.That(
                LoreEditorClient.AuthorizesEndpoint(
                    identity,
                    "lore://lore.studio.example:41337"),
                Is.True);
            Assert.That(
                LoreEditorClient.AuthorizesEndpoint(
                    identity,
                    "lore://unrelated.example:41337"),
                Is.False);
            Assert.That(
                LoreEditorClient.AuthorizesEndpoint(
                    identity,
                    "lore://studio.example:41337"),
                Is.False);
            Assert.That(
                LoreEditorClient.AuthorizesEndpoint(
                    identity,
                    "lore://child.example.net:41337"),
                Is.False);
        }

        [Test]
        public void LogoutDoesNotGuessAnAmbiguousBroker()
        {
            var domain = Guid.NewGuid().ToString("N") + ".studio.example";
            var first = new LoreAuthIdentityRecord
            {
                AuthUrl = "ucs-auth://broker-a.example",
                AuthorizedDomains = domain
            };
            var second = new LoreAuthIdentityRecord
            {
                AuthUrl = "ucs-auth://broker-b.example",
                AuthorizedDomains = domain
            };

            Assert.That(
                LoreEditorClient.FindIdentity(
                    "lore://" + domain + ":41337",
                    new[] { first, second }),
                Is.Null);
        }

        [Test]
        public void SelectsExplicitUserWhenTwoAccountsShareBroker()
        {
            const string endpoint = "lore://server.studio.example:41337";
            const string broker = "https://broker.example";
            var first = new LoreAuthIdentityRecord
            {
                AuthUrl = broker,
                UserId = "user-one",
                AuthorizedDomains = "*.studio.example"
            };
            var second = new LoreAuthIdentityRecord
            {
                AuthUrl = broker,
                UserId = "user-two",
                AuthorizedDomains = "*.studio.example"
            };

            Assert.That(
                LoreEditorClient.FindIdentity(
                    endpoint,
                    new[] { first, second },
                    string.Empty,
                    broker),
                Is.Null);
            Assert.That(
                LoreEditorClient.FindIdentity(
                    endpoint,
                    new[] { first, second },
                    "user-two",
                    broker),
                Is.SameAs(second));
        }

        [TestCase("file:///tmp/login", (int)LoreBrowserLoginDecision.Reject)]
        [TestCase("custom://broker.example/login", (int)LoreBrowserLoginDecision.Reject)]
        [TestCase("http://broker.example/login", (int)LoreBrowserLoginDecision.Reject)]
        [TestCase("http://127.0.0.1:8080/login", (int)LoreBrowserLoginDecision.ConfirmHost)]
        [TestCase("https://broker.example/login", (int)LoreBrowserLoginDecision.Open)]
        [TestCase("https://other.example/login", (int)LoreBrowserLoginDecision.ConfirmHost)]
        public void ValidatesBrowserLoginUrls(
            string loginUrl,
            int expected)
        {
            var result = LoreBrowserLoginPolicy.Validate(
                loginUrl,
                "broker.example",
                "https://broker.example");
            Assert.That(result.Decision, Is.EqualTo(
                (LoreBrowserLoginDecision)expected));
        }

        [TestCase("lore://server.example:41337", true)]
        [TestCase("https://server.example", true)]
        [TestCase("http://127.0.0.1:41337", true)]
        [TestCase("http://server.example:41337", false)]
        [TestCase("file:///tmp/repository", false)]
        public void EnforcesServerEndpointTransportPolicy(
            string endpoint,
            bool expected)
        {
            Assert.That(
                LoreEndpointPolicy.TryValidateServerEndpoint(
                    endpoint,
                    out _,
                    out _),
                Is.EqualTo(expected));
        }

        [Test]
        public void ExternalTokenTypesAreFixedAndNeverUseLoreCredentialType()
        {
            Assert.That(
                LoreEditorClient.TokenTypeFor(
                    LoreExternalTokenKind.EntraWorkload),
                Is.EqualTo("entra"));
            Assert.That(
                LoreEditorClient.TokenTypeFor(
                    LoreExternalTokenKind.TestBroker),
                Is.EqualTo("lore-e2e"));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                LoreEditorClient.TokenTypeFor((LoreExternalTokenKind)999));
        }

        [Test]
        public void ConfiguresExplicitNonSecretAuthenticationContext()
        {
            var client = new LoreEditorClient();
            client.ConfigureAuthentication(
                "https://broker.example",
                "entra:tenant:user",
                "login.example");

            Assert.That(
                client.SelectedBrokerAuthUrlForTests,
                Is.EqualTo("https://broker.example"));
            Assert.That(
                client.SelectedUserIdForTests,
                Is.EqualTo("entra:tenant:user"));
            Assert.That(
                client.TrustedLoginHostForTests,
                Is.EqualTo("login.example"));
        }

        [TestCase(1700000000UL)]
        [TestCase(1700000000000UL)]
        [TestCase(1700000000000000UL)]
        [TestCase(1700000000000000000UL)]
        public void ConvertsLoreExpiryPrecisionsWithoutOverflow(ulong expires)
        {
            Assert.That(
                LoreEditorClient.ConvertExpiryUtc(expires),
                Is.Not.EqualTo(DateTime.MinValue));
            Assert.That(
                LoreEditorClient.ConvertExpiryUtc(ulong.MaxValue),
                Is.EqualTo(DateTime.MinValue));
        }

        [Test]
        public void RedactsOpaqueTokensJwtBearerAndSensitiveUrlParameters()
        {
            const string opaque = "opaque-test-secret";
            const string jwt = "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxIn0.signature";
            var value = "Bearer " + opaque + " " + jwt +
                " https://broker/login?code=abc&access_token=def";
            var redacted = LoreSecretRedactor.Redact(value, new[] { opaque });

            Assert.That(redacted, Does.Not.Contain(opaque));
            Assert.That(redacted, Does.Not.Contain(jwt));
            Assert.That(redacted, Does.Not.Contain("code=abc"));
            Assert.That(redacted, Does.Not.Contain("access_token=def"));
        }

        [Test]
        public async Task BrowserPolicyFailureWinsBeforeSdkAuthenticationTimeout()
        {
            var authentication = new TaskCompletionSource<bool>();
            var policyFailure = Task.FromResult(
                "Lore browser sign-in requires HTTPS.");

            var result = await LoreEditorClient
                .AwaitInteractiveLoginDecisionAsync(
                    authentication.Task,
                    policyFailure);

            Assert.That(result, Does.Contain("requires HTTPS"));
            Assert.That(authentication.Task.IsCompleted, Is.False);
        }

        [Test]
        public void BrokerWideSignOutRequiresBoundBroker()
        {
            Assert.That(
                LoreManagementWindow.CanSignOutAll(null),
                Is.False);
            Assert.That(
                LoreManagementWindow.CanSignOutAll(
                    new LoreServerProfile()),
                Is.False);
            Assert.That(
                LoreManagementWindow.CanSignOutAll(
                    new LoreServerProfile
                    {
                        BrokerAuthUrl = "https://broker.example"
                    }),
                Is.True);
        }

        [Test]
        public async Task RejectsReadsWhileMutationSessionIsActive()
        {
            var sessions = new LoreOperationSessionManager();
            var mutation = await sessions.BeginMutationAsync(
                temporaryRoot,
                "mutation");
            var rejectedRead = await sessions.BeginReadAsync(
                temporaryRoot,
                "read");

            Assert.That(mutation, Is.Not.Null);
            Assert.That(rejectedRead, Is.Null);
            sessions.Complete(mutation);

            var acceptedRead = await sessions.BeginReadAsync(
                temporaryRoot,
                "read");
            Assert.That(acceptedRead, Is.Not.Null);
            sessions.Complete(acceptedRead);
        }

        [Test]
        public async Task SerializesMutationsPerRepository()
        {
            var queue = new LoreRepositoryMutationQueue();
            var firstEntered = new TaskCompletionSource<bool>();
            var releaseFirst = new TaskCompletionSource<bool>();
            var secondEntered = new TaskCompletionSource<bool>();
            var active = 0;
            var maximumActive = 0;

            var first = queue.RunAsync(temporaryRoot, async () =>
            {
                var count = Interlocked.Increment(ref active);
                maximumActive = Math.Max(maximumActive, count);
                firstEntered.SetResult(true);
                await releaseFirst.Task;
                Interlocked.Decrement(ref active);
            });
            await firstEntered.Task;

            var second = queue.RunAsync(temporaryRoot, () =>
            {
                var count = Interlocked.Increment(ref active);
                maximumActive = Math.Max(maximumActive, count);
                secondEntered.SetResult(true);
                Interlocked.Decrement(ref active);
                return Task.CompletedTask;
            });

            Assert.That(secondEntered.Task.IsCompleted, Is.False);
            releaseFirst.SetResult(true);
            await Task.WhenAll(first, second);
            Assert.That(maximumActive, Is.EqualTo(1));
        }

        [Test]
        public void AcceptsOpaqueNamedMutationKeys()
        {
            var queue = new LoreRepositoryMutationQueue();
            Assert.DoesNotThrowAsync(() => queue.RunNamedAsync(
                "auth:lore://server.example:41337",
                () => Task.CompletedTask));
        }

        [Test]
        public async Task WindowReconstructsAndDisablesControlsDuringMutation()
        {
            LoreManagementWindow.ClientFactory = () => new FakeLoreEditorClient();
            var window = ScriptableObject.CreateInstance<LoreManagementWindow>();
            var release = new TaskCompletionSource<bool>();
            try
            {
                window.CreateGUI();
                window.SetCommitDraftForTests("Summary", "Description");
                window.CreateGUI();
                Assert.That(window.CommitSummaryForTests, Is.EqualTo("Summary"));
                Assert.That(window.CommitDescriptionForTests, Is.EqualTo("Description"));
                Assert.That(
                    window.DarkThemeForTests,
                    Is.EqualTo(EditorGUIUtility.isProSkin));
                window.SetCompactLayoutForTests(true);
                Assert.That(window.CompactLayoutForTests, Is.True);
                window.SelectTabForTests(LoreWindowTab.Connections);
                Assert.That(
                    window.SelectedTabForTests,
                    Is.EqualTo(LoreWindowTab.Connections));

                var mutation = window.RunMutationForTests(() => release.Task);
                Assert.That(window.MutationActiveForTests, Is.True);
                Assert.That(window.OperationAreaEnabledForTests, Is.False);
                Assert.That(window.NavigationEnabledForTests, Is.False);
                release.SetResult(true);
                await mutation;
                Assert.That(window.MutationActiveForTests, Is.False);
                Assert.That(window.OperationAreaEnabledForTests, Is.True);
                Assert.That(window.NavigationEnabledForTests, Is.True);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(window);
            }
        }

        private sealed class FakeLoreEditorClient : ILoreEditorClient
        {
            public event Action<string> ProgressChanged
            {
                add { }
                remove { }
            }

            public void ConfigureAuthentication(string b, string u, string h)
            {
            }

            public Task<LoreRepositoryCreateResult> CreateRepositoryAsync(
                LoreRepositoryCreateRequest request) =>
                Task.FromResult(new LoreRepositoryCreateResult
                {
                    Path = request.ProjectPath
                });
            public Task<LoreRepositorySnapshot> GetStatusAsync(string p, bool s) =>
                Task.FromResult(new LoreRepositorySnapshot());
            public Task<string> GetFileDiffAsync(string p, IReadOnlyList<string> v) =>
                Task.FromResult(string.Empty);
            public Task StageAsync(string p, IReadOnlyList<string> v) => Done();
            public Task UnstageAsync(string p, IReadOnlyList<string> v) => Done();
            public Task ResetAsync(string p, IReadOnlyList<string> v) => Done();
            public Task CommitAsync(string p, string m) => Done();
            public Task SyncAsync(string p) => Done();
            public Task PushAsync(string p, string b) => Done();
            public Task<IReadOnlyList<LoreBranchItem>> GetBranchesAsync(
                string p, bool r, bool a) =>
                Task.FromResult<IReadOnlyList<LoreBranchItem>>(
                    Array.Empty<LoreBranchItem>());
            public Task CreateBranchAsync(string p, string b) => Done();
            public Task SwitchBranchAsync(string p, string b) => Done();
            public Task ArchiveBranchAsync(string p, string b) => Done();
            public Task<LoreBranchComparison> CompareBranchesAsync(
                string p, string s, string t) =>
                Task.FromResult(new LoreBranchComparison());
            public Task StartMergeAsync(string p, string s, string m) => Done();
            public Task ResolveMergeAsync(
                string p, IReadOnlyList<string> v, bool m) => Done();
            public Task RestartMergeAsync(string p, IReadOnlyList<string> v) => Done();
            public Task AbortMergeAsync(string p) => Done();
            public Task<IReadOnlyList<LoreRevisionItem>> GetHistoryAsync(
                string p, string b, uint l) =>
                Task.FromResult<IReadOnlyList<LoreRevisionItem>>(
                    Array.Empty<LoreRevisionItem>());
            public Task<LoreRevisionDetails> GetRevisionAsync(string p, string r) =>
                Task.FromResult(new LoreRevisionDetails());
            public Task<IReadOnlyList<LoreLockItem>> GetLocksAsync(string p) =>
                Task.FromResult<IReadOnlyList<LoreLockItem>>(
                    Array.Empty<LoreLockItem>());
            public Task AcquireLocksAsync(string p, IReadOnlyList<string> v) => Done();
            public Task ReleaseLocksAsync(string p, IReadOnlyList<string> v) => Done();
            public Task<LoreConnectionResult> TestConnectionAsync(string e) =>
                Task.FromResult(new LoreConnectionResult());
            public Task<LoreConnectionResult> LoginAsync(string e) =>
                Task.FromResult(new LoreConnectionResult());
            public Task<LoreConnectionResult> LoginWithExternalTokenAsync(
                string e,
                string t,
                LoreExternalTokenKind k) =>
                Task.FromResult(new LoreConnectionResult());
            public Task<IReadOnlyList<LoreAccountItem>> GetAccountsAsync(string e) =>
                Task.FromResult<IReadOnlyList<LoreAccountItem>>(
                    Array.Empty<LoreAccountItem>());
            public Task LogoutAsync(string e) => Done();
            public Task LogoutAllAsync(string e) => Done();
            public Task<IReadOnlyList<LoreRemoteRepository>> ListRepositoriesAsync(
                string e) =>
                Task.FromResult<IReadOnlyList<LoreRemoteRepository>>(
                    Array.Empty<LoreRemoteRepository>());
            public Task CloneAsync(string u, string d) => Done();
            private static Task Done() => Task.CompletedTask;
        }
    }
}
