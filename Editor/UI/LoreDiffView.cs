using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed class LoreDiffView : VisualElement
    {
        private readonly List<LoreUnifiedDiffLine> lines =
            new List<LoreUnifiedDiffLine>();
        private readonly ListView list;
        private readonly Label emptyLabel;

        public LoreDiffView()
        {
            AddToClassList("lore-diff-view");

            list = new ListView
            {
                itemsSource = lines,
                fixedItemHeight = 20f,
                virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                selectionType = SelectionType.None,
                showAlternatingRowBackgrounds = AlternatingRowBackground.None
            };
            list.AddToClassList("lore-diff-list");
            list.makeItem = MakeLine;
            list.bindItem = BindLine;
            list.horizontalScrollingEnabled = true;
            Add(list);

            emptyLabel = new Label("Select a file to view its diff.");
            emptyLabel.AddToClassList("lore-empty-state");
            Add(emptyLabel);
            ShowEmpty(true);
        }

        public void SetPatch(
            string patch,
            string emptyMessage = "No textual diff is available.")
        {
            var document = LoreUnifiedDiffParser.Parse(patch);
            lines.Clear();
            lines.AddRange(document.Lines);
            list.Rebuild();
            emptyLabel.text = emptyMessage;
            ShowEmpty(document.IsEmpty);
        }

        private static VisualElement MakeLine()
        {
            var row = new VisualElement();
            row.AddToClassList("lore-diff-line");

            var oldNumber = new Label { name = "old-line" };
            oldNumber.AddToClassList("lore-diff-line-number");
            row.Add(oldNumber);

            var newNumber = new Label { name = "new-line" };
            newNumber.AddToClassList("lore-diff-line-number");
            row.Add(newNumber);

            var code = new Label { name = "code" };
            code.enableRichText = false;
            code.AddToClassList("lore-diff-code");
            row.Add(code);
            return row;
        }

        private void BindLine(VisualElement element, int index)
        {
            var line = lines[index];
            element.ClearClassList();
            element.AddToClassList("lore-diff-line");
            element.AddToClassList(
                "lore-diff-line--" + line.Kind.ToString().ToLowerInvariant());
            element.Q<Label>("old-line").text =
                Number(line.OldLineNumber);
            element.Q<Label>("new-line").text =
                Number(line.NewLineNumber);
            element.Q<Label>("code").text = line.Text;
        }

        private void ShowEmpty(bool empty)
        {
            list.style.display = empty ? DisplayStyle.None : DisplayStyle.Flex;
            emptyLabel.style.display =
                empty ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private static string Number(int? value)
        {
            return value.HasValue ? value.Value.ToString() : string.Empty;
        }
    }
}
