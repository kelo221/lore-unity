using System.Collections.Generic;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    public sealed partial class LoreManagementWindow
    {
        private readonly List<LoreRevisionItem> revisionItems =
            new List<LoreRevisionItem>();
        private readonly List<LoreRevisionChangeItem> revisionChanges =
            new List<LoreRevisionChangeItem>();
        private MultiColumnListView historyList;
        private MultiColumnListView revisionChangeList;
        private TextField revisionDiff;
        private TextField historyBranch;
        private IntegerField historyLength;
        private Label revisionMetadata;

        private void BuildHistoryTab()
        {
            var toolbar = new VisualElement();
            toolbar.AddToClassList("lore-toolbar");
            historyBranch = new TextField("Branch")
            {
                value = snapshot?.BranchName ?? string.Empty
            };
            historyLength = new IntegerField("Page size") { value = 50 };
            historyLength.style.width = 150f;
            toolbar.Add(historyBranch);
            toolbar.Add(historyLength);
            toolbar.Add(new Button(RefreshHistory) { text = "Load History" });
            content.Add(toolbar);

            var outer = new TwoPaneSplitView(
                0,
                300f,
                TwoPaneSplitViewOrientation.Horizontal);
            historyList = new MultiColumnListView
            {
                itemsSource = revisionItems,
                selectionType = SelectionType.Single,
                showAlternatingRowBackgrounds =
                    AlternatingRowBackground.ContentOnly,
                fixedItemHeight = 22f
            };
            historyList.AddToClassList("lore-list");
            historyList.columns.Add(new Column
            {
                title = "Revision",
                width = 100f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, revisionItems[index].Number.ToString())
            });
            historyList.columns.Add(new Column
            {
                title = "Hash",
                stretchable = true,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, ShortHash(revisionItems[index].Revision))
            });
            historyList.selectionChanged += selected =>
            {
                foreach (var value in selected)
                {
                    if (value is LoreRevisionItem revision)
                    {
                        selectedRevision = revision.Revision;
                        LoadRevision(revision.Revision);
                    }
                }
            };
            outer.Add(historyList);

            var details = new VisualElement();
            details.AddToClassList("lore-details");
            revisionMetadata = new Label("Select a revision.");
            details.Add(revisionMetadata);
            revisionChangeList = new MultiColumnListView
            {
                itemsSource = revisionChanges,
                selectionType = SelectionType.Single,
                fixedItemHeight = 22f
            };
            revisionChangeList.style.height = 150f;
            revisionChangeList.columns.Add(new Column
            {
                title = "Action",
                width = 70f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, revisionChanges[index].Action)
            });
            revisionChangeList.columns.Add(new Column
            {
                title = "Path",
                stretchable = true,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, revisionChanges[index].Path)
            });
            details.Add(revisionChangeList);
            revisionDiff = new TextField("Unified revision diff")
            {
                multiline = true,
                isReadOnly = true
            };
            revisionDiff.AddToClassList("lore-diff");
            details.Add(revisionDiff);
            outer.Add(details);
            content.Add(outer);

            if (HasRepository())
                RefreshHistory();
        }

        private void RefreshHistory()
        {
            if (!HasRepository())
                return;
            var repositoryPath = repositoryField.value;
            var branch = historyBranch.value;
            var length = (uint)System.Math.Max(1, historyLength.value);
            RunRead(
                "Loading revision history",
                () => client.GetHistoryAsync(repositoryPath, branch, length),
                result =>
                {
                    revisionItems.Clear();
                    revisionItems.AddRange(result);
                    historyList.Rebuild();
                    RestoreSelection<LoreRevisionItem>(
                        historyList,
                        selectedRevision,
                        item => item.Revision);
                });
        }

        private void LoadRevision(string revision)
        {
            if (!HasRepository() || string.IsNullOrWhiteSpace(revision))
                return;
            var repositoryPath = repositoryField.value;
            RunRead(
                "Loading revision " + ShortHash(revision),
                () => client.GetRevisionAsync(repositoryPath, revision),
                details =>
                {
                    revisionChanges.Clear();
                    revisionChanges.AddRange(details.Changes);
                    revisionChangeList.Rebuild();
                    revisionDiff.value = string.IsNullOrWhiteSpace(details.Diff)
                        ? "No textual diff is available for this revision."
                        : details.Diff;

                    var metadata = $"Revision {details.Number}  " +
                        ShortHash(details.Revision);
                    for (var i = 0; i < details.Metadata.Count; i++)
                    {
                        metadata += "\n" + details.Metadata[i].Key + ": " +
                            details.Metadata[i].Value;
                    }
                    revisionMetadata.text = metadata;
                });
        }
    }
}
