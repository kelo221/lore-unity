using System;
using UnityEditor;
using UnityEngine;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed class LoreEditorSettings
    {
        private const string EditorPrefsKey = "com.kelo221.lore-editor.settings.v1";
        private readonly LoreEditorSettingsData data;

        public LoreEditorSettingsData Data => data;

        public LoreEditorSettings()
        {
            data = Load();
            NormalizeProfiles();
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
            else if (!string.Equals(
                profile.Endpoint,
                endpoint,
                StringComparison.OrdinalIgnoreCase))
            {
                LoreAuthEndpointCache.Clear(profile.Endpoint);
                profile.BrokerAuthUrl = string.Empty;
                profile.SelectedUserId = string.Empty;
                profile.TrustedLoginHost = string.Empty;
            }

            profile.Name = string.IsNullOrWhiteSpace(name) ? endpoint : name.Trim();
            profile.Endpoint = endpoint.Trim();
            data.ActiveProfileId = profile.Id;
            Save();
        }

        public void BindAccount(
            string profileId,
            string brokerAuthUrl,
            string userId,
            string trustedLoginHost = "")
        {
            var profile = FindProfile(profileId);
            if (profile == null)
                return;

            profile.BrokerAuthUrl = brokerAuthUrl?.Trim() ?? string.Empty;
            profile.SelectedUserId = userId?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(trustedLoginHost))
                profile.TrustedLoginHost = trustedLoginHost.Trim();
            Save();
        }

        public void ClearAccount(string profileId)
        {
            var profile = FindProfile(profileId);
            if (profile == null)
                return;

            profile.SelectedUserId = string.Empty;
            Save();
        }

        public void ClearBrokerAccounts(string brokerAuthUrl)
        {
            for (var i = 0; i < data.Profiles.Count; i++)
            {
                if (!string.Equals(
                    data.Profiles[i].BrokerAuthUrl,
                    brokerAuthUrl,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                data.Profiles[i].SelectedUserId = string.Empty;
            }
            Save();
        }

        public void RemoveProfile(string id)
        {
            for (var i = 0; i < data.Profiles.Count; i++)
            {
                if (data.Profiles[i].Id == id)
                {
                    LoreAuthEndpointCache.Clear(data.Profiles[i].Endpoint);
                    break;
                }
            }
            data.Profiles.RemoveAll(profile => profile.Id == id);
            if (data.Profiles.Count == 0)
                data.Profiles.Add(new LoreServerProfile());
            data.ActiveProfileId = data.Profiles[0].Id;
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

        private LoreServerProfile FindProfile(string id)
        {
            for (var i = 0; i < data.Profiles.Count; i++)
            {
                if (data.Profiles[i].Id == id)
                    return data.Profiles[i];
            }
            return null;
        }

        private void NormalizeProfiles()
        {
            data.Profiles ??= new System.Collections.Generic.List<LoreServerProfile>();
            for (var i = 0; i < data.Profiles.Count; i++)
            {
                var profile = data.Profiles[i];
                profile.Id ??= Guid.NewGuid().ToString("N");
                profile.Name ??= string.Empty;
                profile.Endpoint ??= string.Empty;
                profile.BrokerAuthUrl ??= string.Empty;
                profile.SelectedUserId ??= string.Empty;
                profile.TrustedLoginHost ??= string.Empty;
            }
        }
    }
}
