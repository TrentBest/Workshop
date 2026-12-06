# Workshop branch reconciliation

**Audit date:** 2026-12-06 (after owner cleanup)  
**Repository:** `TrentBest/Workshop`  
**Canonical branches:** `development` and `master`  
**Policy:** exactly two persistent branches; owner performs deletion.

## Current inventory

The owner has removed all ten redundant `genesis/*` branches. The live remote inventory now contains three branches:

| Branch | Head SHA | Disposition |
|---|---|---|
| `development` | `41d29b0260acc7326e0dacf4dd638e7008f0f643` at last completed CI evidence | Keep — active source |
| `master` | Current published baseline; latest observed head `88e725208211312270dd4b9907a4a57541be05a0` | Keep — immutable release baseline |
| `chore/align-current-packages` | `70ac72dc1843a9c34913ace858f03017b32ea1ef` | Superseded; open PR #1 must be closed before owner deletes this branch |

The required two-branch policy is not yet satisfied because the superseded chore branch and its open PR remain.

## PR #1 disposition

[PR #1 — chore: align current published package dependencies](https://github.com/TrentBest/Workshop/pull/1) is **not to be merged**. Its useful dependency update has been carried forward and improved on `development`:

- FSM_COS package fallback: `0.1.0-alpha.6`;
- MicroBundleDomain package fallback: `1.0.1`;
- conditional source-mode project references remain intact;
- CI now separately validates development-source integration and the published-package consumer build.

The current completed Build and test run [#28](https://github.com/TrentBest/Workshop/actions/runs/47692292670) passed both jobs:
- .NET 10 source integration tests;
- .NET 10 published-package consumer build.

**Owner action:** close PR #1 as superseded, then delete `chore/align-current-packages`. Do not merge it. No further branch cleanup is needed after that; the expected inventory is exactly `development` and `master`.

## Policy verification

The earlier Sith Policy failure on development occurred before the ten genesis branches were removed. A subsequent policy run was triggered by the owner's branch deletions and is being checked against the reduced inventory. Re-run [Sith Policy](https://github.com/TrentBest/Workshop/actions/workflows/sith-policy.yml) after PR #1 is closed and its branch is deleted.

Neither canonical branch was changed by this reconciliation. No branch deletion, PR closure/merge, package release, or deployment was performed by this audit.
