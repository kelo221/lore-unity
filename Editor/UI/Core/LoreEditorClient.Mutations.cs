using System.Collections.Generic;
using System.Threading.Tasks;
using LoreVcs.Types.Args;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed partial class LoreEditorClient
    {
        public Task StageAsync(string repositoryPath, IReadOnlyList<string> paths) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreFileStageArgs
                {
                    Paths = NormalizeFilePaths(repositoryPath, paths),
                    Scan = false
                };
                await WaitWithProgress(Lore.FileStage(globals, args));
            });

        public Task UnstageAsync(string repositoryPath, IReadOnlyList<string> paths) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreFileUnstageArgs
                {
                    Paths = NormalizeFilePaths(repositoryPath, paths)
                };
                await WaitWithProgress(Lore.FileUnstage(globals, args));
            });

        public Task ResetAsync(string repositoryPath, IReadOnlyList<string> paths) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreFileResetArgs
                {
                    Paths = NormalizeFilePaths(repositoryPath, paths)
                };
                await WaitWithProgress(Lore.FileReset(globals, args));
            });

        public Task CommitAsync(string repositoryPath, string message) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreRevisionCommitArgs { Message = message };
                await WaitWithProgress(Lore.RevisionCommit(globals, args));
            });

        public Task SyncAsync(string repositoryPath) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreRevisionSyncArgs();
                await WaitWithProgress(Lore.RevisionSync(globals, args));
            });

        public Task PushAsync(string repositoryPath, string branch) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreBranchPushArgs { Branch = branch };
                await WaitWithProgress(Lore.BranchPush(globals, args));
            });

        public Task CreateBranchAsync(string repositoryPath, string branch) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreBranchCreateArgs { Branch = branch };
                await WaitWithProgress(Lore.BranchCreate(globals, args));
            });

        public Task SwitchBranchAsync(string repositoryPath, string branch) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreBranchSwitchArgs { Branch = branch };
                await WaitWithProgress(Lore.BranchSwitch(globals, args));
            });

        public Task ArchiveBranchAsync(string repositoryPath, string branch) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreBranchArchiveArgs { Branch = branch };
                await WaitWithProgress(Lore.BranchArchive(globals, args));
            });

        public Task StartMergeAsync(
            string repositoryPath,
            string source,
            string message) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreBranchMergeStartArgs
                {
                    Branch = source,
                    Message = message
                };
                await WaitWithProgress(Lore.BranchMergeStart(globals, args));
            });

        public Task ResolveMergeAsync(
            string repositoryPath,
            IReadOnlyList<string> paths,
            bool useMine) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                if (useMine)
                {
                    using var args =
                        new LoreBranchMergeResolveMineArgs { Paths = ToArray(paths) };
                    await WaitWithProgress(
                        Lore.BranchMergeResolveMine(globals, args));
                }
                else
                {
                    using var args =
                        new LoreBranchMergeResolveTheirsArgs { Paths = ToArray(paths) };
                    await WaitWithProgress(
                        Lore.BranchMergeResolveTheirs(globals, args));
                }
            });

        public Task RestartMergeAsync(
            string repositoryPath,
            IReadOnlyList<string> paths) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args =
                    new LoreBranchMergeRestartArgs { Paths = ToArray(paths) };
                await WaitWithProgress(Lore.BranchMergeRestart(globals, args));
            });

        public Task AbortMergeAsync(string repositoryPath) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreBranchMergeAbortArgs();
                await WaitWithProgress(Lore.BranchMergeAbort(globals, args));
            });

        public Task AcquireLocksAsync(
            string repositoryPath,
            IReadOnlyList<string> paths) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreLockFileAcquireArgs { Paths = ToArray(paths) };
                await WaitWithProgress(Lore.LockFileAcquire(globals, args));
            });

        public Task ReleaseLocksAsync(
            string repositoryPath,
            IReadOnlyList<string> paths) =>
            Mutate(repositoryPath, async () =>
            {
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreLockFileReleaseArgs { Paths = ToArray(paths) };
                await WaitWithProgress(Lore.LockFileRelease(globals, args));
            });

        private static Task Mutate(string repositoryPath, System.Func<Task> operation)
        {
            return ConvertErrorsAsync(
                () => RunMutationAsync(repositoryPath, operation));
        }
    }
}
