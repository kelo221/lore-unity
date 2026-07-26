using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using LoreVcs.Unity.Editor.UI;
using NUnit.Framework;
using UnityEngine;

namespace LoreVcs.Unity.Editor.Tests
{
    public sealed class LoreSafetyRegressionTests
    {
        [TearDown]
        public void TearDown()
        {
            LoreManagementWindow.ClientFactory = () => new LoreEditorClient();
        }

        [Test]
        public async Task MutationBlocksNavigationReadsAndRepositoryChanges()
        {
            var fake = new SafetyFakeClient();
            LoreManagementWindow.ClientFactory = () => fake;
            var window = ScriptableObject.CreateInstance<LoreManagementWindow>();
            var release = new TaskCompletionSource<bool>();
            try
            {
                window.CreateGUI();
                window.SelectTabForTests(LoreWindowTab.Connections);
                var repository = window.RepositoryForTests;
                var mutation = window.RunMutationForTests(() => release.Task);

                Assert.That(window.MutationActiveForTests, Is.True);
                Assert.That(window.NavigationEnabledForTests, Is.False);

                window.SelectTabForTests(LoreWindowTab.Changes);
                Assert.That(
                    window.SelectedTabForTests,
                    Is.EqualTo(LoreWindowTab.Connections));

                var readRan = false;
                await window.RunReadForTests(() =>
                {
                    readRan = true;
                    return Task.FromResult(1);
                });
                Assert.That(readRan, Is.False);

                window.SetRepositoryForTests("C:\\different-repository");
                Assert.That(window.RepositoryForTests, Is.EqualTo(repository));

                release.SetResult(true);
                await mutation;
                Assert.That(window.MutationActiveForTests, Is.False);
                Assert.That(window.NavigationEnabledForTests, Is.True);
                Assert.That(window.OperationAreaEnabledForTests, Is.True);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(window);
            }
        }

        [Test]
        public async Task MutationFailureAlwaysReleasesWindowLock()
        {
            LoreManagementWindow.ClientFactory = () => new SafetyFakeClient();
            var window = ScriptableObject.CreateInstance<LoreManagementWindow>();
            var completion = new TaskCompletionSource<bool>();
            try
            {
                window.CreateGUI();
                var mutation = window.RunMutationForTests(() => completion.Task);
                var readRan = false;
                await window.RunReadForTests(() =>
                {
                    readRan = true;
                    return Task.FromResult(1);
                });
                Assert.That(readRan, Is.False);

                completion.SetException(new InvalidOperationException("failed"));
                await mutation;

                Assert.That(window.MutationActiveForTests, Is.False);
                Assert.That(window.NavigationEnabledForTests, Is.True);
                Assert.That(window.OperationAreaEnabledForTests, Is.True);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(window);
            }
        }

        [Test]
        public async Task WindowCloseCancelsSessionWithoutOrphaningMutation()
        {
            LoreManagementWindow.ClientFactory = () => new SafetyFakeClient();
            var window = ScriptableObject.CreateInstance<LoreManagementWindow>();
            var release = new TaskCompletionSource<bool>();
            window.CreateGUI();
            var mutation = window.RunMutationForTests(() => release.Task);

            UnityEngine.Object.DestroyImmediate(window);
            release.SetResult(true);
            await mutation;

            Assert.That(window.MutationActiveForTests, Is.False);
        }

        [Test]
        public async Task CreateGuiRebuildCompletesSessionThroughOwningManager()
        {
            LoreManagementWindow.ClientFactory = () => new SafetyFakeClient();
            var window = ScriptableObject.CreateInstance<LoreManagementWindow>();
            var release = new TaskCompletionSource<bool>();
            try
            {
                window.CreateGUI();
                var mutation = window.RunMutationForTests(() => release.Task);

                window.CreateGUI();
                release.SetResult(true);
                await mutation;

                Assert.That(window.MutationActiveForTests, Is.False);
                Assert.That(window.NavigationEnabledForTests, Is.True);

                var readRan = false;
                await window.RunReadForTests(() =>
                {
                    readRan = true;
                    return Task.FromResult(1);
                });
                Assert.That(readRan, Is.True);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(window);
            }
        }

        [Test]
        public async Task StaleProgressCannotOverwriteNewOperation()
        {
            LoreManagementWindow.ClientFactory = () => new SafetyFakeClient();
            var window = ScriptableObject.CreateInstance<LoreManagementWindow>();
            var releaseFirst = new TaskCompletionSource<bool>();
            var releaseSecond = new TaskCompletionSource<bool>();
            try
            {
                window.CreateGUI();
                var first = window.RunReadForTests(async () =>
                {
                    await releaseFirst.Task;
                    return 1;
                });
                var firstId = window.ActiveOperationIdForTests;
                releaseFirst.SetResult(true);
                await first;

                var second = window.RunReadForTests(async () =>
                {
                    await releaseSecond.Task;
                    return 2;
                });
                Assert.That(window.ActiveOperationIdForTests, Is.Not.EqualTo(firstId));
                Assert.That(
                    window.ApplyProgressForTests(firstId, "stale progress"),
                    Is.False);

                releaseSecond.SetResult(true);
                await second;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(window);
            }
        }

