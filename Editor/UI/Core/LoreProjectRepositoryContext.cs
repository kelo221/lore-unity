using System;
using System.IO;

namespace LoreVcs.Unity.Editor.UI
{
    internal sealed class LoreProjectRepositoryContext
    {
        public string ProjectRoot { get; }
        public string ProjectName { get; }
        public string RepositoryRoot { get; }
        public string RepositoryName { get; }
        public string ProjectRelativePath { get; }
        public bool IsRepository => !string.IsNullOrWhiteSpace(RepositoryRoot);

        private LoreProjectRepositoryContext(
            string projectRoot,
            string repositoryRoot)
        {
            ProjectRoot = Path.GetFullPath(projectRoot);
            ProjectName = new DirectoryInfo(ProjectRoot).Name;
            RepositoryRoot = repositoryRoot ?? string.Empty;
            RepositoryName = IsRepository
                ? new DirectoryInfo(RepositoryRoot).Name
                : string.Empty;
            ProjectRelativePath = IsRepository
                ? Path.GetRelativePath(RepositoryRoot, ProjectRoot)
                : string.Empty;
        }

        public static LoreProjectRepositoryContext Resolve(string projectRoot)
        {
            if (string.IsNullOrWhiteSpace(projectRoot))
                throw new ArgumentException(
                    "Unity project root is required.",
                    nameof(projectRoot));

            var normalized = Path.GetFullPath(projectRoot);
            return new LoreProjectRepositoryContext(
                normalized,
                LoreEditorUtilities.FindRepositoryRoot(normalized));
        }

        public string DefaultRepositoryUrl(LoreServerProfile profile)
        {
            if (profile == null || string.IsNullOrWhiteSpace(profile.Endpoint))
                return string.Empty;

            return profile.Endpoint.TrimEnd('/') + "/" +
                Uri.EscapeDataString(ProjectName);
        }
    }

    internal sealed class LoreRepositoryCreateRequest
    {
        public string ProjectPath { get; set; } = string.Empty;
        public string RepositoryUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Identity { get; set; } = string.Empty;
        public bool Offline { get; set; }
    }

    internal sealed class LoreRepositoryCreateResult
    {
        public byte[] Id { get; set; } = Array.Empty<byte>();
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
    }
}
