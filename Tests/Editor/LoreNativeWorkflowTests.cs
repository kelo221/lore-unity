using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using LoreVcs.Unity.Editor.UI;
using NUnit.Framework;

namespace LoreVcs.Unity.Editor.Tests
{
    public sealed class LoreNativeWorkflowTests
    {
        [Test]
        public async Task LocalRepositoryDailyWorkflowUsesPackagedSdk()
        {
            var repositoryPath = Path.Combine(
                Path.GetTempPath(),
                "lore-unity-native-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(repositoryPath);
            try
            {
                var client = new LoreEditorClient();
                var created = await client.CreateRepositoryAsync(
                    new LoreRepositoryCreateRequest
                    {
                        ProjectPath = repositoryPath,
                        RepositoryUrl = Guid.NewGuid().ToString(),
                        Description = "lore-unity EditMode integration test",
                        Offline = true
                    });
                Assert.That(created.Path, Is.Not.Empty);
                Assert.That(
                    File.Exists(Path.Combine(
                        repositoryPath,
                        ".lore",
                        "config.toml")),
                    Is.True);

                var context = LoreProjectRepositoryContext.Resolve(repositoryPath);
                Assert.That(context.RepositoryRoot, Is.EqualTo(repositoryPath));

                var assetPath = Path.Combine(repositoryPath, "sample.txt");
                File.WriteAllText(assetPath, "first\n");

                var dirty = await client.GetStatusAsync(repositoryPath, true);
                Assert.That(dirty.Files.Any(item => item.Path == "sample.txt"), Is.True);

                await client.StageAsync(repositoryPath, new[] { "sample.txt" });
                var staged = await client.GetStatusAsync(repositoryPath, false);
                Assert.That(
                    staged.Files.Any(item => item.Path == "sample.txt" && item.Staged),
                    Is.True);

                await client.UnstageAsync(repositoryPath, new[] { "sample.txt" });
                await client.StageAsync(repositoryPath, new[] { "sample.txt" });
                await client.CommitAsync(repositoryPath, "Add sample");

                var history = await client.GetHistoryAsync(
                    repositoryPath,
                    string.Empty,
                    10);
                Assert.That(history, Is.Not.Empty);

                await client.CreateBranchAsync(repositoryPath, "unity-test");
                var branches = await client.GetBranchesAsync(
                    repositoryPath,
                    false,
                    false);
                Assert.That(branches.Any(item => item.Name == "unity-test"), Is.True);

                await client.SwitchBranchAsync(repositoryPath, "unity-test");
                var switched = await client.GetStatusAsync(repositoryPath, false);
                Assert.That(switched.BranchName, Is.EqualTo("unity-test"));

                var comparison = await client.CompareBranchesAsync(
                    repositoryPath,
                    "main",
                    "unity-test");
                Assert.That(comparison, Is.Not.Null);
            }
            finally
            {
                if (Directory.Exists(repositoryPath))
                    Directory.Delete(repositoryPath, true);
            }
        }
    }
}
