# AutoDuty Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/erdelf/AutoDuty> (remote `origin`, default branch `master`).
- Base: `29894a790996d8b04149dd37e5550ea3f942c985` ("Merge pull request #101 from Erisen8974/dev", committed 2025-12-15). No tag. At this commit `AutoDuty/AutoDuty.csproj` uses `Dalamud.NET.Sdk/13.1.0` and `Version` 0.0.0.0; `AutoDuty/AutoDuty.json` sets `DalamudApiLevel` "13".
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `2546f76a2d67a9d05c00694d078a4d5ef34d79c6` ("api 14", 2025-12-18), whose first parent is the base. It moves the SDK from `13.1.0` to `14.0.0` and `DalamudApiLevel` from "13" to "14".
- Submodule: `ECommons` pinned at `c01b0389acf87e8ff6eb0acdaaf3a01cc5736e27`, unmodified.
- Other remotes compared: none.
- Local commits on `api13`: none.

## Changes

None. The branch is the upstream base unchanged.

## Build and package

Build command: Not recorded.

Last verified build: Not recorded.

Deployed copy (manifest file dated 2026-08-06):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.0.

## Runtime verification

Confirmed in game: Not recorded.

Pending: plugin load in the Taiwan client.

## Rebase policy

The base is the first parent of the API 14 transition `2546f76`, so no newer upstream `master` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps `Dalamud.NET.Sdk/13.1.0` and `DalamudApiLevel` 13, and keep `ECommons` at the pinned commit unless the cherry-pick needs otherwise. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
