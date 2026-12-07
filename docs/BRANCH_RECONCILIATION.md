# Workshop branch reconciliation

**Audit date:** 2026-12-07 (after owner cleanup)  
**Repository:** `TrentBest/Workshop`  
**Canonical branches:** `development` and `master`  
**Policy:** exactly two persistent branches; owner performs deletion.

## Current inventory

The owner has removed all ten redundant `genesis/*` branches. The live remote inventory now contains three branches:

| Branch | Head SHA | Disposition |
|---|---|---|
| `development` | `7724784fd8583363299177660b5b27161dbb1e48` (latest documentation head; Build #56 evidence is pinned to `0c677bccde38d70edc001c5cd911290447e9e552`) | Keep — active source |
| `master` | Current published baseline; latest observed head `88e725208211312270dd4b9907a4a57541be05a0` | Keep — immutable release baseline |
| `chore/align-current-packages` | `70ac72dc1843a9c34913ace858f03017b32ea1ef` | Superseded; open PR #1 must be closed before owner deletes this branch |

The required two-branch policy is not yet satisfied because the superseded chore branch and its open PR remain.

## PR #1 disposition

[PR #1 — chore: align current published package dependencies](https://github.com/TrentBest/Workshop/pull/1) is **not to be merged**. Its useful dependency update has been carried forward and improved on `development`:

- FSM_COS package fallback: `0.1.0-alpha.6`;
- MicroBundleDomain package fallback: `1.0.1`;
- conditional source-mode project references remain intact;
- CI now separately validates development-source integration and the published-package consumer build.

The latest completed Build and test run [#56](https://github.com/TrentBest/Workshop/actions/runs/47728457486) passed both jobs (10/10 source integration tests):
- .NET 10 source integration tests;
- .NET 10 published-package consumer build.

**Owner action:** close PR #1 as superseded, then delete `chore/align-current-packages`. Do not merge it. No further branch cleanup is needed after that; the expected inventory is exactly `development` and `master`.

## Policy verification

The earlier Sith Policy failure on development occurred before the ten genesis branches were removed. The exact-head policy run [#107](https://github.com/TrentBest/Workshop/actions/runs/47728454590) confirms the inventory is still non-compliant solely because `chore/align-current-packages` remains. Re-run [Sith Policy](https://github.com/TrentBest/Workshop/actions/workflows/sith-policy.yml) after PR #1 is closed and its branch is deleted.

Neither canonical branch was changed by this reconciliation. No branch deletion, PR closure/merge, package release, or deployment was performed by this audit.
