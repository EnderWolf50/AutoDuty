# AutoDuty Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/erdelf/AutoDuty> (remote `upstream`, default branch `master`). The fork is remote `origin`.
- Base: `29894a790996d8b04149dd37e5550ea3f942c985` ("Merge pull request #101 from Erisen8974/dev", committed 2025-12-15). No tag. At this commit `AutoDuty/AutoDuty.csproj` uses `Dalamud.NET.Sdk/13.1.0` and `Version` 0.0.0.0; `AutoDuty/AutoDuty.json` sets `DalamudApiLevel` "13".
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `2546f76a2d67a9d05c00694d078a4d5ef34d79c6` ("api 14", 2025-12-18), whose first parent is the base. It moves the SDK from `13.1.0` to `14.0.0` and `DalamudApiLevel` from "13" to "14".
- Submodule: `ECommons` pinned at `c01b0389acf87e8ff6eb0acdaaf3a01cc5736e27`, unmodified.
- Other remotes compared: none.
- Local commits on `api13`: none.

## Changes

- Localize Build condition and coordinate fields, job filters, multibox transport options and log levels through the `tw` catalog. Read job names from the client’s `ClassJob` sheet and keep a stable ID for each flag. Use the same localized title and stable ImGui ID to open and draw the Create Issue dialog.
- Enum option names: added `AutoDuty/Data/EnumNames.cs`, which gives each enum value drawn in the interface a `Loc.T` literal and returns exactly `ToCustomString()` outside `tw`; selectables and the positional button use `EnumNames.Label` (`zh###English` under `tw`, English unchanged otherwise). Used at the draw sites only: Config's rotation plugin, Wrath and RSR targeting, positional, loot method, retire location, gear source, desynth categories, summoning bell and loop-termination options; Main's duty mode combo and each playlist entry's duty mode; Build's tag combo; Paths' job and role labels; the overlay stage text. Saved, compared and command values stay English. Left English: `AutoDutyMode` (Looping, Playlist), plugin names (BossMod, RotationSolverReborn, WrathCombo, AutoDuty, Pandora, Gearsetter, Stylist), the `W2W` tag, the leveling-mode `Group`/`Solo` (matching the help text's GROUP/SOLO) and the multibox job abbreviations, which the Taiwan client also writes in Latin letters.
- Traditional Chinese kept-English decisions (2026-12-01): replaced `BossMod AutoRotation` (`bm AutoRotation`) with `BossMod 自動循環` (`bm 自動循環`) in `AutoDuty/AutoDuty.json` and `AutoDuty/Localization/zh-TW.json`.

- Build condition fields, the multibox checkbox, the Create Issue button and popup, and the condition, property, location, transport and log-level option names use `Loc.Label`, so English labels and IDs are upstream's again (`itemId`, `MultiBox`, `Create Issue`, ...) and `tw` IDs stay the English. Job filter checkboxes use upstream's `Dark Knight`-style label in English and `name###Dark_Knight` only under `tw`.

