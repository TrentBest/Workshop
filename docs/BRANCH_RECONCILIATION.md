# Workshop branch reconciliation

**Audit date:** 2026-12-06 (refreshed after the current development changes)  
**Repository:** `TrentBest/Workshop`  
**Canonical branches:** `development` and `master`  
**Policy:** exactly two persistent branches; owner performs deletion.

## Inventory observed

The remote branch inventory contained 13 branches:

| Branch | Head SHA | Relationship to development | PR / disposition |
|---|---|---|---|
| `development` | `21ed87bcbb575546098d0bd86b47e21d8e6b279d` at refreshed inventory | Canonical active branch; subsequent commits continue here | Keep |
| `master` | `dc7455a8683f97b8653ddf880e5ccafa144a3dfa` | Canonical published baseline | Keep |
| `genesis/universe-foundation` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Exact common root; 0 commits ahead / 42 behind development | No open PR; ready for owner deletion |
| `genesis/universe-foundation-final` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `genesis/universe-foundation-v2` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `genesis/universe-foundation-v3` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `genesis/universe-foundation-v4` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `genesis/universe-foundation-v5` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `genesis/universe-foundation-v6` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `genesis/universe-foundation-v7` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `genesis/universe-foundation-v8` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `genesis/universe-foundation-v9` | `dfd602db94a7c84d2db4cec20acb815c8a6044dc` | Same exact common root; 0 ahead / 42 behind | No open PR; ready for owner deletion |
| `chore/align-current-packages` | `70ac72dc1843a9c34913ace858f03017b32ea1ef` | Diverged: 1 commit ahead / 36 behind; its only unique commit changes package versions | Open [PR #1](https://github.com/TrentBest/Workshop/pull/1); close PR before deleting branch |

The ten `genesis/*` branches all point to the same root commit. That commit is an ancestor of current `development`; the compare reports zero commits unique to the genesis side. The complete open-PR inventory contained only PR #1, whose head is `chore/align-current-packages`.

## Preservation of the chore branch's useful change

PR #1 proposes changing the package references to FSM_COS `0.1.0-alpha.5` and MicroBundleDomain `1.0.1`. The current development branch has now preserved and improved that intent without importing the stale branch:

- FSM_COS package fallback: `0.1.0-alpha.6`, the latest package listed on the NuGet publisher page at audit time;
- MicroBundleDomain package fallback: `1.0.1`;
- conditional source-mode project references remain intact;
- CI now has a separate package-mode consumer build in addition to the full source-integration test job.

The package-mode build and the current Pages validation are still pending against the latest development head. Do not close PR #1 or delete its branch until those checks finish successfully. The PR is not mergeable as-is and must not be merged.

## Owner deletion instructions

**READY FOR OWNER DELETION — OWNER ACTION**

The following ten branches can be deleted by the owner now. They have no open PRs and contain no commits unique from the preserved development history:

- `TrentBest/Workshop:genesis/universe-foundation`
- `TrentBest/Workshop:genesis/universe-foundation-final`
- `TrentBest/Workshop:genesis/universe-foundation-v2`
- `TrentBest/Workshop:genesis/universe-foundation-v3`
- `TrentBest/Workshop:genesis/universe-foundation-v4`
- `TrentBest/Workshop:genesis/universe-foundation-v5`
- `TrentBest/Workshop:genesis/universe-foundation-v6`
- `TrentBest/Workshop:genesis/universe-foundation-v7`
- `TrentBest/Workshop:genesis/universe-foundation-v8`
- `TrentBest/Workshop:genesis/universe-foundation-v9`

**Do not delete yet:** `TrentBest/Workshop:chore/align-current-packages`. First allow the current package-mode consumer build to pass, then close [PR #1](https://github.com/TrentBest/Workshop/pull/1), and only then delete its head branch.

Neither canonical branch was changed. No branch was deleted, no PR was closed or merged, and no release or deployment was performed by this audit.

## Revalidation after owner cleanup

After the owner deletes the ten genesis branches (and later closes PR #1 and deletes the chore branch), rerun [Sith Policy](https://github.com/TrentBest/Workshop/actions/workflows/sith-policy.yml). The required final inventory is exactly `development` and `master`.
