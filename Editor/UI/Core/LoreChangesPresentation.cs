using System.Collections.Generic;

namespace LoreVcs.Unity.Editor.UI
{
    internal enum LoreStageAllState
    {
        Disabled,
        None,
        Mixed,
        All
    }

    internal static class LoreChangesPresentation
    {
        public static LoreStageAllState StageAllState(
            LoreRepositorySnapshot snapshot)
        {
            if (snapshot == null)
                return LoreStageAllState.Disabled;

            var eligible = 0;
            var staged = 0;
            for (var i = 0; i < snapshot.Files.Count; i++)
            {
                var item = snapshot.Files[i];
                if (item.Conflict || item.Unresolved)
                    continue;

                eligible++;
                if (item.Staged)
                    staged++;
            }

            if (eligible == 0)
                return LoreStageAllState.Disabled;
            if (staged == 0)
                return LoreStageAllState.None;
            return staged == eligible
                ? LoreStageAllState.All
                : LoreStageAllState.Mixed;
        }

        public static List<string> EligiblePaths(
            LoreRepositorySnapshot snapshot)
        {
            var paths = new List<string>();
            if (snapshot == null)
                return paths;

            for (var i = 0; i < snapshot.Files.Count; i++)
            {
                var item = snapshot.Files[i];
                if (!item.Conflict && !item.Unresolved)
                    paths.Add(item.Path);
            }
            return paths;
        }

        public static bool CanCommit(
            LoreRepositorySnapshot snapshot,
            string summary)
        {
            if (snapshot == null || string.IsNullOrWhiteSpace(summary))
                return false;

            for (var i = 0; i < snapshot.Files.Count; i++)
            {
                if (snapshot.Files[i].Staged)
                    return true;
            }
            return false;
        }
    }
}
