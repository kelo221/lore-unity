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
            var pageHeader = CreatePageHeader("Branches");
            var toolbar = new VisualElement();
            toolbar.AddToClassList("lore-toolbar");
            toolbar.Add(new Button(RefreshBranches) { text = "Refresh" });
            includeArchivedBranches = new Toggle("Archived");
            includeArchivedBranches.RegisterValueChangedCallback(_ => RefreshBranches());
            toolbar.Add(includeArchivedBranches);
            newBranchName = new TextField { label = "New branch" };
            newBranchName.AddToClassList("lore-grow");
            toolbar.Add(newBranchName);
            var create = new Button(CreateBranch) { text = "Create" };
            create.AddToClassList("lore-primary-button");
            toolbar.Add(create);
            pageHeader.Add(toolbar);
            content.Add(pageHeader);

            branchesList = new MultiColumnListView
            {
                itemsSource = branchItems,
                selectionType = SelectionType.Single,
                showAlternatingRowBackgrounds =
                    AlternatingRowBackground.None,
                fixedItemHeight = 28f
            };
            branchesList.AddToClassList("lore-list");
            branchesList.AddToClassList("lore-card");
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
            actions.AddToClassList("lore-action-bar");
            actions.Add(new Button(SwitchBranch) { text = "Switch..." });
            var archive = new Button(ArchiveBranch) { text = "Archive..." };
            archive.AddToClassList("lore-danger-button");
            actions.Add(archive);
            actions.Add(new Button(PushSelectedBranch) { text = "Push" });
            var compare = new Button(CompareSelectedBranch)
            {
                text = "Compare & Merge..."
            };
            compare.AddToClassList("lore-primary-button");
            actions.Add(compare);
            content.Add(actions);

            if (HasRepository())
                RefreshBranches();
        }

        private void RefreshBranches()
        {
            if (!HasRepository())
                return;
            var repositoryPath = RepositoryPath;
            var archived = includeArchivedBranches?.value ?? false;
            var includeRemote = snapshot?.RemoteAvailable ?? false;
            RunRead(
                "Refreshing branches",
                async () =>
                {
                    var localTask = client.GetBranchesAsync(
                        repositoryPath,
                        false,
                        archived);
                    Task<IReadOnlyList<LoreBranchItem>> remoteTask;
                    if (includeRemote)
                    {
                        remoteTask = client.GetBranchesAsync(
                            repositoryPath,
                            true,
                            archived);
                    }
                    else
                    {
                        remoteTask = Task.FromResult<IReadOnlyList<LoreBranchItem>>(
                            System.Array.Empty<LoreBranchItem>());
                    }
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
            var repositoryPath = RepositoryPath;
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
            var repositoryPath = RepositoryPath;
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
            var repositoryPath = RepositoryPath;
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
            var repositoryPath = RepositoryPath;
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
