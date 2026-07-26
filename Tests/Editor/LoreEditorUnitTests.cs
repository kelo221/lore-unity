using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using LoreVcs.Unity.Editor.UI;
using NUnit.Framework;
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
        public async Task WindowReconstructsAndDisablesControlsDuringMutation()
        {
            LoreManagementWindow.ClientFactory = () => new FakeLoreEditorClient();
            var window = ScriptableObject.CreateInstance<LoreManagementWindow>();
            var release = new TaskCompletionSource<bool>();
            try
            {
                window.CreateGUI();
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
            public Task<LoreConnectionState> TestConnectionAsync(string e) =>
                Task.FromResult(new LoreConnectionState());
            public Task<LoreConnectionState> LoginAsync(string e) =>
                Task.FromResult(new LoreConnectionState());
            public Task LogoutAsync(string e) => Done();
            public Task<IReadOnlyList<LoreRemoteRepository>> ListRepositoriesAsync(
                string e) =>
                Task.FromResult<IReadOnlyList<LoreRemoteRepository>>(
                    Array.Empty<LoreRemoteRepository>());
            public Task CloneAsync(string u, string d) => Done();
            private static Task Done() => Task.CompletedTask;
        }
    }
}
