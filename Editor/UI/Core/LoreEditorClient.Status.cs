using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using LoreVcs.Types.Args;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed partial class LoreEditorClient
    {
        public Task<LoreRepositorySnapshot> GetStatusAsync(
            string repositoryPath,
            bool scan)
        {
            return ConvertErrorsAsync(async () =>
            {
                var snapshot = new LoreRepositorySnapshot
                {
                    RepositoryPath = repositoryPath
                };
                var sync = new object();
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreRepositoryStatusArgs
                {
                    Staged = true,
                    Scan = scan,
                    CheckDirty = true,
                    SyncPoint = true
                };

                await Lore.RepositoryStatus(globals, args)
                    .Callback((loreEvent, _) =>
                    {
                        ReportProgress(loreEvent);
                        if (loreEvent.Tag == LoreEventTag.REPOSITORY_STATUS_REVISION)
                        {
                            using var data =
                                loreEvent.GetData<LoreRepositoryStatusRevisionEventDataFFI>();
                            lock (sync)
                            {
                                snapshot.BranchName = data.BranchName;
                                snapshot.Revision =
                                    LoreEditorUtilities.HashToString(data.Revision.Data);
                                snapshot.RevisionNumber = data.RevisionNumber;
                                snapshot.LocalAhead = data.IsLocalAhead;
                                snapshot.RemoteAhead = data.IsRemoteAhead;
                                snapshot.RemoteAvailable = data.RemoteAvailable;
                                snapshot.RemoteAuthorized = data.RemoteAuthorized;
                            }
                        }
                        else if (loreEvent.Tag == LoreEventTag.REPOSITORY_STATUS_FILE)
                        {
                            using var data =
                                loreEvent.GetData<LoreRepositoryStatusFileEventDataFFI>();
                            var item = new LoreFileStatusItem
                            {
                                Path = data.Path,
                                FromPath = data.FromPath,
                                Action = data.Action.ToString(),
                                Size = data.Size,
                                Staged = data.FlagStaged,
                                Dirty = data.FlagDirty,
                                Conflict = data.FlagConflict,
                                Unresolved = data.FlagConflictUnresolved
                            };
                            lock (sync)
                                snapshot.Files.Add(item);
                        }
                    })
                    .WaitAsync();

                return snapshot;
            });
        }

        public Task<string> GetFileDiffAsync(
            string repositoryPath,
            IReadOnlyList<string> paths)
        {
            return ConvertErrorsAsync(async () =>
            {
                var patches = new StringBuilder();
                var sync = new object();
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreFileDiffArgs
                {
                    Paths = NormalizeFilePaths(repositoryPath, paths),
                    ContextLines = 3
                };

                await Lore.FileDiff(globals, args)
                    .Callback((loreEvent, _) =>
                    {
                        ReportProgress(loreEvent);
                        if (loreEvent.Tag != LoreEventTag.FILE_DIFF)
                            return;

                        using var data = loreEvent.GetData<LoreFileDiffEventDataFFI>();
                        lock (sync)
                        {
                            if (patches.Length > 0)
                                patches.AppendLine();
                            patches.AppendLine("--- " + data.Path);
                            patches.Append(data.Patch);
                        }
                    })
                    .WaitAsync();

                return patches.ToString();
            });
        }

        private static string[] ToArray(IReadOnlyList<string> values)
        {
            if (values == null || values.Count == 0)
                return System.Array.Empty<string>();
            var result = new string[values.Count];
            for (var i = 0; i < values.Count; i++)
                result[i] = values[i];
            return result;
        }
    }
}
