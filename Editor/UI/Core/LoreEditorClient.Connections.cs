using System.Collections.Generic;
using System.Threading.Tasks;
using LoreVcs.Types.Args;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;
using UnityEditor;
using UnityEngine;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed partial class LoreEditorClient
    {
        public Task<LoreConnectionState> TestConnectionAsync(string endpoint)
        {
            return ConvertErrorsAsync(async () =>
            {
                var state = new LoreConnectionState
                {
                    Endpoint = endpoint,
                    Reachable = true,
                    Message = "Server is reachable."
                };
                using (var globals = new LoreGlobalArgs())
                using (var listArgs = new LoreRepositoryListArgs { Url = endpoint })
                {
                    await Lore.RepositoryList(globals, listArgs).WaitAsync();
                }

                try
                {
                    using var globals = new LoreGlobalArgs();
                    using var authArgs = new LoreAuthLocalUserInfoArgs
                    {
                        AuthEndpoint = endpoint,
                        WithToken = false
                    };
                    await Lore.AuthLocalUserInfo(globals, authArgs)
                        .Callback((loreEvent, _) =>
                        {
                            ReportProgress(loreEvent);
                            if (loreEvent.Tag != LoreEventTag.AUTH_USER_INFO)
                                return;
                            using var data =
                                loreEvent.GetData<LoreAuthUserInfoEventDataFFI>();
                            state.Authenticated = true;
                            state.UserName = data.Name;
                            state.Message = "Authenticated as " + data.Name + ".";
                        })
                        .WaitAsync();
                }
                catch (LoreError)
                {
                    state.Authenticated = false;
                    state.Message =
                        "Server is reachable; no cached Lore authentication was found.";
                }
                return state;
            });
        }

        public Task<LoreConnectionState> LoginAsync(string endpoint)
        {
            return ConvertErrorsAsync(async () =>
            {
                var state = new LoreConnectionState
                {
                    Endpoint = endpoint,
                    Reachable = true
                };
                using var globals = new LoreGlobalArgs();
                using var args = new LoreAuthLoginInteractiveArgs
                {
                    RemoteUrl = endpoint,
                    NoBrowser = true
                };
                await Lore.AuthLoginInteractive(globals, args)
                    .Callback((loreEvent, _) =>
                    {
                        ReportProgress(loreEvent);
                        if (loreEvent.Tag == LoreEventTag.AUTH_URL)
                        {
                            using var data =
                                loreEvent.GetData<LoreAuthUrlEventDataFFI>();
                            var url = data.Url;
                            EditorApplication.delayCall += () =>
                            {
                                if (!string.IsNullOrWhiteSpace(url))
                                    Application.OpenURL(url);
                            };
                        }
                        else if (loreEvent.Tag == LoreEventTag.AUTH_USER_INFO)
                        {
                            using var data =
                                loreEvent.GetData<LoreAuthUserInfoEventDataFFI>();
                            state.Authenticated = true;
                            state.UserName = data.Name;
                        }
                    })
                    .WaitAsync();
                state.Message = state.Authenticated
                    ? "Authenticated as " + state.UserName + "."
                    : "Browser authentication completed.";
                return state;
            });
        }

        public Task LogoutAsync(string endpoint)
        {
            return ConvertErrorsAsync(() => RunMutationAsync("<auth>", async () =>
            {
                using var globals = new LoreGlobalArgs();
                using var args = new LoreAuthLogoutArgs { AuthUrl = endpoint };
                await WaitWithProgress(Lore.AuthLogout(globals, args));
            }));
        }

        public Task<IReadOnlyList<LoreRemoteRepository>> ListRepositoriesAsync(
            string endpoint)
        {
            return ConvertErrorsAsync<IReadOnlyList<LoreRemoteRepository>>(async () =>
            {
                var repositories = new List<LoreRemoteRepository>();
                var sync = new object();
                using var globals = new LoreGlobalArgs();
                using var args = new LoreRepositoryListArgs { Url = endpoint };
                await Lore.RepositoryList(globals, args)
                    .Callback((loreEvent, _) =>
                    {
                        ReportProgress(loreEvent);
                        if (loreEvent.Tag != LoreEventTag.REPOSITORY_LIST_ENTRY)
                            return;
                        using var data =
                            loreEvent.GetData<LoreRepositoryListEntryEventDataFFI>();
                        var item = new LoreRemoteRepository
                        {
                            Id = LoreEditorUtilities.HashToString(data.Id.Data),
                            Name = data.Name
                        };
                        lock (sync)
                            repositories.Add(item);
                    })
                    .WaitAsync();
                return repositories;
            });
        }

        public Task CloneAsync(string repositoryUrl, string destination)
        {
            return ConvertErrorsAsync(() => RunMutationAsync(destination, async () =>
            {
                using var globals = RepositoryGlobals(destination);
                using var args = new LoreRepositoryCloneArgs
                {
                    RepositoryUrl = repositoryUrl
                };
                await WaitWithProgress(Lore.RepositoryClone(globals, args));
            }));
        }
    }
}
