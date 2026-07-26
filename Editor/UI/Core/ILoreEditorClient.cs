using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoreVcs.Unity.Editor.UI
{
    internal interface ILoreEditorClient
    {
        event Action<string> ProgressChanged;

        void ConfigureAuthentication(
            string brokerAuthUrl,
            string selectedUserId,
            string trustedLoginHost);
        Task<LoreRepositoryCreateResult> CreateRepositoryAsync(
            LoreRepositoryCreateRequest request);
        Task<LoreRepositorySnapshot> GetStatusAsync(string repositoryPath, bool scan);
        Task<string> GetFileDiffAsync(string repositoryPath, IReadOnlyList<string> paths);
        Task StageAsync(string repositoryPath, IReadOnlyList<string> paths);
        Task UnstageAsync(string repositoryPath, IReadOnlyList<string> paths);
        Task ResetAsync(string repositoryPath, IReadOnlyList<string> paths);
        Task CommitAsync(string repositoryPath, string message);
        Task SyncAsync(string repositoryPath);
        Task PushAsync(string repositoryPath, string branch);

        Task<IReadOnlyList<LoreBranchItem>> GetBranchesAsync(
            string repositoryPath,
            bool remote,
            bool includeArchived);
        Task CreateBranchAsync(string repositoryPath, string branch);
        Task SwitchBranchAsync(string repositoryPath, string branch);
        Task ArchiveBranchAsync(string repositoryPath, string branch);
        Task<LoreBranchComparison> CompareBranchesAsync(
            string repositoryPath,
            string source,
            string target);
        Task StartMergeAsync(string repositoryPath, string source, string message);
        Task ResolveMergeAsync(
            string repositoryPath,
            IReadOnlyList<string> paths,
            bool useMine);
        Task RestartMergeAsync(string repositoryPath, IReadOnlyList<string> paths);
        Task AbortMergeAsync(string repositoryPath);

        Task<IReadOnlyList<LoreRevisionItem>> GetHistoryAsync(
            string repositoryPath,
            string branch,
            uint length);
        Task<LoreRevisionDetails> GetRevisionAsync(
            string repositoryPath,
            string revision);

        Task<IReadOnlyList<LoreLockItem>> GetLocksAsync(string repositoryPath);
        Task AcquireLocksAsync(string repositoryPath, IReadOnlyList<string> paths);
        Task ReleaseLocksAsync(string repositoryPath, IReadOnlyList<string> paths);

        Task<LoreConnectionResult> TestConnectionAsync(string endpoint);
        Task<LoreConnectionResult> LoginAsync(string endpoint);
        Task<LoreConnectionResult> LoginWithExternalTokenAsync(
            string endpoint,
            string token,
            LoreExternalTokenKind tokenKind);
        Task<IReadOnlyList<LoreAccountItem>> GetAccountsAsync(string endpoint);
        Task LogoutAsync(string endpoint);
        Task LogoutAllAsync(string endpoint);
        Task<IReadOnlyList<LoreRemoteRepository>> ListRepositoriesAsync(string endpoint);
        Task CloneAsync(string repositoryUrl, string destination);
    }
}
