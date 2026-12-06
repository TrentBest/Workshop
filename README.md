# The Singularity Workshop

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/Workshop/actions/workflows/sith-policy.yml)
[![Build and test](https://github.com/TrentBest/Workshop/actions/workflows/build.yml/badge.svg?branch=development)](https://github.com/TrentBest/Workshop/actions/workflows/build.yml)
**The zeroth MicroBundle.**

This repository is the first concrete MicroBundle in the Workshop artifact chain.

It is intentionally small. The important thing is that **The Singularity Workshop itself is now a MicroBundle** whose concrete sibling dependencies can be added later by stable MicroBundle ID rather than package-to-package references.

## Enter the Forge

The repository-owned [Forge experience](docs/site/index.html) presents the zeroth bundle as an identity → artifact → composition journey. It is a diegetic, responsive static front door—not a README reskin or a claim that the full Experience runtime is complete.

The Pages workflow validates the site on development pushes and pull requests. Publication is separately gated: only a manual dispatch from `development` with `deploy=true` calls CiAi's reusable deployer at an immutable commit. No deployment has been initiated. This repository is currently private and GitHub reports Pages disabled; enabling a public destination remains an explicit owner decision.

See [Pages experience contract](docs/PAGES_EXPERIENCE.md) for the presentation and publication boundary.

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

## Current implementation scope

The current production type is an identity-and-composition shell. It exposes the stable descriptor and an empty dependency list; `Load` validates its context, and `Arbitrate` returns `false`. It does not yet expose an editor UI, authoring services, Experience admission/publication, or a runnable world. Those capabilities belong at their owning domain boundaries and must be added only through verified contracts.

## Verified behavior

The development-source CI workflow checks out the current `development` branches of FSM_COS, FSM_API, FSM_UserIO, MicroBundleDomain, MicroBundleRepository, and FSM_REST, then builds and tests Workshop against those sources.

The integration tests currently prove:

- the Workshop bundle implements the current MicroBundleDomain contract;
- the bundle can be composed by FSM_COS into a RuntimeAssembly;
- its compiled assembly bytes can be hashed and persisted as a repository artifact;
- the artifact can be retrieved and byte-for-byte verified through the local filesystem repository;
- the production `RestMicroBundleRepository` can retrieve the artifact through the REST transport contract (the test uses a deterministic in-memory `IRestTransport`, not a live HTTP server);
- the production `RestMicroBundleCatalog` can preload and materialize the artifact, validate its runtime identity and version, and expose it to FSM_COS;
- the materialized bundle can be composed by FSM_COS using its stable runtime ID, independently of the repository-local storage ID;
- the REST request uses the exact artifact route and storage address expected by the repository contract.

The repository storage handle used by the test is deliberately different from the Workshop runtime ID. This protects the identity boundary: storage identity is not runtime identity.

## What is not yet proven

The test proves the production REST repository/catalog code path against a deterministic transport double. It does **not** yet prove a live HTTP server or network deployment, Azure storage, publisher authorization, artifact signing/trust policy, or a complete Experience publication/activation flow.

A SHA-256 match proves byte integrity, not publisher identity or code safety; assembly materialization executes trusted bundle code in-process. Publisher authorization and trust policy must remain separate, explicit gates before artifacts are allowed to execute.

## Next composition step

The next implementation proof is the Experience publication/activation path: trace how an Experience declares its MicroBundle roots, how the host resolves and preloads the dependency closure, and how approval/trust is enforced before materialization and execution. Add a second independently published MicroBundle only when that path requires it, and express its concrete dependency by stable ID rather than a sibling project reference.
