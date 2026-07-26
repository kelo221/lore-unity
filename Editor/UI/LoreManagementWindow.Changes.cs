using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    public sealed partial class LoreManagementWindow
    {
        private readonly List<LoreFileStatusItem> changeItems =
            new List<LoreFileStatusItem>();
        private ListView changesList;
        private TextField changesFilter;
        private LoreDiffView changesDiff;
        private TextField commitSummary;
        private TextField commitDescription;
        private Label repositorySummary;
        private Label changesCountLabel;
        private Label selectedDiffPath;
        private Button stageAllButton;
        private Button commitButton;

        private void BuildChangesTab()
        {
            var pageHeader = CreatePageHeader("Changes");
            var refresh = new Button(() => RefreshChanges(false)) { text = "Refresh" };
            var scan = new Button(() => RefreshChanges(true)) { text = "Full Rescan" };
            pageHeader.Add(refresh);
            pageHeader.Add(scan);
            content.Add(pageHeader);

            var split = new TwoPaneSplitView(
                0,
                compactLayout ? 250f : changesSidebarWidth,
                compactLayout
                    ? TwoPaneSplitViewOrientation.Vertical
                    : TwoPaneSplitViewOrientation.Horizontal);
            split.AddToClassList("lore-main-split");

            var sidebar = BuildChangesSidebar();
            if (!compactLayout)
            {
                sidebar.RegisterCallback<GeometryChangedEvent>(change =>
                {
                    if (change.newRect.width >= 260f)
                        changesSidebarWidth = change.newRect.width;
                });
            }
            split.Add(sidebar);
            split.Add(BuildChangesDiffPanel());
            content.Add(split);

            if (HasRepository())
                RefreshChanges(false);
        }

        private VisualElement BuildChangesSidebar()
        {
            var sidebar = new VisualElement();
            sidebar.AddToClassList("lore-sidebar");

            changesFilter = new TextField
            {
                value = changesFilterState,
                tooltip = "Filter by path, action, or state"
            };
            changesFilter.AddToClassList("lore-filter-field");
            changesFilter.RegisterValueChangedCallback(change =>
            {
                changesFilterState = change.newValue ?? string.Empty;
                ApplyChangesFilter();
            });
            sidebar.Add(changesFilter);

            var summaryRow = new VisualElement();
            summaryRow.AddToClassList("lore-sidebar-summary");
            stageAllButton = new Button(ToggleStageAll);
            stageAllButton.AddToClassList("lore-stage-all");
            summaryRow.Add(stageAllButton);
            changesCountLabel = new Label("0 changed files");
            changesCountLabel.AddToClassList("lore-muted");
            summaryRow.Add(changesCountLabel);
            sidebar.Add(summaryRow);

            repositorySummary = new Label("Loading repository status…");
            repositorySummary.AddToClassList("lore-repository-summary");
            sidebar.Add(repositorySummary);

            changesList = new ListView
            {
                itemsSource = changeItems,
                selectionType = SelectionType.Multiple,
                fixedItemHeight = 48f,
                virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                showAlternatingRowBackgrounds = AlternatingRowBackground.None,
                makeItem = MakeChangeRow,
                bindItem = BindChangeRow
            };
            changesList.AddToClassList("lore-file-list");
            changesList.selectionChanged += OnChangeSelection;
            sidebar.Add(changesList);
            sidebar.Add(BuildCommitPanel());
            return sidebar;
        }

        private VisualElement BuildCommitPanel()
        {
            var panel = new VisualElement();
            panel.AddToClassList("lore-commit-panel");

            var title = new Label("Commit staged files");
            title.AddToClassList("lore-section-title");
            panel.Add(title);

            commitSummary = new TextField
            {
                value = commitSummaryState,
                tooltip = "Summary (required)"
            };
            commitSummary.AddToClassList("lore-commit-summary");
            commitSummary.RegisterValueChangedCallback(change =>
            {
                commitSummaryState = change.newValue ?? string.Empty;
                UpdateCommitPanel();
            });
            panel.Add(commitSummary);

            commitDescription = new TextField
            {
                value = commitDescriptionState,
                multiline = true,
                tooltip = "Description (optional)"
            };
            commitDescription.AddToClassList("lore-commit-description");
            commitDescription.RegisterValueChangedCallback(change =>
            {
                commitDescriptionState = change.newValue ?? string.Empty;
            });
            panel.Add(commitDescription);

            commitButton = new Button(Commit);
            commitButton.AddToClassList("lore-primary-button");
            panel.Add(commitButton);
            UpdateCommitPanel();
            return panel;
        }

        private VisualElement BuildChangesDiffPanel()
        {
            var panel = new VisualElement();
            panel.AddToClassList("lore-diff-panel");

            var header = new VisualElement();
            header.AddToClassList("lore-diff-header");
            selectedDiffPath = new Label("Select a file to view its diff");
            selectedDiffPath.AddToClassList("lore-diff-path");
            header.Add(selectedDiffPath);
            var reset = new Button(ResetSelected) { text = "Reset…" };
            reset.AddToClassList("lore-danger-button");
            header.Add(reset);
            panel.Add(header);

            changesDiff = new LoreDiffView();
            panel.Add(changesDiff);
            return panel;
        }

        private VisualElement MakeChangeRow()
        {
            var row = new VisualElement();
            row.AddToClassList("lore-file-row");

            var toggle = new Toggle { name = "stage-toggle" };
            toggle.AddToClassList("lore-file-stage-toggle");
            toggle.RegisterValueChangedCallback(change =>
            {
                if (toggle.userData is LoreFileStatusItem item)
                    SetFileStaged(item, change.newValue);
            });
            row.Add(toggle);

            var labels = new VisualElement();
            labels.AddToClassList("lore-file-labels");
            var directory = new Label { name = "directory" };
            directory.AddToClassList("lore-file-directory");
            labels.Add(directory);
            var fileName = new Label { name = "filename" };
            fileName.AddToClassList("lore-file-name");
            labels.Add(fileName);
            row.Add(labels);

            var state = new VisualElement();
            state.AddToClassList("lore-file-state");
            var badge = new Label { name = "action" };
            badge.AddToClassList("lore-status-badge");
            state.Add(badge);
            var stateLabel = new Label { name = "state" };
            stateLabel.AddToClassList("lore-file-state-label");
            state.Add(stateLabel);
            row.Add(state);

            row.AddManipulator(new ContextualMenuManipulator(menu =>
            {
                if (!(row.userData is LoreFileStatusItem item))
                    return;

                if (item.Staged && item.Dirty && !item.Conflict)
                {
                    menu.menu.AppendAction(
                        "Stage latest",
                        _ => StagePaths(new[] { item.Path }));
                }
                menu.menu.AppendAction(
                    item.Staged ? "Unstage" : "Stage",
                    _ => SetFileStaged(item, !item.Staged),
                    item.Conflict || item.Unresolved
                        ? DropdownMenuAction.Status.Disabled
                        : DropdownMenuAction.Status.Normal);
                menu.menu.AppendSeparator();
                menu.menu.AppendAction(
                    "Reset…",
                    _ => ResetPaths(new[] { item.Path }));
            }));
            return row;
        }

        private void BindChangeRow(VisualElement element, int index)
        {
            var item = changeItems[index];
            element.userData = item;

            var toggle = element.Q<Toggle>("stage-toggle");
            toggle.userData = item;
            toggle.SetValueWithoutNotify(item.Staged);
            toggle.SetEnabled(!item.Conflict && !item.Unresolved);
            toggle.tooltip = item.Staged && item.Dirty
                ? "Staged content has newer working tree edits. Use Stage latest."
                : item.State;

            var directory = Path.GetDirectoryName(item.Path) ?? string.Empty;
            if (!string.IsNullOrEmpty(directory))
                directory = directory.Replace('\\', '/') + "/";
            element.Q<Label>("directory").text = directory;
            element.Q<Label>("filename").text = Path.GetFileName(item.Path);
            element.Q<Label>("action").text = ShortAction(item.Action);
            element.Q<Label>("state").text = item.State;
            element.EnableInClassList(
                "lore-file-row--conflict",
                item.Conflict || item.Unresolved);
            element.EnableInClassList(
                "lore-file-row--staged-dirty",
                item.Staged && item.Dirty);
        }

        private void RefreshChanges(bool scan)
        {
            if (!HasRepository())
                return;
            var path = RepositoryPath;
            RunRead(
                scan ? "Scanning working tree" : "Refreshing changes",
                () => client.GetStatusAsync(path, scan),
                result =>
                {
                    snapshot = result;
                    ApplyChangesFilter();
                    repositorySummary.text =
                        "Revision " + result.RevisionNumber +
                        (result.LocalAhead ? "  ·  Local ahead" : string.Empty) +
                        (result.RemoteAhead ? "  ·  Remote ahead" : string.Empty);
                    UpdateProjectHeader();
                    UpdateChangesSummary();
                    RestoreSelection<LoreFileStatusItem>(
                        changesList,
                        selectedFilePath,
                        item => item.Path);
                });
        }

        private void ApplyChangesFilter()
        {
            changeItems.Clear();
            var filter = changesFilterState;
            if (snapshot != null)
            {
                for (var i = 0; i < snapshot.Files.Count; i++)
                {
                    var item = snapshot.Files[i];
                    if (string.IsNullOrWhiteSpace(filter) ||
                        item.Path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        item.State.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        item.Action.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        changeItems.Add(item);
                    }
                }
            }
            changesList?.Rebuild();
            RestoreSelection<LoreFileStatusItem>(
                changesList,
                selectedFilePath,
                item => item.Path);
            UpdateChangesSummary();
        }

        private void UpdateChangesSummary()
        {
            var changed = snapshot?.Files.Count ?? 0;
            var staged = StagedCount();
            changesCountLabel.text = changed == 1
                ? "1 changed file"
                : changed + " changed files";

            var stageAllState = LoreChangesPresentation.StageAllState(snapshot);
            var allStaged = stageAllState == LoreStageAllState.All;
            var mixed = stageAllState == LoreStageAllState.Mixed;
            stageAllButton.text = allStaged
                ? "Unstage all"
                : mixed ? "Stage all  —" : "Stage all";
            stageAllButton.EnableInClassList("lore-stage-all--mixed", mixed);
            stageAllButton.SetEnabled(
                stageAllState != LoreStageAllState.Disabled);
            UpdateCommitPanel();

            if (tabButtons.TryGetValue(LoreWindowTab.Changes, out var changesTab))
                changesTab.text = changed > 0 ? "Changes  " + changed : "Changes";
        }

        private void UpdateCommitPanel()
        {
            if (commitButton == null)
                return;

            var staged = StagedCount();
            var branch = snapshot?.BranchName ?? "current branch";
            commitButton.text =
                "Commit " + staged + (staged == 1 ? " file to " : " files to ") + branch;
            commitButton.SetEnabled(
                LoreChangesPresentation.CanCommit(snapshot, commitSummaryState) &&
                !mutationActive);
        }

        private int StagedCount()
        {
            var count = 0;
            if (snapshot == null)
                return count;
            for (var i = 0; i < snapshot.Files.Count; i++)
            {
                if (snapshot.Files[i].Staged)
                    count++;
            }
            return count;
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
                selectedDiffPath.text = "Select a file to view its diff";
                changesDiff.SetPatch(string.Empty, "Select a file to view its diff.");
                return;
            }

            selectedDiffPath.text = paths.Count == 1
                ? paths[0]
                : paths.Count + " selected files";
            var repositoryPath = RepositoryPath;
            RunRead(
                "Loading diff",
                () => client.GetFileDiffAsync(repositoryPath, paths),
                patch => changesDiff.SetPatch(
                    patch,
                    "No textual diff is available for this selection."));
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

        private void ToggleStageAll()
        {
            if (snapshot == null)
                return;

            var paths = LoreChangesPresentation.EligiblePaths(snapshot);
            if (paths.Count == 0)
                return;

            if (LoreChangesPresentation.StageAllState(snapshot) ==
                LoreStageAllState.All)
                UnstagePaths(paths);
            else
                StagePaths(paths);
        }

        private void SetFileStaged(LoreFileStatusItem item, bool staged)
        {
            if (item == null || item.Conflict || item.Unresolved ||
                item.Staged == staged)
            {
                return;
            }

            if (staged)
                StagePaths(new[] { item.Path });
            else
                UnstagePaths(new[] { item.Path });
        }

        private void StagePaths(IReadOnlyList<string> paths)
        {
            MutatePaths("Staging files", paths, client.StageAsync);
        }

        private void UnstagePaths(IReadOnlyList<string> paths)
        {
            MutatePaths("Unstaging files", paths, client.UnstageAsync);
        }

        private void MutatePaths(
            string name,
            IReadOnlyList<string> paths,
            Func<string, IReadOnlyList<string>, Task> operation)
        {
            if (paths == null || paths.Count == 0 || !HasRepository())
                return;
            var repositoryPath = RepositoryPath;
            RunMutation(
                name,
                () => operation(repositoryPath, paths),
                () => RefreshChanges(false));
        }

        private void ResetSelected()
        {
            ResetPaths(SelectedChangePaths());
        }

        private void ResetPaths(IReadOnlyList<string> paths)
        {
            if (paths == null || paths.Count == 0)
                return;
            if (!EditorUtility.DisplayDialog(
                "Reset Lore files?",
                "Discard changes in the selected paths? This cannot be undone.",
                "Reset",
                "Cancel"))
            {
                return;
            }
            var repositoryPath = RepositoryPath;
            RunMutation(
                "Resetting files",
                () => client.ResetAsync(repositoryPath, paths),
                () => RefreshChanges(false));
        }

        private void Commit()
        {
            if (!HasRepository() ||
                StagedCount() == 0 ||
                string.IsNullOrWhiteSpace(commitSummaryState))
            {
                ShowError(
                    "Stage files and enter a summary before committing.",
                    "Lore commits require staged files and a non-empty message.");
                return;
            }

            var message = ComposeCommitMessage(
                commitSummaryState,
                commitDescriptionState);
            var repositoryPath = RepositoryPath;
            RunMutation(
                "Committing staged changes",
                () => client.CommitAsync(repositoryPath, message),
                () =>
                {
                    commitSummaryState = string.Empty;
                    commitDescriptionState = string.Empty;
                    commitSummary?.SetValueWithoutNotify(string.Empty);
                    commitDescription?.SetValueWithoutNotify(string.Empty);
                    RefreshChanges(false);
                });
        }

        private void Sync()
        {
            if (!HasRepository())
                return;
            var repositoryPath = RepositoryPath;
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
            var repositoryPath = RepositoryPath;
            RunMutation(
                "Pushing " + branch,
                () => client.PushAsync(repositoryPath, branch),
                () => RefreshChanges(false));
        }

        internal static string ComposeCommitMessage(
            string summary,
            string description)
        {
            var normalizedSummary = summary?.Trim() ?? string.Empty;
            var normalizedDescription = description?.Trim() ?? string.Empty;
            return string.IsNullOrWhiteSpace(normalizedDescription)
                ? normalizedSummary
                : normalizedSummary + "\n\n" + normalizedDescription;
        }

        private static string ShortAction(string action)
        {
            if (string.IsNullOrWhiteSpace(action))
                return "•";
            return action.Substring(0, 1).ToUpperInvariant();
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
