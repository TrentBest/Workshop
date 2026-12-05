# The Singularity Workshop

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/Workshop/actions/workflows/sith-policy.yml)
[![Build and test](https://github.com/TrentBest/Workshop/actions/workflows/build.yml/badge.svg?branch=development)](https://github.com/TrentBest/Workshop/actions/workflows/build.yml)
**The zeroth MicroBundle.**

This repository is the first concrete MicroBundle in the Workshop artifact chain.

It is intentionally small. The important thing is that **The Singularity Workshop itself is now a MicroBundle** whose concrete sibling dependencies can be added later by stable MicroBundle ID rather than package-to-package references.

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

The Workshop bundle does not reference another concrete MicroBundle package. That is deliberate. A future dependency is represented by a stable ID and resolved at the composition boundary.

## Zeroth identity

```text
BundleId = 2110
Version  = 1.0.0
Provider = the-singularity-workshop
```

The word **zeroth** is an architectural role, not a zero-valued ID. MicroBundle IDs are required to be non-zero.

## Verified behavior

The development-source CI workflow checks out the current `development` branches of FSM_COS, FSM_API, FSM_UserIO, MicroBundleDomain, MicroBundleRepository, and FSM_REST, then builds and tests Workshop against those sources.

The integration tests currently prove:

- the Workshop bundle implements the current MicroBundleDomain contract;
- the bundle can be composed by FSM_COS into a RuntimeAssembly;
- its compiled assembly bytes can be hashed and persisted as a repository artifact;
- the artifact can be retrieved and byte-for-byte verified through the local filesystem repository;
- the assembly materializer can instantiate the artifact as a MicroBundle;
- the materialized bundle can be composed by FSM_COS using its stable runtime ID, independently of the repository-local storage ID.

The repository storage handle used by the test is deliberately different from the Workshop runtime ID. This protects the identity boundary: storage identity is not runtime identity.

## What is not yet proven

The passing test uses the local filesystem repository and a test-local catalog to bridge the materialized bundle into FSM_COS. It does **not** yet exercise the production `RestMicroBundleCatalog`, remote REST transport, Azure storage, publisher authorization, or a complete Experience publication/activation flow.

The next integration proof should exercise the production REST catalog and transport boundary, then separately validate the Experience publication path. A SHA-256 match proves byte integrity, not publisher identity or code safety; assembly materialization executes trusted bundle code in-process.

## Next composition step

Once the production repository delivery path is proven, add a second independently published MicroBundle and make **this** bundle request it by stable ID. No sibling project reference should be introduced for that concrete dependency.
