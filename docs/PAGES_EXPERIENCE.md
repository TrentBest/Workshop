# Workshop Forge Pages experience

**Repository role:** The zeroth MicroBundle identity and artifact-to-FSM_COS composition proof.  
**Visitor identity:** The Forge — a threshold where identity becomes an artifact and an artifact becomes a composed capability.  
**Implementation:** `docs/site/index.html`  
**Workflow:** `.github/workflows/pages.yml`  
**Narrative coordination:** [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21)

## Visitor journey

The Forge opens with a silent, five-beat arrival sequence (approximately 25 seconds) and then hands control to a single-stage, responsive evidence console rather than a scrolling README. This is Workshop's repository-specific introduction under StoryBuilder's proposed [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md).

1. **Threshold:** identify the Workshop as the zeroth MicroBundle.
2. **Identity:** show the stable bundle ID, version, provider, and current empty dependency set.
3. **Artifact:** explain that the repository stores immutable bytes addressed by storage identity and content hash.
4. **Composition:** show the boundary to FSM_COS and RuntimeAssembly.
5. **Proof:** link to the exact integration test and Actions run, while showing branch-policy cleanup and incomplete integration gates separately.

The opening is a timed, silent text-and-symbol sequence over the Forge's authored SVG/CSS illustration. Skip, Replay, Continue, Escape, and arrow-key beat navigation are provided; reduced-motion visitors receive manual progression instead of timed transitions. The anvil/orbit illustration remains conceptual artwork, not a live renderer, physics simulation, or telemetry feed. The post-arrival destination is an evidence-console / link-navigation model, deliberately chosen over FPS or RPG movement because this repository currently proves an artifact/composition chain rather than a traversable world. The page does not claim avatar movement, world collision, or pointer-lock interaction.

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

**Hosting state (2026-12-07):** the repository is public and GitHub reports Pages enabled. The candidate destination is `https://trentbest.github.io/Workshop/`, but no Forge artifact has been deployed and the live URL has not been verified. On source head `021fe560a615bb3ec0355b81e2afa4ddbb4e328e`, Build #63 passed both source-integration and published-package consumer jobs ([run #63](https://github.com/TrentBest/Workshop/actions/runs/47755604152)); Pages validation #47 passed while artifact preparation and deployment were correctly skipped for a push ([run #47](https://github.com/TrentBest/Workshop/actions/runs/47755604451)). Sith Policy #114 failed solely because the superseded `chore/align-current-packages` branch remains ([run #114](https://github.com/TrentBest/Workshop/actions/runs/47755604107)). These runs validate the prior page revision, not the new cinematic commit. First publication remains gated on StoryBuilder's review and a deliberate manual dispatch with `deploy=true`.

## Accessibility and responsive behavior

- Semantic landmarks, headings, labels, and links are present.
- The SVG forge includes a text alternative.
- The arrival sequence, forge orbit, and station motion are decorative; `prefers-reduced-motion` removes animation and transitions without hiding content.\n- Keyboard focus is visibly indicated on every navigation and action link.
- Desktop uses a fixed-stage layout; smaller screens reflow into a readable vertical layout.
- Core identity, evidence, and navigation remain plain HTML and do not require JavaScript.
\n\n## Current visitor-review boundary\n\nThe cinematic is a browser-side authored sequence, not a StoryBuilder scene runtime, live Renderer/Visualize scene, or generated media playback. The chosen evidence-console model is an explicit alternative to FPS/RPG controls until Workshop has a real navigable world. Browser-level screen-reader, keyboard, mobile, and reduced-motion review remains required; static Pages validation does not prove those interactions. StoryBuilder #21 remains the coordination thread; no canonical Workshop destination ID or scene-manifest relationship is asserted until StoryBuilder confirms it.\n