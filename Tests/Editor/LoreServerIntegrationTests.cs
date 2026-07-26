using System;
using System.Threading.Tasks;
using LoreVcs.Unity.Editor.UI;
using NUnit.Framework;

namespace LoreVcs.Unity.Editor.Tests
{
    public sealed class LoreServerIntegrationTests
    {
        [Test]
        public async Task RunningServerSupportsConnectionAndRepositoryListing()
        {
            var endpoint = Environment.GetEnvironmentVariable(
                "LORE_UNITY_TEST_SERVER");
            if (string.IsNullOrWhiteSpace(endpoint))
                Assert.Ignore("LORE_UNITY_TEST_SERVER is not configured.");

            var client = new LoreEditorClient();
            var state = await client.TestConnectionAsync(endpoint);
            var repositories = await client.ListRepositoriesAsync(endpoint);

            Assert.That(state.Reachable, Is.True);
            Assert.That(
                state.State,
                Is.Not.EqualTo(LoreConnectionState.Unreachable));
            Assert.That(repositories, Is.Not.Null);
        }
    }
}
