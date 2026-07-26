using System;
using System.Threading.Tasks;
using LoreVcs.Types.Args;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed partial class LoreEditorClient
    {
        public Task<LoreRepositoryCreateResult> CreateRepositoryAsync(
            LoreRepositoryCreateRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.ProjectPath))
                throw new ArgumentException("Project path is required.", nameof(request));
            if (string.IsNullOrWhiteSpace(request.RepositoryUrl))
                throw new ArgumentException("Repository URL is required.", nameof(request));
            if (!request.Offline &&
                !LoreEndpointPolicy.TryValidateServerEndpoint(
                    request.RepositoryUrl,
                    out _,
                    out var endpointError))
            {
                throw new ArgumentException(endpointError, nameof(request));
            }

            return ConvertErrorsAsync(async () =>
            {
                LoreRepositoryCreateResult result = null;
                await RunMutationAsync(
                    request.ProjectPath,
                    async () =>
                {
                    using var globals = new LoreGlobalArgs
                    {
                        RepositoryPath = request.ProjectPath,
                        Identity = string.IsNullOrWhiteSpace(request.Identity)
                            ? selectedUserId
                            : request.Identity,
                        Offline = request.Offline
                    };
                    using var args = new LoreRepositoryCreateArgs
                    {
                        RepositoryUrl = request.RepositoryUrl,
                        Description = request.Description ?? string.Empty,
                        Id = string.Empty,
                        UseSharedStore = false,
                        SharedStorePath = string.Empty
                    };
                    await Lore.RepositoryCreate(globals, args)
                        .Callback((loreEvent, _) =>
                        {
                            ReportProgress(loreEvent);
                            if (loreEvent.Tag != LoreEventTag.REPOSITORY_CREATE)
                                return;

                            using var data = loreEvent.GetData<
                                LoreRepositoryCreateEventDataFFI>();
                            result = new LoreRepositoryCreateResult
                            {
                                Id = (byte[])data.Id.Data.Clone(),
                                Name = data.Name,
                                Path = data.Path
                            };
                        })
                        .WaitAsync();

                });
                return result ?? new LoreRepositoryCreateResult
                {
                    Path = request.ProjectPath
                };
            });
        }
    }
}