- Traditional Chinese (Taiwan) interface localization: added `AutoDuty/Loc.cs` and `AutoDuty/Localization/zh-TW.json` (561 catalog entries, embedded in `AutoDuty.csproj`), recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped the player-facing strings (windows, tabs, tooltips, popups, the overlay action text, `/autoduty` help) with `Loc.T`/`Loc.F`. `Loc.Init` runs first in the `AutoDuty` constructor and `Loc.Dispose` in `Dispose`; Chinese shows only while Dalamud's `UiLanguage` is `tw`. Strings that flow through a field are translated where they are shown: command descriptions in the `HelpMessage`, helper `DisplayName`s in `ActiveHelperBase`, the `ActionsList` argument hints and descriptions in `BuildTab`, `_addActionButton`, and the main window tab names (label `Loc.T(name)###name`, so the tab ID stays the English name). Path step names, command keywords, path JSON values and profile names stay English. Hard-coded: `Description` in `AutoDuty/AutoDuty.json`; `Punchline` is the plugin name and stays.
- Duty mode in the queue text (2026-12-01): `Helpers/QueueHelper.cs` passes `Data.EnumNames.Of(_dutyMode)` instead of the `DutyMode` value to 「Queueing {0}: {1}」 (the overlay action text and the helper's display name), so `tw` shows 「正在申請劇情輔助器：…」 rather than 「正在申請Support：…」; `EnumNames.Of` returns the enum's English name outside `tw`. The log line and `_dutyMode` itself stay English. No new catalog keys.
- Path files from a fixed upstream commit (2026-12-30, our own fix): `Updater/Patcher.cs` and `Updater/GitHubHelper.cs` downloaded path files from upstream's `master` at every start, and `master` has moved past this build. Upstream renamed the condition types from `AutoDuty.Data.Classes+PathActionCondition...` to `AutoDuty.Data.PathActionCondition...` in `d8023cb1` (2026-05-01), so those files failed to parse. Files with the action `SelectJournalResult` (from `f484a62b`, 2026-02-19) or `KillInRange` (from `8bea540a`, 2026-02-21), or with `ConditionsWhile`/`ConditionsUntil`, parsed but those parts were ignored. `GitHubHelper.PATHS_URL` now names `518ab5b8cb2a39682b1473e9969b002743bb90e0` (2026-02-14), the last `master` commit whose files use only actions and conditions this build has and match its own `md5s.json`. The next start replaces every file of that list that differs, except those marked 「Do not overwrite on update」. Path fixes upstream made after that commit are left out. Path files that exist only in later commits stay on disk, since the updater cannot tell them from the player's own.
- Duties without a readable path (2026-12-30, our own fix; upstream `master` still has the unguarded `this.Paths[0]`): a path file that fails to parse is removed from its duty, and a duty left with none threw `ArgumentOutOfRangeException` in `ContentPathContainer.SelectPath` while the main window drew. `SelectPath` now reads the duty's files first and returns null with index -1 when none is left; `PlaylistEntry` keeps its duty instead of taking one without a path, and its mode switch skips such duties; `ContentHelper.CanRun` returns false for them.
- 「Do not overwrite on update」 without a selected path (2026-12-30, our own fix; upstream `master` still behaves the old way): the checkbox applies to the path selected in the list, and with none selected it accepted the click and reset itself. `PathsTab` now disables it until a path is selected and clears it when the selection goes away.

## Build and package

Build command, run from the repository root:

```bash
dotnet restore AutoDuty/AutoDuty.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build AutoDuty/AutoDuty.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo -p:Version=0.0.0.278 -p:AssemblyVersion=0.0.0.278 -p:FileVersion=0.0.0.278
```

Last verified build: 2026-11-29, commit `4aaeff3be`, through `scripts/build_plugins.py` in the home repo:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.278 in the DLL, upstream's release tag `0.0.0.278`, whose tree differs from the base only in one line of `AutoDuty/Resources/md5s.json`; upstream's CI passes the tag as `AssemblyVersion`. The published manifest says 0.0.0.27801 (Taiwan patch 1; see the home repo's `AGENTS.md`, Registry).
- Package: `.local/packages/AutoDuty/latest.zip` in the home repo, the build's `AutoDuty/bin/Release/AutoDuty/latest.zip` with that manifest version.
- `latest.zip` SHA-256: `fc6a2cbdfb84579bbf079f189a1d446511a1ca74dc1213be06c21f8a023d1e8f`.

Earlier deployed copy (manifest file dated 2026-08-06; not redeployed on 2026-11-27):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.0.

## Runtime verification

Pending (interface gaps): with Dalamud language `tw`, check Build's condition and coordinate labels, job filters in Build, Paths and Config, Config's multibox and transport options, and Logs' severity filter and Create Issue dialog. Switch to English and check the same controls.

Pending (enum option names): with Dalamud language `tw`, open Config and check that the rotation plugin, Wrath/RSR targeting, positional, loot method, retire location (旅店, 公寓, 個人房屋, 公會房屋, 軍隊軍營), gear source, desynth categories, summoning bell and loop-termination options show Chinese and that choosing one still saves it; on Main check the duty mode combo and a playlist entry's duty mode, on Build the tag combo, on Paths the job labels, and the overlay stage text while a path runs. Switch to English and check the same options read as before.

Pending (kept-English decisions): with Dalamud language `tw`, check that the plugin installer Description, Main tab warning, and Config rotation hints show `BossMod 自動循環` / `bm 自動循環`, and revert to English under English.

Confirmed in game: Not recorded.

Pending: plugin load in the Taiwan client.

Pending (path files): after a restart the log shows `Succesfully downloaded:` lines and `Patching Complete`, and a second restart downloads few or none. Open the Paths tab: `is not a valid duty path` appears only for files outside the fixed commit's list or marked 「Do not overwrite on update」. That checkbox is greyed out until a path is selected in the list, then can be ticked and unticked. On Main, select (1038) Copperbell Mines, add a playlist entry and switch its duty mode: no `ArgumentOutOfRangeException` in the log.

Pending, localization: with Dalamud language `tw`, open `/autoduty` and check the Main, Build, Paths, Config, Info and Logs tabs, the overlay action text while a helper runs, and `/xlhelp` for `/autoduty` show Traditional Chinese; then switch Dalamud to English and check they revert to English (the `/autoduty` help text keeps the language it had at load).

Pending (duty mode in the queue text): with `tw`, queue a duty from the Main tab in Support, Trust or Regular mode and check the overlay reads 「正在申請劇情輔助器：<duty>」 (親信戰友, 一般); in English it reads `Queueing Support: <duty>` as before.

## Rebase policy

The base is the first parent of the API 14 transition `2546f76`, so no newer upstream `master` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps `Dalamud.NET.Sdk/13.1.0` and `DalamudApiLevel` 13, and keep `ECommons` at the pinned commit unless the cherry-pick needs otherwise. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
