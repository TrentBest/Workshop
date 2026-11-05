<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# ✳️ 00 The Singularity Workshop

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/Workshop/actions/workflows/sith-policy.yml)

**The zeroth MicroBundle.**

This repository is the first concrete MicroBundle in the Workshop artifact chain.

It is intentionally small.

The important thing is not the amount of code. The important thing is that **The Singularity Workshop itself is now a MicroBundle** whose concrete sibling dependencies can be added later by stable MicroBundle ID rather than package-to-package references.

This README follows the Workshop's shared [Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/master/DOCUMENTATION_STANDARD.md), while keeping this repository's own purpose and implementation authoritative.

## Boundary

```text
The Singularity Workshop
        |
        | stable MicroBundle IDs
        v
     FSM_COS
        |
        | resolve independently published artifacts
        v
 MicroBundleRepository
```

The Workshop bundle does not reference another concrete MicroBundle package.

That is deliberate.

A future dependency is represented as a `BundleRequest` containing an ID. FSM_COS is the composition boundary that connects that request to whatever independently published artifact currently satisfies it.

## Zeroth identity

The stable bundle identity is:

```text
BundleId = 2110
Version  = 1.0.0
Provider = the-singularity-workshop
```

The word **zeroth** is an architectural role, not a zero-valued ID. MicroBundle IDs are required to be non-zero.

## Current behavior

The first artifact has no sibling dependencies yet.

It:

- exposes its stable identity;
- exposes a Workshop provider;
- implements the FSM_COS MicroBundle contract;
- loads without platform-specific behavior;
- participates in arbitration without mutating composition.

That gives us a clean first artifact to publish into the MicroBundle Repository and resolve through FSM_COS.

## Next composition step

Once this artifact is represented in the repository, the next proof is:

```text
repository
   |
   v
Workshop artifact
   |
   v
materializer
   |
   v
IMicroBundleCatalog
   |
   v
FSM_COS
   |
   v
RuntimeAssembly
```

Then we add a second independently published MicroBundle and make **this** bundle request it by ID.

No sibling project reference is introduced.
