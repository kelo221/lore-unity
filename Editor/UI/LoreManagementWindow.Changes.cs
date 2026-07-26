using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    public sealed partial class LoreManagementWindow
    {
        private readonly List<LoreFileStatusItem> changeItems =
            new List<LoreFileStatusItem>();
        private MultiColumnListView changesList;
        private TextField changesFilter;
        private TextField changesDiff;
        private TextField commitMessage;
        private Label repositorySummary;

        private void BuildChangesTab()
        {
            var toolbar = new VisualElement();
            toolbar.AddToClassList("lore-toolbar");
            toolbar.Add(new Button(() => RefreshChanges(false)) { text = "Refresh" });
            toolbar.Add(new Button(() => RefreshChanges(true)) { text = "Full Rescan" });
            changesFilter = new TextField { label = "Filter" };
            changesFilter.AddToClassList("lore-grow");
            changesFilter.RegisterValueChangedCallback(_ => ApplyChangesFilter());
            toolbar.Add(changesFilter);
            content.Add(toolbar);

            repositorySummary = new Label("No repository selected.");
            content.Add(repositorySummary);

            var split = new TwoPaneSplitView(
                0,
                420f,
                TwoPaneSplitViewOrientation.Horizontal);
            changesList = CreateChangesList();
            split.Add(changesList);

            var details = new VisualElement();
            details.AddToClassList("lore-details");
            changesDiff = new TextField("Unified diff")
            {
                multiline = true,
                isReadOnly = true
            };
            changesDiff.AddToClassList("lore-diff");
            details.Add(changesDiff);
            split.Add(details);
            content.Add(split);

            var actions = new VisualElement();
            actions.AddToClassList("lore-toolbar");
            actions.Add(new Button(StageSelected) { text = "Stage" });
            actions.Add(new Button(UnstageSelected) { text = "Unstage" });
            actions.Add(new Button(ResetSelected) { text = "Reset..." });
            commitMessage = new TextField { label = "Commit message" };
            commitMessage.AddToClassList("lore-grow");
            actions.Add(commitMessage);
            actions.Add(new Button(Commit) { text = "Commit" });
            actions.Add(new Button(Sync) { text = "Sync" });
            actions.Add(new Button(PushCurrentBranch) { text = "Push" });
            content.Add(actions);

            if (HasRepository())
                RefreshChanges(false);
        }

        private MultiColumnListView CreateChangesList()
        {
            var view = new MultiColumnListView
            {
                itemsSource = changeItems,
                selectionType = SelectionType.Multiple,
                showAlternatingRowBackgrounds =
                    AlternatingRowBackground.ContentOnly,
                fixedItemHeight = 22f
            };
            view.AddToClassList("lore-list");
            view.columns.Add(new Column
            {
                name = "state",
                title = "State",
                width = 110f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, changeItems[index].State)
            });
            view.columns.Add(new Column
            {
                name = "action",
                title = "Action",
                width = 70f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, changeItems[index].Action)
            });
            view.columns.Add(new Column
            {
                name = "path",
                title = "Path",
                stretchable = true,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, changeItems[index].Path)
            });
            view.selectionChanged += OnChangeSelection;
            return view;
        }

        private void RefreshChanges(bool scan)
        {
            if (!HasRepository())
                return;
            var path = repositoryField.value;
            RunRead(
                scan ? "Scanning working tree" : "Refreshing changes",
                () => client.GetStatusAsync(path, scan),
                result =>
                {
                    snapshot = result;
                    ApplyChangesFilter();
                    repositorySummary.text =
                        $"{result.BranchName}  r{result.RevisionNumber}  " +
                        $"{result.Files.Count} change(s)" +
                        (result.LocalAhead ? "  Local ahead" : string.Empty) +
                        (result.RemoteAhead ? "  Remote ahead" : string.Empty);
                    RestoreSelection<LoreFileStatusItem>(
                        changesList,
                        selectedFilePath,
                        item => item.Path);
                });
        }

        private void ApplyChangesFilter()
        {
            changeItems.Clear();
            var filter = changesFilter?.value ?? string.Empty;
            if (snapshot != null)
            {
                for (var i = 0; i < snapshot.Files.Count; i++)
                {
                    var item = snapshot.Files[i];
                    if (string.IsNullOrWhiteSpace(filter) ||
                        item.Path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        item.State.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        changeItems.Add(item);
                    }
                }
            }
            changesList?.Rebuild();
        }

        private void OnChangeSelection(IEnumerable<object> selected)
        {
            var paths = new List<string>();
            foreach (var value in selected)
            {
                if (value is LoreFileStatusItem item)
                {
                    paths.Add(item.Path);
                    selectedFilePath = item.Path;
                }
            }
            if (paths.Count == 0 || !HasRepository())
            {
                changesDiff.value = string.Empty;
                return;
            }

            var repositoryPath = repositoryField.value;
            RunRead(
                "Loading diff",
                () => client.GetFileDiffAsync(repositoryPath, paths),
                patch => changesDiff.value = string.IsNullOrEmpty(patch)
                    ? "No textual diff is available for this selection."
                    : patch);
        }

        private List<string> SelectedChangePaths()
        {
            var paths = new List<string>();
            if (changesList == null)
                return paths;
            foreach (var value in changesList.selectedItems)
            {
                if (value is LoreFileStatusItem item)
                    paths.Add(item.Path);
            }
            return paths;
        }

        private void StageSelected()
        {
            MutateSelectedChanges("Staging files", client.StageAsync);
        }

        private void UnstageSelected()
        {
            MutateSelectedChanges("Unstaging files", client.UnstageAsync);
        }

        private void ResetSelected()
        {
            var paths = SelectedChangePaths();
            if (paths.Count == 0)
                return;
            if (!EditorUtility.DisplayDialog(
                "Reset Lore files?",
                "Discard changes in the selected paths? This cannot be undone.",
                "Reset",
                "Cancel"))
            {
                return;
            }
            var repositoryPath = repositoryField.value;
            RunMutation(
                "Resetting files",
                () => client.ResetAsync(repositoryPath, paths),
                () => RefreshChanges(false));
        }

        private void MutateSelectedChanges(
            string name,
            Func<string, IReadOnlyList<string>, Task> operation)
        {
            var paths = SelectedChangePaths();
            if (paths.Count == 0 || !HasRepository())
                return;
            var repositoryPath = repositoryField.value;
            RunMutation(
                name,
                () => operation(repositoryPath, paths),
                () => RefreshChanges(false));
        }

        private void Commit()
        {
            if (!HasRepository() || string.IsNullOrWhiteSpace(commitMessage.value))
            {
                ShowError(
                    "Enter a commit message before committing.",
                    "Lore commits require a non-empty message.");
                return;
            }
            var repositoryPath = repositoryField.value;
            var message = commitMessage.value.Trim();
            RunMutation(
                "Committing staged changes",
                () => client.CommitAsync(repositoryPath, message),
                () =>
                {
                    commitMessage.value = string.Empty;
                    RefreshChanges(false);
                });
        }

        private void Sync()
        {
            if (!HasRepository())
                return;
            var repositoryPath = repositoryField.value;
            RunMutation(
                "Synchronizing repository",
                () => client.SyncAsync(repositoryPath),
                () => RefreshChanges(false));
        }

        private void PushCurrentBranch()
        {
            if (!HasRepository())
                return;
            var branch = snapshot?.BranchName ?? string.Empty;
            if (string.IsNullOrWhiteSpace(branch))
            {
                ShowError("Refresh status before pushing.", string.Empty);
                return;
            }
            var repositoryPath = repositoryField.value;
            RunMutation(
                "Pushing " + branch,
                () => client.PushAsync(repositoryPath, branch),
                () => RefreshChanges(false));
        }

        private static void RestoreSelection<T>(
            BaseVerticalCollectionView view,
            string key,
            Func<T, string> getKey)
        {
            if (view == null || string.IsNullOrWhiteSpace(key) ||
                view.itemsSource == null)
            {
                return;
            }
            for (var i = 0; i < view.itemsSource.Count; i++)
            {
                if (view.itemsSource[i] is T item &&
                    string.Equals(getKey(item), key, StringComparison.Ordinal))
                {
                    view.SetSelection(i);
                    return;
                }
            }
        }
    }
}
