using System.Security.Cryptography;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.FSM_COS;
using TheSingularityWorkshop.MicroBundleRepository.Local;
using TheSingularityWorkshop.Workshop;
using Xunit;

namespace TheSingularityWorkshop.Workshop.Tests;

public sealed class TheSingularityWorkshopArtifactCompositionTests
{
    [Fact]
    public async Task ZerothBundle_RoundTripsThroughRepositoryMaterializesAndComposes()
    {
        const ulong repositoryStorageId = 700UL;
        const ulong runtimeBundleId = 2110UL;
        var assemblyPath = typeof(TheSingularityWorkshopMicroBundle).Assembly.Location;
        var bytes = await File.ReadAllBytesAsync(assemblyPath);
        var contentHash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var address = new MicroBundleArtifactAddress(repositoryStorageId, "1.0.0", contentHash);
        var artifact = new MicroBundleArtifact(address, bytes);
        var repositoryRoot = Path.Combine(
            Path.GetTempPath(),
            "TheSingularityWorkshop.Workshop.Tests",
            Guid.NewGuid().ToString("N"));

        try
        {
            var repository = new FileSystemMicroBundleRepository(repositoryRoot);
            await repository.PutAsync(artifact);

            var retrieved = await repository.GetAsync(address);
            Assert.NotNull(retrieved);
            Assert.Equal(address, retrieved.Address);
            Assert.Equal(bytes, retrieved.Content.ToArray());

            var materializer = new AssemblyMicroBundleArtifactMaterializer();
            var bundle = materializer.Materialize(retrieved, runtimeBundleId);
            Assert.Equal(runtimeBundleId, bundle.Id);
            Assert.Equal(runtimeBundleId, bundle.Descriptor.Id);
            Assert.NotEqual(repositoryStorageId, bundle.Id);

            var catalog = new MaterializedRepositoryCatalog(bundle);
            var manifest = new RuntimeManifest(
                RuntimeId: 2110002UL,
                Bundles: [new MicroBundleManifestEntry(runtimeBundleId, "1.0.0")]);

            var runtime = new FsmCos(catalog).Execute(manifest);

            Assert.Equal(manifest.RuntimeId, runtime.RuntimeId);
            Assert.Single(runtime.Bundles);
            Assert.True(runtime.TryGetBundle<TheSingularityWorkshopMicroBundle>(out var composed));
            Assert.NotNull(composed);
            Assert.Equal(runtimeBundleId, composed.Descriptor.Id);
        }
        finally
        {
            if (Directory.Exists(repositoryRoot))
                Directory.Delete(repositoryRoot, recursive: true);
        }
    }

    private sealed class MaterializedRepositoryCatalog : IMicroBundleCatalog
    {
        private readonly IReadOnlyDictionary<ulong, IMicroBundle> _bundles;

        public MaterializedRepositoryCatalog(params IMicroBundle[] bundles) =>
            _bundles = bundles.ToDictionary(bundle => bundle.Id);

        public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
        {
            if (_bundles.TryGetValue(bundleId, out var candidate) &&
                string.Equals(candidate.Descriptor.Version, version, StringComparison.Ordinal))
            {
                bundle = candidate;
                return true;
            }

            bundle = null;
            return false;
        }

        public bool TryResolve(ulong bundleId, out IMicroBundle? bundle) =>
            _bundles.TryGetValue(bundleId, out bundle);
    }
}
