<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/abandoned-mine.svg" alt="Abandoned Mine — this repository is retired and preserved as an archive" width="100%" />
</p>

> **Repository status: ABANDONED / RETIRED.** This short-name repository is no longer an active development destination. Its unique MicroBundle source and integration proof are being consolidated into the canonical [TheSingularityWorkshop.Workshop](https://github.com/TrentBest/TheSingularityWorkshop.Workshop) repository. Preserve this repository as historical evidence until migration and verification are complete; do not treat it as the active Workshop Experience.

# The Singularity Workshop

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/Workshop/actions/workflows/sith-policy.yml)
[![Build and test](https://github.com/TrentBest/Workshop/actions/workflows/build.yml/badge.svg?branch=development)](https://github.com/TrentBest/Workshop/actions/workflows/build.yml)
**The zeroth MicroBundle.**

This repository is the first concrete MicroBundle in the Workshop artifact chain.

It is intentionally small. The important thing is that **The Singularity Workshop itself is now a MicroBundle** whose concrete sibling dependencies can be added later by stable MicroBundle ID rather than package-to-package references.

## Enter the Forge

The repository-owned [Forge experience](docs/site/index.html) opens with a silent, five-beat, approximately 25-second arrival—threshold → identity → artifact → composition → invitation—then hands visitors to a responsive evidence console. It follows StoryBuilder's proposed [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md) with an explicitly justified evidence-console navigation model; it is not an FPS/RPG world or a claim that the full Experience runtime is complete.

The Pages workflow validates the site on development pushes and pull requests. Publication is separately gated: only a manual dispatch from `development` with `deploy=true` calls CiAi's reusable deployer at an immutable commit. No deployment has been initiated. The repository is now public and GitHub Pages is enabled; the candidate destination is `https://trentbest.github.io/Workshop/`. Publication remains gated on StoryBuilder coordination and an explicit manual dispatch with `deploy=true`.

See [Pages experience contract](docs/PAGES_EXPERIENCE.md) for the presentation and publication boundary.

## Current architectural role

This repository is an independently packageable, host-neutral MicroBundle identity and an integration/test harness. It is **not** the Hub, a general workflow executor, or an application host today. The open [role-boundary audit](https://github.com/TrentBest/Workshop/issues/2) records the distinction.

- **MicroBundleDomain** owns the bundle contract and stable dependency request semantics.
- **MicroBundleRepository** owns opaque artifact addressing and storage/retrieval.
- **FSM_COS** owns MicroBundle resolution, loading, arbitration, and RuntimeAssembly composition.
- **FSM_Execution** owns general Hub workflow validation, sequencing, cancellation, status, and structured outcomes.
- **GUI** is optional semantic presentation selected by a host; it does not own execution state.
- **The host** decides what to present and when to execute an approved composition.

```text
Workshop MicroBundle
       |
       | build assembly + SHA-256 identity
       v
MicroBundleRepository (opaque bytes)
       |
       | host retrieves, verifies, materializes
       v
FSM_COS (compose RuntimeAssembly)
       |
       v
Host / application
       |
       +--> FSM_Execution for Hub workflows
       +--> GUI when the host chooses human presentation
```

The Workshop bundle does not reference another concrete MicroBundle package. That is deliberate. Any future dependency is expressed by stable ID and resolved at the host's composition boundary. Composition is not general workflow execution, and this bundle does not perform either operation itself.

## Zeroth identity

```text
BundleId = 2110
Version  = 1.0.0
Provider = the-singularity-workshop
```

The word **zeroth** is an architectural role, not a zero-valued ID. MicroBundle IDs are required to be non-zero.

The MicroBundle descriptor version (`1.0.0`) and the NuGet package version (`0.1.0-alpha.1` in the project file) are separate version axes: the former identifies this bundle contract; the latter versions the distributable .NET package. A `1.0.0` bundle descriptor does not mean the NuGet package has reached `1.0.0` or been released.

## Current implementation scope

The current production type is an identity anchor, not an orchestration engine. It exposes the stable descriptor and an empty dependency list; `Load` validates its context, and `Arbitrate` returns `false`. It does not yet expose an editor UI, authoring services, Experience admission/publication, a host, or a runnable world. FSM_COS performs composition; FSM_Execution owns general workflow execution; GUI remains optional presentation. Those capabilities belong at their owning domain boundaries and must be added only through verified contracts.

## Verified behavior

The development-source CI workflow checks out the current `development` branches of FSM_COS, FSM_API, FSM_UserIO, MicroBundleDomain, MicroBundleRepository, and FSM_REST, then builds and tests Workshop against those sources.

The integration tests currently prove:

- the Workshop bundle implements the current MicroBundleDomain contract;
- identity-contract tests verify that `Load` accepts a host context without requesting configuration and `Arbitrate` declines composition in rounds 0–2;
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


## Previous exact-head verification (2026-12-08; superseded below)

On development commit `ce06cef0fe04f77e86f111fec9546e851574bb07`, [Build and test #74](https://github.com/TrentBest/Workshop/actions/runs/47953631262) passed both the source-integration job and the published-package consumer build. The source-integration suite passed all 10 tests against the current checked-out development dependencies. [Forge Pages verification #58](https://github.com/TrentBest/Workshop/actions/runs/47953631645) passed the entry-point, visitor-contract, evidence-link, and arrival JavaScript syntax checks. [Sith Policy #126](https://github.com/TrentBest/Workshop/actions/runs/47953631243) correctly remains failing while the extra `chore/align-current-packages` branch exists; the permanent branch set must be exactly `development` and `master`. These are validation results, not a Pages deployment or package release.


## Previous exact-head verification (2026-12-08; superseded below)

On development commit `04757a6094a96ec8a1adcef27f840b7a1caec4d7`, [Build and test #76](https://github.com/TrentBest/Workshop/actions/runs/47953961686) passed both source-integration and published-package consumer jobs; all 10 source-integration tests passed. [Forge Pages verification #60](https://github.com/TrentBest/Workshop/actions/runs/47953961931) passed the visitor-contract and JavaScript syntax checks, with deployment skipped. [Sith Policy #128](https://github.com/TrentBest/Workshop/actions/runs/47953961502) remains blocked by the single extra `chore/align-current-packages` branch. A follow-up source review found the page and validator still pointed to older run IDs; the evidence references and HTML newline formatting are being corrected, and fresh exact-head validation is required before the corrected revision is considered verified. No deployment or package release occurred.


## Latest corrected verification (2026-12-08)

On development commit `02c67540df4da0ff27f1b37a357f39ebb83a8b2c`, [Build and test #84](https://github.com/TrentBest/Workshop/actions/runs/47981594004) passed both development-source integration tests and the published-package consumer build. [Forge Pages verification #68](https://github.com/TrentBest/Workshop/actions/runs/47981594384) passed the visitor contract, evidence-link, focus-cycle, escaped-newline, and extracted JavaScript syntax checks; deployment was skipped. [Sith Policy #136](https://github.com/TrentBest/Workshop/actions/runs/47981594053) remains blocked only by the extra `chore/align-current-packages` branch. The visitor page and validator now share these evidence references. No Pages deployment, package publication, or release occurred.
