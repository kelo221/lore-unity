using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    public sealed partial class LoreManagementWindow
    {
        private readonly List<object> comparisonItems = new List<object>();
        private PopupField<string> compareSource;
        private PopupField<string> compareTarget;
        private MultiColumnListView comparisonList;
        private LoreBranchComparison comparison;
        private TextField mergeMessage;

        private void BuildCompareMergeTab()
        {
            var notice = new VisualElement();
            notice.AddToClassList("lore-notice");
            notice.Add(new Label(
                "Lore does not yet expose pull-request or code-review APIs. " +
                "This view compares branches using Lore's common ancestor and " +
                "merges directly into the current branch."));
            notice.Add(new Button(() => Application.OpenURL(
                "https://epicgames.github.io/lore/roadmap/#web-client-and-code-review-tools"))
            {
                text = "Lore review tooling roadmap"
            });
            content.Add(notice);

            var choices = BranchChoices();
            var current = CurrentBranchName();
            var source = choices.Contains(selectedBranchName)
                ? selectedBranchName
                : choices.Count > 0 ? choices[0] : string.Empty;
            compareSource = new PopupField<string>("Source", choices, source);
            compareTarget = new PopupField<string>("Target", choices, current);
            var toolbar = new VisualElement();
            toolbar.AddToClassList("lore-toolbar");
            toolbar.Add(compareSource);
            toolbar.Add(compareTarget);
            toolbar.Add(new Button(CompareBranches) { text = "Compare" });
            toolbar.Add(new Button(RefreshCompareBranches) { text = "Refresh branches" });
            content.Add(toolbar);

            comparisonList = new MultiColumnListView
            {
                itemsSource = comparisonItems,
                selectionType = SelectionType.Multiple,
                showAlternatingRowBackgrounds =
                    AlternatingRowBackground.ContentOnly,
                fixedItemHeight = 22f
            };
            comparisonList.AddToClassList("lore-list");
            comparisonList.columns.Add(new Column
            {
                title = "Kind",
                width = 80f,
                makeCell = CellLabel,
                bindCell = (element, index) => BindLabel(
                    element,
                    comparisonItems[index] is LoreBranchConflictItem
                        ? "Conflict"
                        : "Change")
            });
            comparisonList.columns.Add(new Column
            {
                title = "Path",
                stretchable = true,
                makeCell = CellLabel,
                bindCell = (element, index) => BindLabel(
                    element,
                    ComparisonPath(comparisonItems[index]))
            });
            comparisonList.columns.Add(new Column
            {
                title = "Action",
                width = 130f,
                makeCell = CellLabel,
                bindCell = (element, index) => BindLabel(
                    element,
                    ComparisonAction(comparisonItems[index]))
            });
            content.Add(comparisonList);

            var actions = new VisualElement();
            actions.AddToClassList("lore-toolbar");
            mergeMessage = new TextField { label = "Merge message" };
            mergeMessage.AddToClassList("lore-grow");
            actions.Add(mergeMessage);
            actions.Add(new Button(MergeComparedBranch) { text = "Merge..." });
            actions.Add(new Button(() => ResolveSelectedConflicts(true))
            {
                text = "Mark Mine"
            });
            actions.Add(new Button(() => ResolveSelectedConflicts(false))
            {
                text = "Mark Theirs"
            });
            actions.Add(new Button(RestartSelectedConflicts) { text = "Restart..." });
            actions.Add(new Button(AbortMerge) { text = "Abort Merge..." });
            content.Add(actions);

            if (choices.Count == 0 && HasRepository())
                RefreshCompareBranches();
        }

        private void RefreshCompareBranches()
        {
            if (!HasRepository())
                return;
            var repositoryPath = repositoryField.value;
            RunRead(
                "Refreshing branches",
                () => client.GetBranchesAsync(repositoryPath, false, false),
                result =>
                {
                    branchItems.Clear();
                    branchItems.AddRange(result);
                    UpdateCompareChoices();
                });
        }

        private void UpdateCompareChoices()
        {
            if (compareSource == null || compareTarget == null)
                return;
            var choices = BranchChoices();
            compareSource.choices = choices;
            compareTarget.choices = choices;
            if (choices.Count == 0)
                return;
            if (!choices.Contains(compareSource.value))
                compareSource.value = choices[0];
            var current = CurrentBranchName();
            compareTarget.value = choices.Contains(current) ? current : choices[0];
        }

        private List<string> BranchChoices()
        {
            var choices = new List<string>();
            for (var i = 0; i < branchItems.Count; i++)
            {
                var name = branchItems[i].Name;
                if (!string.IsNullOrWhiteSpace(name) && !choices.Contains(name))
                    choices.Add(name);
            }
            if (choices.Count == 0 && !string.IsNullOrWhiteSpace(snapshot?.BranchName))
                choices.Add(snapshot.BranchName);
            if (choices.Count == 0)
                choices.Add(string.Empty);
            return choices;
        }

        private string CurrentBranchName()
        {
            for (var i = 0; i < branchItems.Count; i++)
            {
                if (branchItems[i].IsCurrent)
                    return branchItems[i].Name;
            }
            return snapshot?.BranchName ?? string.Empty;
        }

        private void CompareBranches()
        {
            if (!HasRepository() ||
                string.IsNullOrWhiteSpace(compareSource.value) ||
                string.IsNullOrWhiteSpace(compareTarget.value))
            {
                return;
            }
            var repositoryPath = repositoryField.value;
            var source = compareSource.value;
            var target = compareTarget.value;
            RunRead(
                $"Comparing {source} to {target}",
                () => client.CompareBranchesAsync(repositoryPath, source, target),
                result =>
                {
                    comparison = result;
                    comparisonItems.Clear();
                    comparisonItems.AddRange(result.Conflicts);
                    comparisonItems.AddRange(result.Changes);
                    comparisonList.Rebuild();
                });
        }

        private void MergeComparedBranch()
        {
            if (comparison == null)
                return;
            var current = CurrentBranchName();
            if (!string.Equals(compareTarget.value, current))
            {
                ShowError(
                    "Lore can only merge into the current branch.",
                    $"Switch to '{compareTarget.value}' first, then compare again.");
                return;
            }
            if (!EditorUtility.DisplayDialog(
                "Merge branch?",
                $"Merge '{compareSource.value}' into current branch '{current}'?",
                "Merge",
                "Cancel"))
            {
                return;
            }
            var repositoryPath = repositoryField.value;
            var source = compareSource.value;
            var message = mergeMessage.value;
            RunMutation(
                "Merging " + source,
                () => client.StartMergeAsync(repositoryPath, source, message),
                CompareBranches);
        }

        private List<string> SelectedConflictPaths()
        {
            var paths = new List<string>();
            if (comparisonList == null)
                return paths;
            foreach (var value in comparisonList.selectedItems)
            {
                if (value is LoreBranchConflictItem conflict)
                    paths.Add(conflict.Path);
            }
            return paths;
        }

        private void ResolveSelectedConflicts(bool mine)
        {
            var paths = SelectedConflictPaths();
            if (paths.Count == 0)
                return;
            var repositoryPath = repositoryField.value;
            RunMutation(
                mine ? "Marking conflicts mine" : "Marking conflicts theirs",
                () => client.ResolveMergeAsync(repositoryPath, paths, mine),
                CompareBranches);
        }

        private void RestartSelectedConflicts()
        {
            var paths = SelectedConflictPaths();
            if (paths.Count == 0 ||
                !EditorUtility.DisplayDialog(
                    "Restart conflict resolution?",
                    "Discard conflict resolutions for the selected paths?",
                    "Restart",
                    "Cancel"))
            {
                return;
            }
            var repositoryPath = repositoryField.value;
            RunMutation(
                "Restarting conflict resolution",
                () => client.RestartMergeAsync(repositoryPath, paths),
                CompareBranches);
        }

        private void AbortMerge()
        {
            if (!HasRepository() ||
                !EditorUtility.DisplayDialog(
                    "Abort merge?",
                    "Abort the active Lore merge and restore its pre-merge state?",
                    "Abort Merge",
                    "Cancel"))
            {
                return;
            }
            var repositoryPath = repositoryField.value;
            RunMutation(
                "Aborting merge",
                () => client.AbortMergeAsync(repositoryPath),
                CompareBranches);
        }

        private static string ComparisonPath(object item)
        {
            if (item is LoreBranchConflictItem conflict)
                return conflict.Path;
            return item is LoreBranchChangeItem change ? change.Path : string.Empty;
        }

        private static string ComparisonAction(object item)
        {
            if (item is LoreBranchConflictItem conflict)
                return conflict.SourceAction + " / " + conflict.TargetAction;
            return item is LoreBranchChangeItem change
                ? change.Action + (change.AutoMerged ? " (auto)" : string.Empty)
                : string.Empty;
        }
    }
}