        [Test]
        public async Task MergeRejectsChangedHeadsAndUsesReviewedSource()
        {
            var fake = new SafetyFakeClient();
            fake.Branches.Add(new LoreBranchItem
            {
                Name = "feature-a",
                Latest = "source-1"
            });
            fake.Branches.Add(new LoreBranchItem
            {
                Name = "main",
                Latest = "target-1",
                IsCurrent = true
            });
            fake.Comparison.Changes.Add(new LoreBranchChangeItem
            {
                Path = "Assets/A.prefab",
                Action = "ADD"
            });
            var service = new LoreMergePlanService(fake);
            var repositoryPath = Path.Combine(
                Path.GetTempPath(),
                "lore-merge-plan-test");
            var plan = await service.CreateAsync(
                repositoryPath,
                "feature-a",
                "main");
            fake.Comparison.Changes[0].Path = "Assets/ChangedAfterReview.prefab";
            Assert.That(plan.Changes[0].Path, Is.EqualTo("Assets/A.prefab"));

            fake.Branches[0].Latest = "source-2";
            Assert.ThrowsAsync<LoreMergePlanStaleException>(
                async () => await service.ValidateAndMergeAsync(plan, "merge"));
            Assert.That(fake.MergeCount, Is.Zero);

            fake.Branches[0].Latest = "source-1";
            await service.ValidateAndMergeAsync(plan, "merge");
            Assert.That(fake.MergeCount, Is.EqualTo(1));
            Assert.That(fake.MergedSource, Is.EqualTo("feature-a"));
        }

        [Test]
        public void MergePlanRejectsHeadsChangedDuringComparison()
        {
            var fake = new SafetyFakeClient();
            fake.Branches.Add(new LoreBranchItem
            {
                Name = "feature-a",
                Latest = "source-1"
            });
            fake.Branches.Add(new LoreBranchItem
            {
                Name = "main",
                Latest = "target-1",
                IsCurrent = true
            });
            fake.BeforeCompareReturns = () =>
            {
                fake.Branches[0].Latest = "source-2";
            };
            var service = new LoreMergePlanService(fake);
            var repositoryPath = Path.Combine(
                Path.GetTempPath(),
                "lore-merge-plan-race-test");

            var exception = Assert.ThrowsAsync<LoreMergePlanStaleException>(
                async () => await service.CreateAsync(
                    repositoryPath,
                    "feature-a",
                    "main"));

            Assert.That(
                exception.Message,
                Does.Contain("changed while the comparison was generated"));
        }

        [Test]
        public void ChangingSelectionInvalidatesReviewedMergePlan()
        {
            LoreManagementWindow.ClientFactory = () => new SafetyFakeClient();
            var window = ScriptableObject.CreateInstance<LoreManagementWindow>();
            var repositoryPath = Path.Combine(
                Path.GetTempPath(),
                "lore-merge-plan-test-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(Path.Combine(repositoryPath, ".lore"));
                File.WriteAllText(
                    Path.Combine(repositoryPath, ".lore", "config.toml"),
                    string.Empty);
                window.CreateGUI();
                window.SetRepositoryForTests(repositoryPath);
                window.SelectTabForTests(LoreWindowTab.CompareMerge);
                window.SetMergePlanForTests(new LoreMergePlan(
                    repositoryPath,
                    "feature-a",
                    "main",
                    "source-1",
                    "target-1",
                    string.Empty,
                    1,
                    Array.Empty<LoreBranchChangeItem>(),
                    Array.Empty<LoreBranchConflictItem>()));
                Assert.That(window.HasMergePlanForTests, Is.True);

                window.ChangeMergeSourceForTests("feature-b");
                Assert.That(window.HasMergePlanForTests, Is.False);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(window);
                if (Directory.Exists(repositoryPath))
                    Directory.Delete(repositoryPath, true);
            }
        }

        private sealed class SafetyFakeClient : ILoreEditorClient
        {
            public readonly List<LoreBranchItem> Branches =
                new List<LoreBranchItem>();
            public readonly LoreBranchComparison Comparison =
                new LoreBranchComparison();
            public int MergeCount { get; private set; }
            public string MergedSource { get; private set; } = string.Empty;
            public Action BeforeCompareReturns { get; set; }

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
            public Task<IReadOnlyList<LoreBranchItem>> GetBranchesAsync(
                string p,
                bool r,
                bool a) =>
                Task.FromResult<IReadOnlyList<LoreBranchItem>>(Branches);
            public Task<LoreBranchComparison> CompareBranchesAsync(
                string p,
                string s,
                string t)
            {
                Comparison.Source = s;
                Comparison.Target = t;
                BeforeCompareReturns?.Invoke();
                return Task.FromResult(Comparison);
            }
            public Task StartMergeAsync(string p, string s, string m)
            {
                MergeCount++;
                MergedSource = s;
                return Task.CompletedTask;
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
            public Task CreateBranchAsync(string p, string b) => Done();
            public Task SwitchBranchAsync(string p, string b) => Done();
            public Task ArchiveBranchAsync(string p, string b) => Done();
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
