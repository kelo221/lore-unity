using System.Collections.Generic;
using UnityEngine.UIElements;

namespace LoreVcs.Unity.Editor.UI
{
    public sealed partial class LoreManagementWindow
    {
        private readonly List<LoreLockItem> lockItems = new List<LoreLockItem>();
        private MultiColumnListView locksList;
        private TextField lockPaths;

        private void BuildLocksTab()
        {
            var pageHeader = CreatePageHeader("Locks");
            var toolbar = new VisualElement();
            toolbar.AddToClassList("lore-toolbar");
            toolbar.Add(new Button(RefreshLocks) { text = "Refresh" });
            lockPaths = new TextField("Paths")
            {
                tooltip = "One repository-relative path per line"
            };
            lockPaths.multiline = true;
            lockPaths.AddToClassList("lore-grow");
            toolbar.Add(lockPaths);
            var acquire = new Button(AcquireLocks) { text = "Acquire" };
            acquire.AddToClassList("lore-primary-button");
            toolbar.Add(acquire);
            var release = new Button(ReleaseSelectedLocks) { text = "Release Owned" };
            release.AddToClassList("lore-danger-button");
            toolbar.Add(release);
            pageHeader.Add(toolbar);
            content.Add(pageHeader);

            locksList = new MultiColumnListView
            {
                itemsSource = lockItems,
                selectionType = SelectionType.Multiple,
                showAlternatingRowBackgrounds =
                    AlternatingRowBackground.None,
                fixedItemHeight = 28f
            };
            locksList.AddToClassList("lore-list");
            locksList.AddToClassList("lore-card");
            locksList.columns.Add(new Column
            {
                title = "Path",
                stretchable = true,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, lockItems[index].Path)
            });
            locksList.columns.Add(new Column
            {
                title = "Owner",
                width = 140f,
                makeCell = CellLabel,
                bindCell = (element, index) =>
                    BindLabel(element, lockItems[index].Owner)
            });
            locksList.columns.Add(new Column
            {
                title = "Locked",
                width = 145f,
                makeCell = CellLabel,
                bindCell = (element, index) => BindLabel(
                    element,
                    lockItems[index].LockedAtUtc == System.DateTime.MinValue
                        ? string.Empty
                        : lockItems[index].LockedAtUtc.ToLocalTime().ToString("g"))
            });
            locksList.selectionChanged += selected =>
            {
                foreach (var value in selected)
                {
                    if (value is LoreLockItem item)
                        selectedLockPath = item.Path;
                }
            };
            content.Add(locksList);

            if (HasRepository())
                RefreshLocks();
        }

        private void RefreshLocks()
        {
            if (!HasRepository())
                return;
            var repositoryPath = RepositoryPath;
            RunRead(
                "Querying repository locks",
                () => client.GetLocksAsync(repositoryPath),
                result =>
                {
                    lockItems.Clear();
                    lockItems.AddRange(result);
                    locksList.Rebuild();
                    RestoreSelection<LoreLockItem>(
                        locksList,
                        selectedLockPath,
                        item => item.Path);
                });
        }

        private void AcquireLocks()
        {
            var paths = ParsePaths(lockPaths.value);
            if (!HasRepository() || paths.Count == 0)
                return;
            var repositoryPath = RepositoryPath;
            RunMutation(
                "Acquiring locks",
                () => client.AcquireLocksAsync(repositoryPath, paths),
                () =>
                {
                    lockPaths.value = string.Empty;
                    RefreshLocks();
                });
        }

        private void ReleaseSelectedLocks()
        {
            var paths = new List<string>();
            foreach (var value in locksList.selectedItems)
            {
                if (value is LoreLockItem item)
                    paths.Add(item.Path);
            }
            if (paths.Count == 0)
                return;
            var repositoryPath = RepositoryPath;
            RunMutation(
                "Releasing owned locks",
                () => client.ReleaseLocksAsync(repositoryPath, paths),
                RefreshLocks);
        }

        private static List<string> ParsePaths(string value)
        {
            var paths = new List<string>();
            if (string.IsNullOrWhiteSpace(value))
                return paths;
            var parts = value.Split(
                new[] { '\r', '\n', ';' },
                System.StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < parts.Length; i++)
            {
                var path = parts[i].Trim();
                if (!string.IsNullOrWhiteSpace(path))
                    paths.Add(path);
            }
            return paths;
        }
    }
}
