using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed class LoreEditorSettings
    {
        private const string EditorPrefsKey = "com.kelo221.lore-editor.settings.v1";
        private const int RecentRepositoryLimit = 8;

        private readonly LoreEditorSettingsData data;

        public LoreEditorSettingsData Data => data;

        public LoreEditorSettings()
        {
            data = Load();
            if (data.Profiles.Count == 0)
            {
                var profile = new LoreServerProfile();
                data.Profiles.Add(profile);
                data.ActiveProfileId = profile.Id;
                Save();
            }
        }

        public LoreServerProfile ActiveProfile
        {
            get
            {
                for (var i = 0; i < data.Profiles.Count; i++)
                {
                    if (data.Profiles[i].Id == data.ActiveProfileId)
                        return data.Profiles[i];
                }
                return data.Profiles.Count > 0 ? data.Profiles[0] : null;
            }
        }

        public void SetActiveRepository(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return;

            var normalized = Path.GetFullPath(path);
            data.ActiveRepository = normalized;
            data.RecentRepositories.RemoveAll(
                item => string.Equals(item, normalized, StringComparison.OrdinalIgnoreCase));
            data.RecentRepositories.Insert(0, normalized);
            if (data.RecentRepositories.Count > RecentRepositoryLimit)
            {
                data.RecentRepositories.RemoveRange(
                    RecentRepositoryLimit,
                    data.RecentRepositories.Count - RecentRepositoryLimit);
            }
            Save();
        }

        public void UpsertProfile(string id, string name, string endpoint)
        {
            LoreServerProfile profile = null;
            for (var i = 0; i < data.Profiles.Count; i++)
            {
                if (data.Profiles[i].Id == id)
                {
                    profile = data.Profiles[i];
                    break;
                }
            }

            if (profile == null)
            {
                profile = new LoreServerProfile();
                data.Profiles.Add(profile);
            }

            profile.Name = string.IsNullOrWhiteSpace(name) ? endpoint : name.Trim();
            profile.Endpoint = endpoint.Trim();
            data.ActiveProfileId = profile.Id;
            Save();
        }

        public void RemoveProfile(string id)
        {
            data.Profiles.RemoveAll(profile => profile.Id == id);
            data.ActiveProfileId = data.Profiles.Count > 0 ? data.Profiles[0].Id : string.Empty;
            Save();
        }

        public void SetActiveProfile(string id)
        {
            data.ActiveProfileId = id;
            Save();
        }

        public void Save()
        {
            EditorPrefs.SetString(EditorPrefsKey, JsonUtility.ToJson(data));
        }

        internal static void ClearForTests()
        {
            EditorPrefs.DeleteKey(EditorPrefsKey);
        }

        private static LoreEditorSettingsData Load()
        {
            var json = EditorPrefs.GetString(EditorPrefsKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
                return new LoreEditorSettingsData();

            try
            {
                return JsonUtility.FromJson<LoreEditorSettingsData>(json) ??
                    new LoreEditorSettingsData();
            }
            catch (ArgumentException)
            {
                return new LoreEditorSettingsData();
            }
        }
    }
}
