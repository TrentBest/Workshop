using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.Workshop;

/// <summary>
/// The zeroth MicroBundle: the identity and composition root of The Singularity Workshop.
/// </summary>
/// <remarks>
/// This bundle deliberately knows nothing about concrete sibling MicroBundles.
/// Its dependency list is expressed only as stable MicroBundle IDs, allowing the
/// composition boundary in FSM_COS to connect independently published artifacts.
/// </remarks>
public sealed class TheSingularityWorkshopMicroBundle : IMicroBundle
{
    /// <summary>
    /// Stable MicroBundle identity for the zeroth Workshop bundle.
    /// </summary>
    public const ulong BundleId = 2110UL;

    /// <summary>
    /// Stable provider identity exposed by the zeroth bundle.
    /// </summary>
    public const string ProviderId = "the-singularity-workshop";

    public MicroBundleDescriptor Descriptor { get; } =
        new(
            BundleId,
            "1.0.0",
            providers: [new MicroBundleProvider(ProviderId)]);

    public IReadOnlyList<BundleRequest> Dependencies { get; } =
        Array.Empty<BundleRequest>();

    public void Load(MicroBundleLoadContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
    }

    public bool Arbitrate(ArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        return false;
    }
}
