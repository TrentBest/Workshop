# Workshop branch reconciliation

**Audit date:** 2026-12-08  
**Repository:** `TrentBest/Workshop`  
**Canonical branches:** `development` and `master`  
**Policy:** exactly two persistent branches; branch deletion and PR closure remain owner-controlled.

## Live inventory

The live remote inventory currently contains three branches:

| Branch | Current head | Disposition |
|---|---|---|
| `development` | `c5aad76b4c5fdc5565e93beadb8de3cef8368cd0` | Keep — active source |
| `master` | `cf9d5c81008825b83ca1d1d8697bf290ea05bcac` | Keep — published baseline; do not modify |
| `chore/align-current-packages` | `70ac72dc1843a9c34913ace858f03017b32ea1ef` | Superseded candidate; owner action remains |

The required two-branch policy is **not compliant** while the chore branch remains.

## PR #1 and unique-work audit

[PR #1 — chore: align current published package dependencies](https://github.com/TrentBest/Workshop/pull/1) remains open and must **not** be merged.

Comparison of `development...chore/align-current-packages` reports:

- one commit ahead on the chore branch;
- 97 commits behind `development`;
- one changed file: `TheSingularityWorkshop.Workshop.csproj`;
- the only unique diff is two package-version changes (two additions, two deletions).

The proposed PR dependency state is obsolete. Current `development` already carries the useful alignment and has the stronger split validation:
- FSM_COS package fallback: `0.1.0-alpha.6`;
- MicroBundleDomain package fallback: `1.0.1`;
- conditional development-source project references remain available;
- CI validates both repository-source integration and the published-package consumer build.

No unique implementation or documentation work from the PR branch needs to be merged. Its single dependency-only commit is superseded by current `development`.

**Owner action:** close PR #1 as superseded, then manually delete `TrentBest/Workshop:chore/align-current-packages`. Do not merge it. No branch deletion or PR closure has been performed by this audit.

## Exact-head evidence

On active source head `c5aad76b4c5fdc5565e93beadb8de3cef8368cd0`:

- [Build and test #88](https://github.com/TrentBest/Workshop/actions/runs/47981766842) completed successfully. It validates the development-source integration and published-package consumer build.
- [Workshop Pages verification #72](https://github.com/TrentBest/Workshop/actions/runs/47981767221) completed successfully. This is validation only; artifact preparation and deployment remain gated behind an explicit manual dispatch with `deploy=true`.
- [Sith Policy #140](https://github.com/TrentBest/Workshop/actions/runs/47981766831) correctly failed because the extra chore branch remains.

These runs refer to the exact source head above. They do not represent a Pages deployment or package publication.

## Final acceptance

After the owner closes PR #1 and deletes the superseded branch:

1. Re-read the live remote branch inventory.
2. Confirm it contains exactly `development` and `master`.
3. Re-run Sith Policy against the resulting `development` head.
4. Keep `master` unchanged.

No merge, PR closure, branch deletion, force-push, release, package publication, or Pages deployment is authorized by this reconciliation.
