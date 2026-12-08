# Workshop Forge Pages experience

**Repository role:** The zeroth MicroBundle identity and artifact-to-FSM_COS composition proof.  
**Visitor identity:** The Forge — a threshold where identity becomes an artifact and an artifact becomes a composed capability.  
**Implementation:** `docs/site/index.html`  
**Workflow:** `.github/workflows/pages.yml`  
**Narrative coordination:** [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21)

## Visitor journey

The Forge opens with a silent, five-beat arrival sequence (approximately 25 seconds) and then hands control to a single-stage, responsive evidence console rather than a scrolling README. This is Workshop's repository-specific introduction under StoryBuilder's proposed [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md).

1. **Threshold:** establish the need for an addressable capability.
2. **Identity:** reveal MicroBundle 2110, descriptor version 1.0.0, provider, and empty dependency set.
3. **Artifact:** demonstrate the immutable assembly artifact, content hash, and separation of storage/runtime identity.
4. **Composition:** reveal FSM_COS and RuntimeAssembly as the owning composition boundary.
5. **Invitation:** hand control to the visitor to inspect evidence, source, and unresolved gates.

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

**Historical hosting checkpoint (2026-12-07):** the repository is public and GitHub reports Pages enabled. The candidate destination is `https://trentbest.github.io/Workshop/`, but no Forge artifact has been deployed and the live URL has not been verified. On source head `021fe560a615bb3ec0355b81e2afa4ddbb4e328e`, Build #63 passed both source-integration and published-package consumer jobs ([run #63](https://github.com/TrentBest/Workshop/actions/runs/47755604152)); Pages validation #47 passed while artifact preparation and deployment were correctly skipped for a push ([run #47](https://github.com/TrentBest/Workshop/actions/runs/47755604451)). Sith Policy #114 failed solely because the superseded `chore/align-current-packages` branch remains ([run #114](https://github.com/TrentBest/Workshop/actions/runs/47755604107)). These runs validate the prior page revision, not the new cinematic commit. First publication remains gated on StoryBuilder's review and a deliberate manual dispatch with `deploy=true`.

## Accessibility and responsive behavior

- Semantic landmarks, headings, labels, and links are present.
- The SVG forge includes a text alternative.
- The arrival dialog exposes its current beat through a polite live region and provides visible Skip, Replay, Continue, and Enter controls.
- `prefers-reduced-motion` disables automatic beat timing and motion-dependent transitions without hiding content.
- Escape skips the arrival; left/right arrows navigate beats; Tab and Shift+Tab cycle within the visible arrival controls; dismissing the dialog restores focus to Replay.
- Desktop uses a fixed-stage layout; smaller screens reflow into a readable vertical layout.
- The underlying identity, evidence, and navigation remain readable HTML when JavaScript is unavailable; the cinematic controls require JavaScript.


## Current visitor-review boundary

The cinematic is a browser-side authored sequence, not a StoryBuilder scene runtime, live Renderer/Visualize scene, or generated media playback. The chosen evidence-console model is an explicit alternative to FPS/RPG controls until Workshop has a real navigable world. Browser-level screen-reader, keyboard, mobile, and reduced-motion review remains required; the Pages validator checks the presence of the focus-cycle logic and static script syntax, but does not prove runtime behavior. StoryBuilder #21 remains the coordination thread; no canonical Workshop destination ID or scene-manifest relationship is asserted until StoryBuilder confirms it.


## Previous exact-head checkpoint (2026-12-08; superseded below)

Development commit `ce06cef0fe04f77e86f111fec9546e851574bb07` passed [Build and test #74](https://github.com/TrentBest/Workshop/actions/runs/47953631262): both the repository-source integration job and published-package consumer build succeeded, and the source-integration suite passed 10/10 tests. [Forge Pages verification #58](https://github.com/TrentBest/Workshop/actions/runs/47953631645) passed, including the extracted arrival script's `node --check`. The prior exact-head source run exposed an upstream FSM_API integer-backed lifecycle compile mismatch; the subsequent current-source run passed. The reproduction was attached to [FSM_API #36](https://github.com/TrentBest/FSM_API/issues/36) for upstream tracking; Workshop retains the moving source integration gate rather than pinning around it.

[Sith Policy #126](https://github.com/TrentBest/Workshop/actions/runs/47953631243) still fails because `chore/align-current-packages` remains alongside the required `development` and `master` branches. Branch cleanup remains owner-controlled. Pages artifact preparation and deployment were skipped; the candidate URL remains unverified and unpublished. Browser-level accessibility review and StoryBuilder's canonical destination decision remain open.


## Previous exact-head checkpoint (2026-12-08; superseded below)

Development commit `04757a6094a96ec8a1adcef27f840b7a1caec4d7` passed [Build and test #76](https://github.com/TrentBest/Workshop/actions/runs/47953961686): both the repository-source integration job and published-package consumer build succeeded, with all 10 source-integration tests passing. [Forge Pages verification #60](https://github.com/TrentBest/Workshop/actions/runs/47953961931) passed the entry-point, visitor-contract, source-evidence-link, and extracted JavaScript syntax checks; artifact preparation and deployment were skipped on the push. [Sith Policy #128](https://github.com/TrentBest/Workshop/actions/runs/47953961502) remains blocked only by the extra `chore/align-current-packages` branch; owner-controlled cleanup is still required.

The exact-head review found that the visitor page and its validator still referenced older run IDs (#63, #114, #47), despite the newer successful checkpoint. The current correction updates those references to #76, #128, and #60 and fixes four literal escaped-newline sequences in the HTML. The corrected revision must pass fresh exact-head validation before it is called verified. No Pages artifact was deployed; the candidate URL remains unverified. StoryBuilder has not yet confirmed a canonical Forge destination ID or scene-manifest relationship, and browser-level accessibility review remains open.


## Latest corrected checkpoint (2026-12-08)

Development commit `02c67540df4da0ff27f1b37a357f39ebb83a8b2c` passed [Build and test #84](https://github.com/TrentBest/Workshop/actions/runs/47981594004): both the development-source integration suite and published-package consumer build succeeded. [Forge Pages verification #68](https://github.com/TrentBest/Workshop/actions/runs/47981594384) passed the visitor contract, source-evidence links, extracted JavaScript syntax, focus-cycle marker, and escaped-newline regression guard. Artifact preparation and deployment were skipped on the push. [Sith Policy #136](https://github.com/TrentBest/Workshop/actions/runs/47981594053) remains blocked solely by the noncanonical `chore/align-current-packages` branch; the owner must close superseded PR #1 and remove that branch manually.

The page and validator now reference the same exact evidence checkpoint. The arrival dialog also traps Tab/Shift+Tab within visible controls, restores focus to Replay when dismissed, and retains Escape/arrow-key controls plus reduced-motion manual progression. Static CI confirms source markers and JavaScript syntax; it is not a substitute for real browser, screen-reader, mobile, or physical-device review. The candidate Pages URL remains unpublished and unverified. StoryBuilder has not yet confirmed a canonical Forge destination ID or scene-manifest relationship.
