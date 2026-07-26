using System.Collections.Generic;
using System.Threading.Tasks;
using LoreVcs.Types.Args;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed partial class LoreEditorClient
    {
        public Task<IReadOnlyList<LoreBranchItem>> GetBranchesAsync(
            string repositoryPath,
            bool remote,
            bool includeArchived)
        {
            return ConvertErrorsAsync<IReadOnlyList<LoreBranchItem>>(async () =>
            {
                var branches = new List<LoreBranchItem>();
                var sync = new object();
                using var globals = RepositoryGlobals(repositoryPath, remote);
                using var args = new LoreBranchListArgs { Archived = includeArchived };
                await Lore.BranchList(globals, args)
                    .Callback((loreEvent, _) =>
                    {
                        ReportProgress(loreEvent);
                        if (loreEvent.Tag != LoreEventTag.BRANCH_LIST_ENTRY)
                            return;

                        using var data =
                            loreEvent.GetData<LoreBranchListEntryEventDataFFI>();
                        var branch = new LoreBranchItem
                        {
                            Name = data.Name,
                            Category = data.Category,
                            Location = data.Location.ToString(),
                            Latest = LoreEditorUtilities.HashToString(data.Latest.Data),
                            Creator = data.Creator,
                            CreatedUtc =
                                LoreEditorUtilities.UnixMillisecondsToUtc(data.Created),
                            IsCurrent = data.IsCurrent,
                            Archived = data.Archived
                        };
                        lock (sync)
                            branches.Add(branch);
                    })
                    .WaitAsync();
                return branches;
            });
        }

        public Task<LoreBranchComparison> CompareBranchesAsync(
            string repositoryPath,
            string source,
            string target)
        {
            return ConvertErrorsAsync(async () =>
            {
                var comparison = new LoreBranchComparison
                {
                    Source = source,
                    Target = target
                };
                var sync = new object();
                using var globals = RepositoryGlobals(repositoryPath);
                using var args = new LoreBranchDiffArgs
                {
                    Source = source,
                    Target = target
                };

                await Lore.BranchDiff(globals, args)
                    .Callback((loreEvent, _) =>
                    {
                        ReportProgress(loreEvent);
                        // Branch diff nodes contain native strings and must be projected
                        // while the callback payload is alive.
                        if (loreEvent.Tag == LoreEventTag.BRANCH_DIFF_CHANGE)
                        {
                            using var data =
                                loreEvent.GetData<LoreBranchDiffChangeEventDataFFI>();
                            var node = data.Change;
                            var change = new LoreBranchChangeItem
                            {
                                Path = node.Path,
                                Action = node.Action.ToString(),
                                AutoMerged = node.Automerged
                            };
                            lock (sync)
                                comparison.Changes.Add(change);
                        }
                        else if (loreEvent.Tag == LoreEventTag.BRANCH_DIFF_CONFLICT)
                        {
                            using var data =
                                loreEvent.GetData<LoreBranchDiffConflictEventDataFFI>();
                            var sourceNode = data.SourceChange;
                            var targetNode = data.TargetChange;
                            var conflict = new LoreBranchConflictItem
                            {
                                Path = !string.IsNullOrEmpty(sourceNode.Path)
                                    ? sourceNode.Path
                                    : targetNode.Path,
                                SourceAction = sourceNode.Action.ToString(),
                                TargetAction = targetNode.Action.ToString()
                            };
                            lock (sync)
                                comparison.Conflicts.Add(conflict);
                        }
                    })
                    .WaitAsync();

                return comparison;
            });
        }
    }
}
