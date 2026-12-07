# Workshop branch reconciliation

**Audit date:** 2026-12-07 (after owner cleanup)  
**Repository:** `TrentBest/Workshop`  
**Canonical branches:** `development` and `master`  
**Policy:** exactly two persistent branches; owner performs deletion.

## Current inventory

The owner has removed all ten redundant `genesis/*` branches. The live remote inventory now contains three branches:

| Branch | Head SHA | Disposition |
|---|---|---|
| `development` | Current live branch head; active source (see [branch](https://github.com/TrentBest/Workshop/tree/development)) | Keep — active source |
| `master` | Current published baseline; latest observed head `88e725208211312270dd4b9907a4a57541be05a0` | Keep — immutable release baseline |
| `chore/align-current-packages` | `70ac72dc1843a9c34913ace858f03017b32ea1ef` | Superseded; open PR #1 must be closed before owner deletes this branch |

The required two-branch policy is not yet satisfied because the superseded chore branch and its open PR remain.

## PR #1 disposition

[PR #1 — chore: align current published package dependencies](https://github.com/TrentBest/Workshop/pull/1) is **not to be merged**. Its useful dependency update has been carried forward and improved on `development`:

- FSM_COS package fallback: `0.1.0-alpha.6`;
- MicroBundleDomain package fallback: `1.0.1`;
- conditional source-mode project references remain intact;
- CI now separately validates development-source integration and the published-package consumer build.

The latest fully completed build checkpoint before the current Forge cinematic refresh, [Build #63](https://github.com/TrentBest/Workshop/actions/runs/47755604152) on `021fe560a615bb3ec0355b81e2afa4ddbb4e328e`, passed both jobs (source integration tests and published-package consumer build):
- .NET 10 source integration tests;
- .NET 10 published-package consumer build.

**Owner action:** close PR #1 as superseded, then delete `chore/align-current-packages`. Do not merge it. No further branch cleanup is needed after that; the expected inventory is exactly `development` and `master`.

## Policy verification

The earlier Sith Policy failure on development occurred before the ten genesis branches were removed. The exact-head policy run [#114](https://github.com/TrentBest/Workshop/actions/runs/47755604107) confirms the inventory is still non-compliant solely because `chore/align-current-packages` remains. The same branch inventory was observed on the latest audit; the current Forge/docs refresh has its own policy run pending. Re-run [Sith Policy](https://github.com/TrentBest/Workshop/actions/workflows/sith-policy.yml) after PR #1 is closed and its branch is deleted.

Neither canonical branch was changed by this reconciliation. No branch deletion, PR closure/merge, package release, or deployment was performed by this audit.
