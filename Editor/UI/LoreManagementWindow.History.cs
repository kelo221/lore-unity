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
        private LoreDiffView revisionDiff;
        private TextField historyBranch;
        private IntegerField historyLength;
        private Label revisionMetadata;

        private void BuildHistoryTab()
        {
            var pageHeader = CreatePageHeader("History");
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
            var load = new Button(RefreshHistory) { text = "Load History" };
            load.AddToClassList("lore-primary-button");
            toolbar.Add(load);
            pageHeader.Add(toolbar);
            content.Add(pageHeader);

            var outer = new TwoPaneSplitView(
                0,
                compactLayout ? 220f : 300f,
                compactLayout
                    ? TwoPaneSplitViewOrientation.Vertical
                    : TwoPaneSplitViewOrientation.Horizontal);
            outer.AddToClassList("lore-main-split");
            historyList = new MultiColumnListView
            {
                itemsSource = revisionItems,
                selectionType = SelectionType.Single,
                showAlternatingRowBackgrounds =
                    AlternatingRowBackground.None,
                fixedItemHeight = 28f
            };
            historyList.AddToClassList("lore-list");
            historyList.AddToClassList("lore-card");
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
            details.AddToClassList("lore-card");
            revisionMetadata = new Label("Select a revision.");
            revisionMetadata.AddToClassList("lore-revision-metadata");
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
            revisionDiff = new LoreDiffView();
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
            var repositoryPath = RepositoryPath;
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
            var repositoryPath = RepositoryPath;
            RunRead(
                "Loading revision " + ShortHash(revision),
                () => client.GetRevisionAsync(repositoryPath, revision),
                details =>
                {
                    revisionChanges.Clear();
                    revisionChanges.AddRange(details.Changes);
                    revisionChangeList.Rebuild();
                    revisionDiff.SetPatch(
                        details.Diff,
                        "No textual diff is available for this revision.");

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
