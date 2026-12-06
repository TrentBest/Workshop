# Workshop Forge Pages experience

**Repository role:** The zeroth MicroBundle identity and artifact-to-FSM_COS composition proof.  
**Visitor identity:** The Forge — a threshold where identity becomes an artifact and an artifact becomes a composed capability.  
**Implementation:** `docs/site/index.html`  
**Workflow:** `.github/workflows/pages.yml`  
**Narrative coordination:** [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21)

## Visitor journey

The Forge is a single-stage, responsive introduction rather than a scrolling README.

1. **Threshold:** identify the Workshop as the zeroth MicroBundle.
2. **Identity:** show the stable bundle ID, version, provider, and current empty dependency set.
3. **Artifact:** explain that the repository stores immutable bytes addressed by storage identity and content hash.
4. **Composition:** show the boundary to FSM_COS and RuntimeAssembly.
5. **Proof:** link to the exact integration test and Actions run, while showing branch-policy cleanup and incomplete integration gates separately.

The central anvil/orbit illustration is authored SVG/CSS artwork. It is a conceptual diagram, not a live renderer, physics simulation, or telemetry feed. The page labels that distinction in its accessible description and footer.

## Evidence boundary

The current integration proof establishes:
- Workshop implements the MicroBundleDomain contract;
- artifact bytes are hashed and persisted/retrieved through the local repository;
- production REST repository/catalog code is exercised through a deterministic in-memory transport;
- materialized identity is resolved independently from repository storage identity;
- FSM_COS composes the materialized bundle into a RuntimeAssembly.

It does not establish a live HTTP server, remote deployment, Azure storage, publisher authorization/signing, Experience admission/publication, or a full runnable Workshop editor. Those gaps remain visible instead of being represented as working controls.

The source-linked proof console is an evidence snapshot. A link to an Actions run proves only what that exact run reports for its exact source SHA; it is not a live telemetry feed.

## Publication governance

The Pages workflow:
- validates the static entry point on pushes and pull requests to `development`;
- never deploys from a push or pull request;
- uploads and calls the reusable CiAi deployment workflow only after a manual `workflow_dispatch` on `development` with `deploy=true`;
- pins the reusable CiAi workflow to immutable commit `d5df3d2523b1fb9e27deaf04c984388adb31f36f`;
- does not change repository visibility, Pages settings, default branch, or any release/package state.

**Hosting state (2026-12-06):** the repository is public and GitHub reports Pages enabled. The candidate destination is `https://trentbest.github.io/Workshop/`, but no Forge artifact has been deployed and the live URL has not been verified. The exact-head Pages validation passed on source `28ce277e465388ae4defdd742fbc73fceb118ea6` ([run #23](https://github.com/TrentBest/Workshop/actions/runs/47702163756)); its artifact-upload and deploy jobs were correctly skipped because it was a push. The source-integration and published-package consumer jobs also passed ([Build #39](https://github.com/TrentBest/Workshop/actions/runs/47702163422)). First publication remains gated on StoryBuilder coordination and a deliberate manual dispatch with `deploy=true`.

## Accessibility and responsive behavior

- Semantic landmarks, headings, labels, and links are present.
- The SVG forge includes a text alternative.
- The arrival sequence, forge orbit, and station motion are decorative; `prefers-reduced-motion` removes animation and transitions without hiding content.\n- Keyboard focus is visibly indicated on every navigation and action link.
- Desktop uses a fixed-stage layout; smaller screens reflow into a readable vertical layout.
- Core identity, evidence, and navigation remain plain HTML and do not require JavaScript.
