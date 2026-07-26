using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using LoreVcs.Types;
using LoreVcs.Types.Args;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed partial class LoreEditorClient : ILoreEditorClient
    {
        private static readonly LoreRepositoryMutationQueue MutationQueue =
            new LoreRepositoryMutationQueue();
        private string selectedBrokerAuthUrl = string.Empty;
        private string selectedUserId = string.Empty;
        private string trustedLoginHost = string.Empty;

        public event Action<string> ProgressChanged;

        public void ConfigureAuthentication(
            string brokerAuthUrl,
            string userId,
            string loginHost)
        {
            selectedBrokerAuthUrl = brokerAuthUrl?.Trim() ?? string.Empty;
            selectedUserId = userId?.Trim() ?? string.Empty;
            trustedLoginHost = loginHost?.Trim() ?? string.Empty;
        }

        private LoreGlobalArgs RepositoryGlobals(
            string repositoryPath,
            bool remote = false)
        {
            return new LoreGlobalArgs
            {
                RepositoryPath = repositoryPath ?? string.Empty,
                Identity = selectedUserId,
                Remote = remote
            };
        }

        internal string SelectedUserIdForTests => selectedUserId;
        internal string SelectedBrokerAuthUrlForTests => selectedBrokerAuthUrl;
        internal string TrustedLoginHostForTests => trustedLoginHost;

        private static Task RunMutationAsync(
            string repositoryPath,
            Func<Task> operation)
        {
            return MutationQueue.RunAsync(repositoryPath, operation);
        }

        private static Task RunNamedMutationAsync(
            string mutationKey,
            Func<Task> operation)
        {
            return MutationQueue.RunNamedAsync(mutationKey, operation);
        }

        private static async Task<T> ConvertErrorsAsync<T>(
            Func<Task<T>> operation,
            IReadOnlyList<string> secrets = null)
        {
            try
            {
                return await operation();
            }
            catch (LoreOperationException)
            {
                throw;
            }
            catch (Exception exception)
            {
                var message = LoreSecretRedactor.Redact(
                    LoreEditorUtilities.FriendlyError(exception),
                    secrets);
                var safeInner = secrets == null
                    ? exception
                    : new InvalidOperationException(
                        LoreSecretRedactor.Redact(
                            exception.ToString(),
                            secrets));
                throw new LoreOperationException(
                    message,
                    safeInner);
            }
        }

        private static async Task ConvertErrorsAsync(Func<Task> operation)
        {
            await ConvertErrorsAsync(async () =>
            {
                await operation();
                return true;
            });
        }

        private static string[] NormalizeFilePaths(
            string repositoryPath,
            IReadOnlyList<string> paths)
        {
            var result = ToArray(paths);
            for (var i = 0; i < result.Length; i++)
            {
                if (!Path.IsPathRooted(result[i]))
                    result[i] = Path.GetFullPath(Path.Combine(repositoryPath, result[i]));
            }
            return result;
        }

        private Task<int> WaitWithProgress<T>(LoreExecutor<T> executor)
        {
            return executor.Callback(ReportProgress).WaitAsync();
        }

        private void ReportProgress(LoreEventFFI loreEvent, ulong _ = 0)
        {
            var tag = loreEvent.Tag.ToString();
            if (loreEvent.Tag != LoreEventTag.PROGRESS &&
                tag.IndexOf("PROGRESS", StringComparison.Ordinal) < 0)
            {
                return;
            }
            ProgressChanged?.Invoke(
                tag.Replace('_', ' ').ToLowerInvariant());
        }
    }
}
