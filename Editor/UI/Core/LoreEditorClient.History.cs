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
        public Task<IReadOnlyList<LoreRevisionItem>> GetHistoryAsync(
            string repositoryPath,
            string branch,
            uint length)
        {
            return ConvertErrorsAsync<IReadOnlyList<LoreRevisionItem>>(async () =>
            {
                var revisions = new List<LoreRevisionItem>();
                var sync = new object();
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreRevisionHistoryArgs
                {
                    Branch = branch,
                    Length = length,
                    OnlyBranch = !string.IsNullOrWhiteSpace(branch)
                };
                await Lore.RevisionHistory(globals, args)
                    .Callback((loreEvent, _) =>
                    {
                        ReportProgress(loreEvent);
                        if (loreEvent.Tag != LoreEventTag.REVISION_HISTORY_ENTRY)
                            return;

                        using var data =
                            loreEvent.GetData<LoreRevisionHistoryEntryEventDataFFI>();
                        var parent = data.Parent != null && data.Parent.Length > 0
                            ? LoreEditorUtilities.HashToString(data.Parent[0])
                            : string.Empty;
                        var item = new LoreRevisionItem
                        {
                            Revision =
                                LoreEditorUtilities.HashToString(data.Revision.Data),
                            Number = data.RevisionNumber,
                            Parent = parent
                        };
                        lock (sync)
                            revisions.Add(item);
                    })
                    .WaitAsync();
                return revisions;
            });
        }

        public Task<LoreRevisionDetails> GetRevisionAsync(
            string repositoryPath,
            string revision)
        {
            return ConvertErrorsAsync(async () =>
            {
                var details = new LoreRevisionDetails { Revision = revision };
                var parent = string.Empty;
                var sync = new object();
                using (var globals = RepositoryGlobals(repositoryPath))
                using (var args = new LoreRevisionInfoArgs
                {
                    Revision = revision,
                    Delta = true,
                    Metadata = true
                })
                {
                    await Lore.RevisionInfo(globals, args)
                        .Callback((loreEvent, _) =>
                        {
                            ReportProgress(loreEvent);
                            if (loreEvent.Tag == LoreEventTag.REVISION_INFO)
                            {
                                using var data =
                                    loreEvent.GetData<LoreRevisionInfoEventDataFFI>();
                                lock (sync)
                                {
                                    details.Revision = LoreEditorUtilities.HashToString(
                                        data.Revision.Data);
                                    details.Number = data.RevisionNumber;
                                    if (data.Parent != null && data.Parent.Length > 0)
                                    {
                                        parent = LoreEditorUtilities.HashToString(
                                            data.Parent[0]);
                                    }
                                }
                            }
                            else if (loreEvent.Tag == LoreEventTag.REVISION_INFO_DELTA)
                            {
                                using var data = loreEvent.GetData<
                                    LoreRevisionInfoDeltaEventDataFFI>();
                                var change = new LoreRevisionChangeItem
                                {
                                    Path = data.Path,
                                    Action = data.Action.ToString(),
                                    Size = data.Size,
                                    Merged = data.FlagMerged
                                };
                                lock (sync)
                                    details.Changes.Add(change);
                            }
                            else if (loreEvent.Tag == LoreEventTag.METADATA)
                            {
                                using var data =
                                    loreEvent.GetData<LoreMetadataEventDataFFI>();
                                var metadata = new LoreMetadataItem
                                {
                                    Key = data.Key,
                                    Value =
                                        LoreEditorUtilities.MetadataToString(data.Value)
                                };
                                lock (sync)
                                    details.Metadata.Add(metadata);
                            }
                        })
                        .WaitAsync();
                }

                if (details.Changes.Count > 0)
                {
                    var paths = new string[details.Changes.Count];
                    for (var i = 0; i < details.Changes.Count; i++)
                        paths[i] = details.Changes[i].Path;

                    var patches = new StringBuilder();
                    using var globals = RepositoryGlobals(repositoryPath);
                    using var args = new LoreFileDiffArgs
                    {
                        Paths = paths,
                        SourceRevision = parent,
                        TargetRevision = revision,
                        ContextLines = 3
                    };
                    await Lore.FileDiff(globals, args)
                        .Callback((loreEvent, _) =>
                        {
                            ReportProgress(loreEvent);
                            if (loreEvent.Tag != LoreEventTag.FILE_DIFF)
                                return;
                            using var data =
                                loreEvent.GetData<LoreFileDiffEventDataFFI>();
                            lock (sync)
                            {
                                if (patches.Length > 0)
                                    patches.AppendLine();
                                patches.AppendLine("--- " + data.Path);
                                patches.Append(data.Patch);
                            }
                        })
                        .WaitAsync();
                    details.Diff = patches.ToString();
                }

                return details;
            });
        }

        public Task<IReadOnlyList<LoreLockItem>> GetLocksAsync(string repositoryPath)
        {
            return ConvertErrorsAsync<IReadOnlyList<LoreLockItem>>(async () =>
            {
                var locks = new List<LoreLockItem>();
                var sync = new object();
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreLockFileQueryArgs();
                await Lore.LockFileQuery(globals, args)
                    .Callback((loreEvent, _) =>
                    {
                        ReportProgress(loreEvent);
                        if (loreEvent.Tag != LoreEventTag.LOCK_FILE_QUERY)
                            return;
                        using var data =
                            loreEvent.GetData<LoreLockFileQueryEventDataFFI>();
                        var item = new LoreLockItem
                        {
                            Path = data.Path,
                            Owner = data.Owner,
                            Branch =
                                LoreEditorUtilities.HashToString(data.Branch.Data),
                            LockedAtUtc =
                                LoreEditorUtilities.UnixMillisecondsToUtc(data.LockedAt)
                        };
                        lock (sync)
                            locks.Add(item);
                    })
                    .WaitAsync();
                return locks;
            });
        }
    }
}
