using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    public sealed partial class LoreManagementWindow
    {
        private readonly List<LoreBranchItem> branchItems =
            new List<LoreBranchItem>();
        private MultiColumnListView branchesList;
        private TextField newBranchName;
        private Toggle includeArchivedBranches;

        private void BuildBranchesTab()
        {
            var toolbar = new VisualElement();
            toolbar.AddToClassList("lore-toolbar");
            toolbar.Add(new Button(RefreshBranches) { text = "Refresh" });
            includeArchivedBranches = new Toggle("Archived");
            includeArchivedBranches.RegisterValueChangedCallback(_ => RefreshBranches());
            toolbar.Add(includeArchivedBranches);
            newBranchName = new TextField { label = "New branch" };
            newBranchName.AddToClassList("lore-grow");
            toolbar.Add(newBranchName);
            toolbar.Add(new Button(CreateBranch) { text = "Create" });
            content.Add(toolbar);

            branchesList = new MultiColumnListView
            {
                itemsSource = branchItems,
                selectionType = SelectionType.Single,
                showAlternatingRowBackgrounds =
                    AlternatingRowBackground.ContentOnly,
                fixedItemHeight = 22f
            };
            branchesList.AddToClassList("lore-list");
            branchesList.columns.Add(new Column
            {
                title = "Branch",
                stretchable = true,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                {
                    var item = branchItems[index];
                    BindLabel(
                        element,
                        (item.IsCurrent ? "● " : string.Empty) + item.Name);
                }
            });
            branchesList.columns.Add(new Column
            {
                title = "Location",
                width = 80f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, branchItems[index].Location)
            });
            branchesList.columns.Add(new Column
            {
                title = "Latest",
                width = 105f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, ShortHash(branchItems[index].Latest))
            });
            branchesList.columns.Add(new Column
            {
                title = "State",
                width = 75f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(
                        element,
                        branchItems[index].Archived ? "Archived" : "Active")
            });
            branchesList.selectionChanged += selected =>
            {
                foreach (var value in selected)
                {
                    if (value is LoreBranchItem branch)
                        selectedBranchName = branch.Name;
                }
            };
            content.Add(branchesList);

            var actions = new VisualElement();
            actions.AddToClassList("lore-toolbar");
            actions.Add(new Button(SwitchBranch) { text = "Switch..." });
            actions.Add(new Button(ArchiveBranch) { text = "Archive..." });
            actions.Add(new Button(PushSelectedBranch) { text = "Push" });
            actions.Add(new Button(CompareSelectedBranch)
            {
                text = "Compare & Merge..."
            });
            content.Add(actions);

            if (HasRepository())
                RefreshBranches();
        }

        private void RefreshBranches()
        {
            if (!HasRepository())
                return;
            var repositoryPath = repositoryField.value;
            var archived = includeArchivedBranches?.value ?? false;
            RunRead(
                "Refreshing branches",
                async () =>
                {
                    var localTask =
                        client.GetBranchesAsync(repositoryPath, false, archived);
                    var remoteTask =
                        client.GetBranchesAsync(repositoryPath, true, archived);
                    await Task.WhenAll(localTask, remoteTask);
                    return (Local: await localTask, Remote: await remoteTask);
                },
                result =>
                {
                    branchItems.Clear();
                    branchItems.AddRange(result.Local);
                    branchItems.AddRange(result.Remote);
                    branchesList.Rebuild();
                    RestoreSelection<LoreBranchItem>(
                        branchesList,
                        selectedBranchName,
                        item => item.Name);
                    UpdateCompareChoices();
                });
        }

        private LoreBranchItem SelectedBranch()
        {
            return branchesList?.selectedItem as LoreBranchItem;
        }

        private void CreateBranch()
        {
            if (!HasRepository() || string.IsNullOrWhiteSpace(newBranchName.value))
                return;
            var repositoryPath = repositoryField.value;
            var branch = newBranchName.value.Trim();
            RunMutation(
                "Creating branch " + branch,
                () => client.CreateBranchAsync(repositoryPath, branch),
                () =>
                {
                    newBranchName.value = string.Empty;
                    RefreshBranches();
                });
        }

        private void SwitchBranch()
        {
            var branch = SelectedBranch();
            if (branch == null || branch.IsCurrent || branch.Location == "REMOTE")
                return;

            if (snapshot != null && snapshot.HasDirtyFiles &&
                !EditorUtility.DisplayDialog(
                    "Switch with local changes?",
                    "The working tree has local changes. Continue switching branches?",
                    "Switch",
                    "Cancel"))
            {
                return;
            }
            var repositoryPath = repositoryField.value;
            RunMutation(
                "Switching to " + branch.Name,
                () => client.SwitchBranchAsync(repositoryPath, branch.Name),
                () =>
                {
                    selectedBranchName = branch.Name;
                    RefreshBranches();
                });
        }

        private void ArchiveBranch()
        {
            var branch = SelectedBranch();
            if (branch == null || branch.IsCurrent || branch.Location == "REMOTE")
                return;
            if (!EditorUtility.DisplayDialog(
                "Archive branch?",
                $"Archive '{branch.Name}'? Existing history remains available.",
                "Archive",
                "Cancel"))
            {
                return;
            }
            var repositoryPath = repositoryField.value;
            RunMutation(
                "Archiving " + branch.Name,
                () => client.ArchiveBranchAsync(repositoryPath, branch.Name),
                RefreshBranches);
        }

        private void PushSelectedBranch()
        {
            var branch = SelectedBranch();
            if (branch == null || branch.Location == "REMOTE")
                return;
            var repositoryPath = repositoryField.value;
            RunMutation(
                "Pushing " + branch.Name,
                () => client.PushAsync(repositoryPath, branch.Name),
                RefreshBranches);
        }

        private void CompareSelectedBranch()
        {
            var branch = SelectedBranch();
            if (branch == null)
                return;
            selectedBranchName = branch.Name;
            selectedTab = LoreWindowTab.CompareMerge;
            SelectTab(selectedTab);
            if (compareSource != null)
                compareSource.value = branch.Name;
        }
    }
}
