# MarshalTitan Sentinel Dalamud Catalog

This repository is the permanent public catalog for independently versioned Sentinel plugins.

[Native readability and Class Swap](docs/READABILITY.md) · [Shared HUD appearance and presets](docs/HUD_STUDIO.md) · [Production, appearance and release checks](docs/PRODUCTION_AND_APPEARANCE.md) · [Leves, leveling and Workshop setup](docs/LEVES_AND_WORKSHOP.md) · [Source audit and current packages](docs/SOURCE_AUDIT.md) · [Rebuild from a public tag](docs/REBUILD_PUBLIC.md) · [Public source and build policy](docs/PUBLIC_SOURCE.md) · [Release versions](RELEASE_PROCESS.md) · [Installer artwork](docs/OBSIDIAN_ICONS.md) · [Shared design](docs/NAVIGATION_POLISH.md) · [In-game checks](TEST_MATRIX.md)

Add this URL under **Dalamud Settings → Experimental → Custom Plugin Repositories**:

```text
https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json
```

Then open `/xlplugins`, search for the plugin, and choose **Install**. The URL, plugin
`InternalName` values, and existing plugin configurations do not change when the catalog is
reconciled.

## Navigation

Use [MappingTheRealm 2.0+ from Puni.sh](https://love.puni.sh/ment.json) for Sentinel movement. Update all installed movement plugins, keep Lifestream for specialized travel and open `/shub navigation` to test the current client. AutoDuty still needs a separate vnavmesh installation for its dungeon traversal. See the [migration guide, dependency table and in-game checklist](docs/MAPPING_THE_REALM.md).

## Sentinel Hub

Open `/shub` and select **Dashboard → Customize** in Obsidian. Add cards for any registered plugin, drag to reorder, choose sizes, and save layouts for different activities. Set up to twelve shortcuts per layout. Plugins keep their own settings and can operate without Hub. New releases must pass the [Hub compatibility checklist](RELEASE_PROCESS.md).

Update your installed Sentinel plugins in `/xlplugins`, then open `/shub liquid` to preview **Prism / Liquid Crystal**. Choose **Apply to All Plugins** → **Confirm** to replace individual overrides across all 23 plugins. Choose **Apply** to keep them. This preset works without Prism. If you enabled colour matching in `/sprism`, changing its window theme also updates the native palette.

Update Sentinel Prism, Hub, Profiles, HUD and Goals in `/xlplugins`. Open `/shub prism` for native styling and `/shub coverage` to inspect scan results. Manage profiles and backups in `/shub looks` and the small achievement tracker in `/shub tracker`. To move just the small achievement display, enable **Share pins with Sentinel HUD** in Goals → Tracking. In **HUD → General → Sentinel Goals**, turn on **Show achievement tracker**, select **Edit position**, drag the tracker, then lock it. Use `/shud unlock` and `/shud lock` for the full layout. The larger **Pinned goals** window has its own visibility switch. Custom labels require separate permission.

## Choose a companion

The catalog has 23 installable plugins. The fourteen companions below run independently. Install only the ones you want. Sentinel window themes and Prism's optional native game styling are separate settings.

| Plugin | Open | First step |
| --- | --- | --- |
| [Sentinel Prism](https://github.com/MarshalTitan/SentinelPrism) | `/sprism` | Native styling starts off. Try Liquid Crystal on one window. Use `/sprism off` to stop or `/sprism restore` to clear approval. |
| [Sentinel Roster](https://github.com/MarshalTitan/SentinelRoster) | `/sroster` | Check active characters, wealth and offline observations. |
| [Sentinel Workshop](https://github.com/MarshalTitan/SentinelWorkshop) | `/sworkshop` | Preview an order and check material reserves before starting. |
| [Sentinel Exchange](https://github.com/MarshalTitan/SentinelExchange) | `/sexchange` | Check balances and rewards, then review a purchase at an open shop. |
| [Sentinel Glamour](https://github.com/MarshalTitan/SentinelGlamour) | `/sglamour` | Review outfit progress and pin missing pieces. |
| [Sentinel Azure](https://github.com/MarshalTitan/SentinelAzure) | `/sazure` | Check missing Blue Mage spells and stages. Use `/sazure review` to inspect recorded attempts. |
| [Sentinel Atlas](https://github.com/MarshalTitan/SentinelAtlas) | `/satlas` | Explore a zone and pin a verified objective. |
| [Sentinel Spoils](https://github.com/MarshalTitan/SentinelSpoils) | `/sspoils` | Start a session. Record the map owner, confirm loot and check the split before copying a recap. |
| [Sentinel Farms](https://github.com/MarshalTitan/SentinelFarms) | `/sfarms` | Select the duty and arm the tracker. Review the run log and confirm loot. |
| [Sentinel Reset](https://github.com/MarshalTitan/SentinelReset) | `/sreset` | Check **History** for the activities counted this cycle. Pin tasks and open `/sreset overlay` for the floating tracker. |
| [Sentinel Rewind](https://github.com/MarshalTitan/SentinelRewind) | `/srewind` | After an incident, use `/srewind capture 5`. Review the last five minutes before exporting a ZIP. |
| [Sentinel Duo](https://github.com/MarshalTitan/SentinelDuo) | `/sduo` | Use `/sduo add` to exchange a private invite. Choose which information each friend can see. You can also use manual snapshots. |
| [Sentinel Goals](https://github.com/MarshalTitan/SentinelGoals) | `/sgoals` | Goals refreshes obtainable incomplete counters after login. Use `/shub sync` or **Achievements → Sync options** in Goals to check progress, pause or refresh. |
| [Sentinel Inventory](https://github.com/MarshalTitan/SentinelInventory) | `/sinventory` | Search for an item and check the location and observation time. Use **Supplies** to set minimum quantities. |

In `/shub`, choose **Dashboard → Customize** to add the new cards and Quick Launch shortcuts. Rewind captures stay local, Duo sharing starts off and Inventory offers read-only suggestions. Review [data and sharing limits](SENTINEL_ECOSYSTEM.md), [current versions](RELEASE_PROCESS.md) and the [two-player checklist](TEST_MATRIX.md).

## Source-of-truth architecture

Each installable plugin repository owns its authoritative `repo.json`, release ZIP, icon, version,
Dalamud API level, description, tags, and other plugin-specific metadata. The [registry](generator/plugins.json) identifies the authoritative repository and branch for each plugin. See [retired projects and installation safeguards](docs/RETIREMENTS.md).

Sentinel Scheduler builds and publishes its source, binary, icon and authoritative manifest on the
[`scheduler-releases` branch](https://github.com/MarshalTitan/Sentinel/tree/scheduler-releases).
The release tag identifies the editable project. Install **Sentinel Scheduler** in Dalamud and use `/sscheduler`
to track fishing windows and supervise Frontline and WahTools requests. Each request requires confirmation.

This central repository owns:

- the approved plugin list in [`generator/plugins.json`](generator/plugins.json);
- deterministic aggregation in registry order;
- metadata, version, icon, release-asset, ZIP, DLL, and embedded-manifest validation;
- downgrade protection and last-known-good fallback;
- the combined public `repo.json`.

`SentinelCore` is a shared development-library repository and is intentionally not registered as an
installable plugin.

The initial child-manifest and release-package reconciliation is recorded in
[`docs/MIGRATION_AUDIT.md`](docs/MIGRATION_AUDIT.md).

## Automatic reconciliation

The **Update Sentinel Catalog** workflow runs:

- hourly at minute 17;
- manually through `workflow_dispatch`;
- immediately after a normal plugin release through a `plugin-released` `repository_dispatch`
  notification.

The scheduled run is the authoritative self-healing safety net and the supported token-free publication path. An optional
child notification accelerates reconciliation; payload metadata is never trusted. The generator always fetches the actual child `repo.json` through the GitHub Contents API.

The workflow uses this repository's own `GITHUB_TOKEN` with `contents: write`. Normal plugin
releases no longer depend on a child repository successfully writing into this repository.

Publication uses the Contents API with the current `repo.json` blob SHA. If the catalog changes
during publication, the generator refetches and retries instead of overwriting concurrent work.
Workflow concurrency also prevents two central reconciliation runs from racing each other.

## Last-known-good and downgrade protection

For every registered `InternalName`, the generator fetches and validates the exact matching object
from the child manifest.

- If the child entry is valid and its release package is downloadable, it becomes the candidate.
- If a known child's manifest, icon, or release asset is temporarily unavailable or invalid, the
  current valid central entry is preserved and the workflow emits a warning.
- If the child advertises an older version than the current central entry, the generator preserves
  the central entry and reports the stale child manifest.
- If a new plugin has no last-known-good entry and cannot be validated, generation fails and no
  partial catalog is published.
- If the current catalog contains an entry absent from the registry, generation fails rather than
  silently removing it.

The full candidate is validated before a conditional, atomic `repo.json` update. A failed run leaves
the public catalog untouched.

## Child repository release contract

Every installable Sentinel plugin release should perform this sequence:

```text
build
→ test
→ publish the GitHub Release ZIP
→ verify the public ZIP and packaged manifest
→ update that plugin repository's own repo.json
→ optionally dispatch plugin-released to MarshalTitan/Sentinel
→ wait for central reconciliation
→ verify the public central repo.json contains the exact version and asset URLs
```

The child manifest must contain the authoritative object for each installable `InternalName` owned
by that repository. It no longer needs to directly edit `MarshalTitan/Sentinel/repo.json`.

The pinned [shared distribution action](.github/actions/distribute/action.yml) uses the child's normal
GITHUB_TOKEN only for its own manifest. DALAMUD_CATALOG_TOKEN is optional notification. Missing or rejected
notification falls back to hourly reconciliation; exact public verification always runs with a 90-minute bound.
A stale catalog fails visibly at the deadline. See [release process](RELEASE_PROCESS.md) for credential retirement,
recovery, immutable assets and the next-real-release validation gate.

## Manual recovery

The preferred manual recovery operation is **Actions → Update Sentinel Catalog → Run workflow**.
It performs a complete reconciliation of every registered plugin.

The legacy **Update Plugin Entry** workflow/script was retired in Phase 1. Correct the authoritative child
manifest and run full reconciliation instead of editing the combined catalog through a separate publisher.

## Adding a plugin

1. Publish the plugin's valid release ZIP.
2. Add or update the authoritative `repo.json` in the child repository.
3. Add one registry record for each new `InternalName` to `generator/plugins.json`.
4. Generate and validate the candidate catalog.
5. Merge after confirming no existing plugin is downgraded or removed.

Use the exact child branch containing `repo.json`. Do not add `SentinelCore` unless it intentionally
becomes an installable Dalamud plugin in the future.

## Intentionally retiring a plugin

Retirement must be deliberate. Remove the registry record and the corresponding central entry in
the same reviewed change, document the reason, and verify the remaining catalog. Simply deleting or
breaking a child manifest does not remove an existing plugin because last-known-good fallback keeps
it published.

## Local validation

Node.js 20 or newer is required.

```bash
npm test
node generator/generate-catalog.mjs --output candidate-repo.json --verify-assets
pwsh -File ./.github/scripts/Test-Catalog.ps1 -CatalogPath candidate-repo.json
diff -u repo.json candidate-repo.json
```

For a checked-out set of sibling repositories, `--source-root ..` reads those local child manifests
for pre-publication comparison. Production workflows always omit that option and use the GitHub
Contents API.

## Legacy SRankSentinel catalog URL

The older SRankSentinel-specific URL may remain enabled during migration, but the central URL above
is the permanent catalog. Users should not uninstall a plugin when changing repository URLs because
configuration continuity is tied to its unchanged `InternalName`.

## Supported projects and retirements

See the [22 public projects, source tags and tested installers](docs/SOURCE_AUDIT.md). SentinelCore remains a development library. See [project retirements](docs/RETIREMENTS.md) for withdrawn projects, direct-feed status, historical artifacts and repository archiving.
