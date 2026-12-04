using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.Workshop;
using Xunit;

namespace TheSingularityWorkshop.Workshop.Tests;

public sealed class TheSingularityWorkshopMicroBundleTests
{
    [Fact]
    public void ZerothBundle_HasStableIdentityAndNoSiblingPackageDependencies()
    {
        var bundle = new TheSingularityWorkshopMicroBundle();

        Assert.Equal(2110UL, bundle.Descriptor.Id);
        Assert.Equal("1.0.0", bundle.Descriptor.Version);
        Assert.Empty(bundle.Dependencies);
        Assert.Contains(bundle.Descriptor.Providers, p => p.Id == TheSingularityWorkshopMicroBundle.ProviderId);
    }

    [Fact]
    public void ZerothBundle_ImplementsTheDomainCompositionContract()
    {
        IMicroBundle bundle = new TheSingularityWorkshopMicroBundle();

        Assert.Equal(TheSingularityWorkshopMicroBundle.BundleId, bundle.Id);
    }

    [Fact]
    public void Load_RejectsNullContext()
    {
        var bundle = new TheSingularityWorkshopMicroBundle();

        Assert.Throws<ArgumentNullException>(() => bundle.Load(null!));
    }

    [Fact]
    public void Arbitrate_RejectsNullContext()
    {
        var bundle = new TheSingularityWorkshopMicroBundle();

        Assert.Throws<ArgumentNullException>(() => bundle.Arbitrate(null!, roundIndex: 0));
    }
}
