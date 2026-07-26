using LoreVcs;
using UnityEditor;

namespace LoreVcs.Unity.Editor.UI
{
    [InitializeOnLoad]
    internal static class LoreEditorLifecycle
    {
        static LoreEditorLifecycle()
        {
            AssemblyReloadEvents.beforeAssemblyReload -= Shutdown;
            AssemblyReloadEvents.beforeAssemblyReload += Shutdown;
        }

        private static void Shutdown()
        {
            try
            {
                Lore.Shutdown();
            }
            catch
            {
                // Shutdown must not prevent Unity from reloading assemblies.
            }
        }
    }
}
