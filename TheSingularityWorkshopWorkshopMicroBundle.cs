using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.Workshop;

/// <summary>
/// The zeroth MicroBundle: the identity and composition root of The Singularity Workshop.
/// </summary>
/// <remarks>
/// This bundle deliberately knows nothing about concrete sibling MicroBundles.
/// Its dependency list is expressed only as stable, version-pinned MicroBundle requests,
/// allowing the composition boundary to connect independently authored artifacts.
/// </remarks>
public sealed class TheSingularityWorkshopMicroBundle : IMicroBundle
{
    /// <summary>Stable MicroBundle identity for the zeroth Workshop bundle.</summary>
    public const ulong BundleId = 2110UL;

    /// <summary>Stable provider identity exposed by the zeroth bundle.</summary>
    public const string ProviderId = "the-singularity-workshop";

    /// <summary>Gets the immutable identity and provider descriptor.</summary>
    public MicroBundleDescriptor Descriptor { get; } =
        new(BundleId, "1.0.0", providers: [new MicroBundleProvider(ProviderId)]);

    /// <summary>Gets the exact dependencies required by the zeroth bundle.</summary>
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        Array.Empty<MicroBundleDependencyRequest>();

    /// <inheritdoc />
    public void Load(IMicroBundleLoadContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
    }

    /// <inheritdoc />
    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        return false;
    }
}
