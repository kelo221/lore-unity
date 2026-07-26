using NUnit.Framework;

namespace LoreVcs.Unity.Editor.Tests
{
    public sealed class LorePackageTests
    {
        [Test]
        public void PackageMetadataMatchesGeneratedBindings()
        {
            Assert.That(LoreUnityInfo.PackageVersion, Is.EqualTo("0.3.1"));
            Assert.That(LoreUnityInfo.LoreVersion, Is.EqualTo("0.8.5"));
            Assert.That(typeof(Lore).Assembly.GetName().Name,
                Is.EqualTo("LoreVcs.Unity.Editor"));
        }

        [Test]
        public void NativeLoreLibraryLoads()
        {
            Assert.That(Lore.SetThreadLimit(1), Is.GreaterThanOrEqualTo(0));
        }
    }
}
