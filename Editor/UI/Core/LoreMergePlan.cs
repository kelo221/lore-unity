using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed class LoreMergePlan
    {
        public string RepositoryPath { get; }
        public string SourceBranch { get; }
        public string TargetBranch { get; }
        public string SourceHead { get; }
        public string TargetHead { get; }
        public string CommonAncestor { get; }
        public long ComparisonGenerationId { get; }
        public IReadOnlyList<LoreBranchChangeItem> Changes { get; }
        public IReadOnlyList<LoreBranchConflictItem> Conflicts { get; }

        public LoreMergePlan(
            string repositoryPath,
            string sourceBranch,
            string targetBranch,
            string sourceHead,
            string targetHead,
            string commonAncestor,
            long comparisonGenerationId,
            IReadOnlyList<LoreBranchChangeItem> changes,
            IReadOnlyList<LoreBranchConflictItem> conflicts)
        {
            RepositoryPath = Path.GetFullPath(repositoryPath);
            SourceBranch = sourceBranch;
            TargetBranch = targetBranch;
            SourceHead = sourceHead;
            TargetHead = targetHead;
            CommonAncestor = commonAncestor;
            ComparisonGenerationId = comparisonGenerationId;
            Changes = CloneChanges(changes);
            Conflicts = CloneConflicts(conflicts);
        }

        public bool MatchesSelection(
            string repositoryPath,
            string sourceBranch,
            string targetBranch)
        {
            return string.Equals(
                    RepositoryPath,
                    Path.GetFullPath(repositoryPath),
                    Path.DirectorySeparatorChar == '\\'
                        ? StringComparison.OrdinalIgnoreCase
                        : StringComparison.Ordinal) &&
                string.Equals(
                    SourceBranch,
                    sourceBranch,
                    StringComparison.Ordinal) &&
                string.Equals(
                    TargetBranch,
                    targetBranch,
                    StringComparison.Ordinal);
        }

        private static LoreBranchChangeItem[] CloneChanges(
            IReadOnlyList<LoreBranchChangeItem> values)
        {
            var result = new LoreBranchChangeItem[values?.Count ?? 0];
            for (var i = 0; i < result.Length; i++)
            {
                result[i] = new LoreBranchChangeItem
                {
                    Path = values[i].Path,
                    Action = values[i].Action,
                    AutoMerged = values[i].AutoMerged
                };
            }
            return result;
        }

        private static LoreBranchConflictItem[] CloneConflicts(
            IReadOnlyList<LoreBranchConflictItem> values)
        {
            var result = new LoreBranchConflictItem[values?.Count ?? 0];
            for (var i = 0; i < result.Length; i++)
            {
                result[i] = new LoreBranchConflictItem
                {
                    Path = values[i].Path,
                    SourceAction = values[i].SourceAction,
                    TargetAction = values[i].TargetAction
                };
            }
            return result;
        }
    }

    internal sealed class LoreMergePlanStaleException : Exception
    {
        public LoreMergePlanStaleException(string message)
            : base(message)
        {
        }
    }

    internal sealed class LoreMergePlanService
    {
        private readonly ILoreEditorClient client;
        private long generation;

        public LoreMergePlanService(ILoreEditorClient client)
        {
            this.client = client;
        }

        public async Task<LoreMergePlan> CreateAsync(
            string repositoryPath,
            string sourceBranch,
            string targetBranch)
        {
            if (string.Equals(
                sourceBranch,
                targetBranch,
                StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "Source and target branches must be different.");
            }

            var branchesBefore = await client.GetBranchesAsync(
                repositoryPath,
                false,
                false);
            var sourceBefore = FindBranch(branchesBefore, sourceBranch);
            var targetBefore = FindBranch(branchesBefore, targetBranch);
            var sourceName = sourceBefore.Name;
            var targetName = targetBefore.Name;
            var sourceHead = sourceBefore.Latest;
            var targetHead = targetBefore.Latest;

            var comparison = await client.CompareBranchesAsync(
                repositoryPath,
                sourceBranch,
                targetBranch);

            var branchesAfter = await client.GetBranchesAsync(
                repositoryPath,
                false,
                false);
            var sourceAfter = FindBranch(branchesAfter, sourceBranch);
            var targetAfter = FindBranch(branchesAfter, targetBranch);
            if (!string.Equals(
                    sourceHead,
                    sourceAfter.Latest,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    targetHead,
                    targetAfter.Latest,
                    StringComparison.Ordinal))
            {
                throw new LoreMergePlanStaleException(
                    "A branch head changed while the comparison was generated. " +
                    "Compare the branches again.");
            }

            // Lore 0.8.5 computes the common ancestor internally but does not
            // expose its revision through the branch-diff event stream.
            return new LoreMergePlan(
                repositoryPath,
                sourceName,
                targetName,
                sourceHead,
                targetHead,
                string.Empty,
                Interlocked.Increment(ref generation),
                comparison.Changes,
                comparison.Conflicts);
        }

        public async Task ValidateAndMergeAsync(
            LoreMergePlan plan,
            string message)
        {
            if (plan == null)
                throw new ArgumentNullException(nameof(plan));

            var branches = await client.GetBranchesAsync(
                plan.RepositoryPath,
                false,
                false);
            var source = FindBranch(branches, plan.SourceBranch);
            var target = FindBranch(branches, plan.TargetBranch);

            if (!target.IsCurrent)
            {
                throw new LoreMergePlanStaleException(
                    $"'{plan.TargetBranch}' is no longer the current branch. " +
                    "Switch back and compare again.");
            }
            if (!string.Equals(
                    source.Latest,
                    plan.SourceHead,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    target.Latest,
                    plan.TargetHead,
                    StringComparison.Ordinal))
            {
                throw new LoreMergePlanStaleException(
                    "A reviewed branch head changed. Compare the branches again " +
                    "before merging.");
            }

            await client.StartMergeAsync(
                plan.RepositoryPath,
                plan.SourceBranch,
                message);
        }

        private static LoreBranchItem FindBranch(
            IReadOnlyList<LoreBranchItem> branches,
            string name)
        {
            for (var i = 0; i < branches.Count; i++)
            {
                if (string.Equals(
                    branches[i].Name,
                    name,
                    StringComparison.Ordinal))
                {
                    return branches[i];
                }
            }

            throw new LoreMergePlanStaleException(
                $"Branch '{name}' is no longer available. Refresh and compare again.");
        }
    }
}
