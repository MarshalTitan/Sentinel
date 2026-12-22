# Public source and distribution audit

## 22 December 2026 · Dalamud API 15

The [single public catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json) carries the following changes since the 21 December baseline. Use [source pins](../generator/source-registry.json) for the reviewed commits and package digests.

| Project and release | Verification |
| --- | --- |
| [SentinelCore 0.9.1.0](https://github.com/MarshalTitan/SentinelCore/tree/v0.9.1.0) · [build](https://github.com/MarshalTitan/SentinelCore/actions/runs/51145593811) · [NuGet](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.9.1.0) | All three library DLLs matched in the [public audit and Windows rebuild](https://github.com/MarshalTitan/Sentinel/actions/runs/51147291787). The previous packages remain pinned for plugins which still depend on them. |
| [SentinelHub 0.19.1.0](https://github.com/MarshalTitan/SentinelHub/tree/v0.19.1.0) · [build](https://github.com/MarshalTitan/SentinelHub/actions/runs/51146721071) · [ZIP](https://github.com/MarshalTitan/SentinelHub/releases/download/v0.19.1.0/SentinelHub.zip) | The plugin DLL matched in the [public audit and Windows rebuild](https://github.com/MarshalTitan/Sentinel/actions/runs/51147291787). The bundled Hub directory includes the `/sprism` entry. |

These checks cover anonymous access, source identity, installer contents and rebuilt binaries. Native game behavior, performance, controller navigation and interaction with other UI modifications require supervised in-game verification.

## 21 December 2026 baseline

All 22 baseline plugins have public editable source, tagged builds and verified download URLs. Use the [existing catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json) in Dalamud Settings → Experimental → Custom Plugin Repositories. No additional link or GitHub login is needed. Plugin identities have not changed.

### Baseline builds

The commands are the reviewed settings or main window routes. The project column links to the public development branch. Each version links to its editable source tag. The build column links to release-commit CI. The [independent Windows rebuild](https://github.com/MarshalTitan/Sentinel/actions/runs/50952231532) tested the listed output byte for byte against each public download. A DLL match covers the primary managed plugin. Full ZIP matches include the packaged dependencies and resources as well. The [rebuild guide](REBUILD_PUBLIC.md) explains the inputs and limits.

| Plugin | Hub or Quick Launch | Public project and branch | Source version | Build | Identical output | Dalamud install and update |
| --- | --- | --- | --- | --- | --- | --- |
| SRankSentinel | `/sranksentinel` | [SRankSentinel · main](https://github.com/MarshalTitan/SRankSentinel/tree/main) | [0.8.3.0](https://github.com/MarshalTitan/SRankSentinel/tree/v0.8.3.0) | [Passed](https://github.com/MarshalTitan/SRankSentinel/actions/runs/50939853146) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SRankSentinel/releases/download/v0.8.3.0/SRankSentinel.zip) |
| ClassySentinel | `/classysentinel config` | [ClassySentinel · main](https://github.com/MarshalTitan/ClassySentinel/tree/main) | [0.8.8.0](https://github.com/MarshalTitan/ClassySentinel/tree/v0.8.8.0) | [Passed](https://github.com/MarshalTitan/ClassySentinel/actions/runs/50939111439) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/ClassySentinel/releases/download/v0.8.8.0/ClassySentinel.zip) |
| SentinelProfiles | `/sprofiles` | [SentinelProfiles · main](https://github.com/MarshalTitan/SentinelProfiles/tree/main) | [0.2.3.0](https://github.com/MarshalTitan/SentinelProfiles/tree/v0.2.3.0) | [Passed](https://github.com/MarshalTitan/SentinelProfiles/actions/runs/50940007934) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelProfiles/releases/download/v0.2.3.0/SentinelProfiles.zip) |
| SentinelRelay | `/srelay` | [SentinelRelay · release-0.5](https://github.com/MarshalTitan/SentinelRelay/tree/release-0.5) | [0.5.0.21](https://github.com/MarshalTitan/SentinelRelay/tree/v0.5.0.21) | [Passed](https://github.com/MarshalTitan/SentinelRelay/actions/runs/50940231901) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelRelay/releases/download/v0.5.0.21/SentinelRelay.zip) |
| SentinelHUD | `/shud` | [SentinelHUD · main](https://github.com/MarshalTitan/SentinelHUD/tree/main) | [0.8.11.0](https://github.com/MarshalTitan/SentinelHUD/tree/v0.8.11.0) | [Passed](https://github.com/MarshalTitan/SentinelHUD/actions/runs/50938920989) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelHUD/releases/download/v0.8.11.0/SentinelHUD.zip) |
| SentinelHub | `/shub` | [SentinelHub · main](https://github.com/MarshalTitan/SentinelHub/tree/main) | [0.19.0.3](https://github.com/MarshalTitan/SentinelHub/tree/v0.19.0.3) | [Passed](https://github.com/MarshalTitan/SentinelHub/actions/runs/50943325054) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelHub/releases/download/v0.19.0.3/SentinelHub.zip) |
| SentinelTrain | `/strain config` | [SentinelTrain-Releases · main](https://github.com/MarshalTitan/SentinelTrain-Releases/tree/main) | [0.1.0.25](https://github.com/MarshalTitan/SentinelTrain-Releases/tree/v0.1.0.25) | [Passed](https://github.com/MarshalTitan/SentinelTrain-Releases/actions/runs/50947874024) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelTrain-Releases/releases/download/v0.1.0.25/SentinelTrain.zip) |
| SentinelLeves | `/sentinelleves` | [SentinelLeves · main](https://github.com/MarshalTitan/SentinelLeves/tree/main) | [0.2.1.0](https://github.com/MarshalTitan/SentinelLeves/tree/v0.2.1.0) | [Passed](https://github.com/MarshalTitan/SentinelLeves/actions/runs/50949023990) | Full ZIP | [Public ZIP](https://github.com/MarshalTitan/SentinelLeves/releases/download/v0.2.1.0/SentinelLeves.zip) |
| SentinelScheduler | `/sscheduler` | [Sentinel · scheduler-releases](https://github.com/MarshalTitan/Sentinel/tree/scheduler-releases) | [0.1.2.2](https://github.com/MarshalTitan/Sentinel/tree/v0.1.2.2) | [Passed](https://github.com/MarshalTitan/Sentinel/actions/runs/50947902555) | Full ZIP | [Public ZIP](https://github.com/MarshalTitan/Sentinel/releases/download/v0.1.2.2/SentinelScheduler.zip) |
| SentinelRewind | `/srewind` | [SentinelRewind · main](https://github.com/MarshalTitan/SentinelRewind/tree/main) | [0.4.0.3](https://github.com/MarshalTitan/SentinelRewind/tree/v0.4.0.3) | [Passed](https://github.com/MarshalTitan/SentinelRewind/actions/runs/50943082491) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelRewind/releases/download/v0.4.0.3/SentinelRewind.zip) |
| SentinelDuo | `/sduo` | [SentinelDuo · main](https://github.com/MarshalTitan/SentinelDuo/tree/main) | [0.4.0.1](https://github.com/MarshalTitan/SentinelDuo/tree/v0.4.0.1) | [Passed](https://github.com/MarshalTitan/SentinelDuo/actions/runs/50940744218) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelDuo/releases/download/v0.4.0.1/SentinelDuo.zip) |
| SentinelGoals | `/sgoals` | [SentinelGoals · main](https://github.com/MarshalTitan/SentinelGoals/tree/main) | [0.2.2.2](https://github.com/MarshalTitan/SentinelGoals/tree/v0.2.2.2) | [Passed](https://github.com/MarshalTitan/SentinelGoals/actions/runs/50942534940) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelGoals/releases/download/v0.2.2.2/SentinelGoals.zip) |
| SentinelInventory | `/sinventory` | [SentinelInventory · main](https://github.com/MarshalTitan/SentinelInventory/tree/main) | [0.2.0.0](https://github.com/MarshalTitan/SentinelInventory/tree/v0.2.0.0) | [Passed](https://github.com/MarshalTitan/SentinelInventory/actions/runs/50938986981) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelInventory/releases/download/v0.2.0.0/SentinelInventory.zip) |
| SentinelSpoils | `/sspoils` | [SentinelSpoils · main](https://github.com/MarshalTitan/SentinelSpoils/tree/main) | [0.2.0.1](https://github.com/MarshalTitan/SentinelSpoils/tree/v0.2.0.1) | [Passed](https://github.com/MarshalTitan/SentinelSpoils/actions/runs/50940913904) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelSpoils/releases/download/v0.2.0.1/SentinelSpoils.zip) |
| SentinelFarms | `/sfarms` | [SentinelFarms · main](https://github.com/MarshalTitan/SentinelFarms/tree/main) | [0.2.0.1](https://github.com/MarshalTitan/SentinelFarms/tree/v0.2.0.1) | [Passed](https://github.com/MarshalTitan/SentinelFarms/actions/runs/50940823624) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelFarms/releases/download/v0.2.0.1/SentinelFarms.zip) |
| SentinelReset | `/sreset` | [SentinelReset · main](https://github.com/MarshalTitan/SentinelReset/tree/main) | [0.2.1.1](https://github.com/MarshalTitan/SentinelReset/tree/v0.2.1.1) | [Passed](https://github.com/MarshalTitan/SentinelReset/actions/runs/50940039333) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelReset/releases/download/v0.2.1.1/SentinelReset.zip) |
| SentinelRoster | `/sroster` | [SentinelRoster · main](https://github.com/MarshalTitan/SentinelRoster/tree/main) | [0.2.0.1](https://github.com/MarshalTitan/SentinelRoster/tree/v0.2.0.1) | [Passed](https://github.com/MarshalTitan/SentinelRoster/actions/runs/50940995989) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelRoster/releases/download/v0.2.0.1/SentinelRoster.zip) |
| SentinelGlamour | `/sglamour` | [SentinelGlamour · main](https://github.com/MarshalTitan/SentinelGlamour/tree/main) | [0.2.0.0](https://github.com/MarshalTitan/SentinelGlamour/tree/v0.2.0.0) | [Passed](https://github.com/MarshalTitan/SentinelGlamour/actions/runs/50940161638) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelGlamour/releases/download/v0.2.0.0/SentinelGlamour.zip) |
| SentinelAtlas | `/satlas` | [SentinelAtlas · main](https://github.com/MarshalTitan/SentinelAtlas/tree/main) | [0.1.1.1](https://github.com/MarshalTitan/SentinelAtlas/tree/v0.1.1.1) | [Passed](https://github.com/MarshalTitan/SentinelAtlas/actions/runs/50941025800) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelAtlas/releases/download/v0.1.1.1/SentinelAtlas.zip) |
| SentinelExchange | `/sexchange` | [SentinelExchange · main](https://github.com/MarshalTitan/SentinelExchange/tree/main) | [0.2.0.0](https://github.com/MarshalTitan/SentinelExchange/tree/v0.2.0.0) | [Passed](https://github.com/MarshalTitan/SentinelExchange/actions/runs/50939354939) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelExchange/releases/download/v0.2.0.0/SentinelExchange.zip) |
| SentinelWorkshop | `/sworkshop` | [SentinelWorkshop · main](https://github.com/MarshalTitan/SentinelWorkshop/tree/main) | [0.2.0.1](https://github.com/MarshalTitan/SentinelWorkshop/tree/v0.2.0.1) | [Passed](https://github.com/MarshalTitan/SentinelWorkshop/actions/runs/50951839223) | Full ZIP | [Public ZIP](https://github.com/MarshalTitan/SentinelWorkshop/releases/download/v0.2.0.1/SentinelWorkshop.zip) |
| SentinelAzure | `/sazure` | [SentinelAzure · main](https://github.com/MarshalTitan/SentinelAzure/tree/main) | [0.2.0.0](https://github.com/MarshalTitan/SentinelAzure/tree/v0.2.0.0) | [Passed](https://github.com/MarshalTitan/SentinelAzure/actions/runs/50938912822) | Plugin DLL | [Public ZIP](https://github.com/MarshalTitan/SentinelAzure/releases/download/v0.2.0.0/SentinelAzure.zip) |

| Shared repository | Visibility and source | Build | Distribution |
| --- | --- | --- | --- |
| [SentinelCore](https://github.com/MarshalTitan/SentinelCore) | Public [0.9.0.0](https://github.com/MarshalTitan/SentinelCore/tree/v0.9.0.0) | [Passed](https://github.com/MarshalTitan/SentinelCore/actions/runs/50938484465), all three rebuilt libraries matched | [NuGet packages](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.9.0.0) bundled by consumers |
| [Sentinel](https://github.com/MarshalTitan/Sentinel) | Public main branch with catalog generator and tests | [Catalog validation](https://github.com/MarshalTitan/Sentinel/actions/workflows/validate.yml) | Single feed and separate Scheduler development branch |

Relay uses its stable release-0.5 branch for the published package. Train uses SentinelTrain-Releases. The Scheduler branch publishes its own version and package within Sentinel. All other installable projects use their matching repository names.

## Evidence and limits

The [catalog check](https://github.com/MarshalTitan/Sentinel/actions/runs/50952336843) generated 22 entries without fallback and compared them with the checked-in catalog. The catalog suite passed 58 automated tests. The independent [rebuild preparation checks](https://github.com/MarshalTitan/Sentinel/actions/runs/50952231524) passed nine tests. Windows and Linux distribution checks use public links without notification credentials. The [public source check](https://github.com/MarshalTitan/Sentinel/actions/runs/50952336769) fetched all 22 tags and packages without authentication, checked project versions, tests, declared dependencies, icons, manifests, DLLs and source revisions, and checked three public SentinelCore packages by SHA-256 and SHA-512. A separate comparison found all 22 child manifests identical to their catalog entries. Each plugin has one visible entry and the same public URL for installation, update and testing. These were download and structural checks. A game client did not install or load the plugins.

[Source and package pins](../generator/source-registry.json) record the complete commit and release digest. The [release policy](PUBLIC_SOURCE.md) applies to new and changed candidates. The publisher keeps the previous working entry when a proposed update fails validation. It rejects a new plugin with no valid candidate. All 22 baseline tags contain editable projects. No old packaging-only tag can be promoted. The [weekly audit](../.github/workflows/public-source.yml) checks even unchanged entries. The [manual rebuild](../.github/workflows/rebuild-public.yml) does not publish anything.

The separate [planning release record](INTELLIGENT_PLANNING.md) lists the preceding changes, Hub controls, automated test coverage, remaining feature gaps and supervised game checks per plugin. The four updates below supersede their rows in that record. Other plugin versions are unchanged in this recovery pass.

## What changed

### Sentinel Leves · 0.2.0.0 → 0.2.1.0

The 0.2.0.0 tag preserved the installer but lacked the editable worldwide and host projects. The search covered the accessible working files, prior archives, retained artifacts, 31 historical commits, 15 branches and 14 release tags. No matching pair of source projects was found. The [recovered baseline](https://github.com/MarshalTitan/SentinelLeves/commit/95bfef42a00d07a3e386545fa4cf57c825fc5c39) was reconstructed from the released SentinelLeves.dll and SentinelLeves.World.dll with ILSpy. Both projects now build from source. The old release is a comparison fixture. Original comments, formatting and local names cannot be guaranteed. No ExMachina files are needed.

The [baseline comparison](https://github.com/MarshalTitan/SentinelLeves/actions/runs/50947420885) preceded the replacement and checked 300 API contracts and 2,825 observations, including 239 simulated ticks across ten workflows. Tests cover configuration persistence, allowance limits, targeting, job checks and navigation decisions. The [release workflow](https://github.com/MarshalTitan/SentinelLeves/actions/runs/50949023990) ran the comparison and 512 additional efficiency and assistance checks and required identical ZIPs from two Windows jobs.

Use `/sentinelleves` → **Run → Efficiency** for XP and gil per allowance or minute, two-route comparisons, allowance forecasts, job and achievement ranking, receipt history and material prices. Estimates require observations or entered values. Net gil excludes unknown bonuses and travel. Hub can inspect proposed work and use existing controls. Optional nearby combat help on supported partial routes starts disabled. Local Northern Thanalan batches remain available.

[Worldwide coverage](https://github.com/MarshalTitan/SentinelLeves/blob/v0.2.1.0/coverage.csv) includes 1,757 entries. Of those, 1,461 are implemented and await supervised testing and 296 remain partial, including all 180 large-scale entries. A recorded reward alone does not verify an unattended route.

### Sentinel Scheduler · 0.1.2.1 → 0.1.2.2

The [prior-source comparison](https://github.com/MarshalTitan/Sentinel/actions/runs/50947632512) matched the 560 scheduling and 322 plugin methods in the previous release. The [new release](https://github.com/MarshalTitan/Sentinel/actions/runs/50947902555) passed 142 scheduling checks and simulated startup and disposal. Its workflow compared two builds. The seven-day calendar projects daily and weekly entries, respects reserved fishing windows and warns about overruns while leaving active duties alone.

### Sentinel Train · 0.1.0.24 → 0.1.0.25

The [release workflow](https://github.com/MarshalTitan/SentinelTrain-Releases/actions/runs/50947874024) passed 329 xUnit tests plus instance, landing and relay checks. It built the source archive and installation package together and checked public downloads. **History → Hunting performance** compares observed travel between comparable start and end areas. It requires three credited samples per method and excludes incomplete journeys. These estimates do not change conductor following, teleport decisions, tagging or recovery.

### Sentinel Workshop · 0.2.0.0 → 0.2.0.1

The first repeat build had matching method bodies but a different native worker digest. The new [build and test workflow](https://github.com/MarshalTitan/SentinelWorkshop/actions/runs/50951839223) pins the SDK and Dalamud input, stabilizes the Rust solver build and normalizes ZIP metadata. Two separate Windows builds must agree byte for byte before publication. Workshop still checks the bundled worker before running it. No crafting rotation, order, saved preference or gameplay control changed.

## Private history and continuity

The inventory covered 25 Sentinel repositories. The 23 public repositories include the central catalog and Core. Scheduler shares the catalog repository on its own branch. Two superseded histories remain private. They are outside the active build and distribution paths.

| Legacy repository | Visibility | Source status | Build and distribution |
| --- | --- | --- | --- |
| SentinelTrain | Private | Older development history retained | Use the public SentinelTrain-Releases project above |
| SentinelScheduler | Private | Original development history retained | Use the public scheduler-releases branch above |

Review covered the reachable private history, branch and pull request heads, project files, configuration, documentation, retained logs and artifacts. For Train, the review covered 22 branches, 12 tags, 15 pull request heads and 256 commits. For Scheduler it covered five branches, one pull request head, 20 commits and 14 retained artifacts. Historical contributor details, machine-specific information and uncertain redistribution rights for older material made exposing the complete histories inappropriate. The public projects retain the required attribution and licenses. No private archive, account data or raw historical log is needed for a public build.

Historical inventory also found C# projects, workflows and attached assets across 404 tagged releases of the 19 plugins outside Leves, Scheduler and Train and Core. The rebuild results cover the current versions only. Old tags were not moved. Expired artifacts, inaccessible sessions and deleted working directories cannot be audited from this workspace.

## Supervised verification

1. In a test client, use the existing catalog to update. Confirm installed versions, previous settings, per-character history, friends and themes after reloading. Check dashboard cards and Quick Launch with Hub enabled, then standalone operation without it.
2. Preview the Leves queue and allowance reserve. Check a single low-cost route, receipt, cost and timer. Test Northern Thanalan separately. Keep partial routes supervised and check manual takeover before enabling a batch.
3. Review a projected Scheduler occurrence across a reset and an active duty. Check Train comparisons on real credited journeys and compare the corresponding local Rewind record.
4. Repeat with optional dependencies unavailable. Check multiple clients, native menus, combat, navigation and frame pacing in game. No unattended route, multiplayer behavior or visual result has been certified here.
