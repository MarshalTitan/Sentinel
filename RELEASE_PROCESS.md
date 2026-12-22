# Release Process

Every release must meet the [public source and build policy](docs/PUBLIC_SOURCE.md). The catalog checks new releases against their public source tags before promotion.

Use the [current build and distribution audit](docs/SOURCE_AUDIT.md) for public branches, tagged projects, verified installers and superseding versions. The [planning and control rollout](docs/INTELLIGENT_PLANNING.md) records earlier features, Hub controls, migration tests and remaining limitations. The original [package inventory](generator/planning-release.json) preserves the hashes and sizes checked at that rollout.

## Rebuild and release requirements

Every release must preserve its source in a public GitHub project. A private archive, local working copy or compiled installer cannot be the only copy. Keep prior tags and downloads immutable. Protect private historical identities and restricted assets when preparing new public histories.

- [ ] Confirm the public project includes its full implementation, solution or build entry point, dependency pins and notices, tests and build instructions.
- [ ] Build the exact tagged sources on clean runners. Run the project tests, validate all installer dependencies and confirm both the source revision and the public ZIP digest. Require two equivalent builds and record which files matched byte for byte.
- [ ] Use the [public source workflow](.github/workflows/public-source.yml) to check that every tag and installer can be fetched anonymously. Review any failures before promotion.
- [ ] When updating the reviewed baseline, update [rebuild inputs](release/pinned-inputs.json) and [source registry](generator/source-registry.json) together. Extend the [manual rebuild](.github/workflows/rebuild-public.yml) and its tests for new build procedures. Check all affected entries from the public feed.

## Permanent Hub compatibility checklist

Every existing or new plugin must pass this checklist before release is complete. A GitHub tag alone is insufficient. Keep evidence with the exact source and Windows validation run. Document supervised checks separately from automated results.

- [ ] Register the identity, display labels, icon, safe settings command, live summary and supported integrations in [SentinelCore](https://github.com/MarshalTitan/SentinelCore/blob/main/src/SentinelCore/Ipc/HubCatalog.json). Follow the [interface contract](ARCHITECTURE.md). Add a new host through `SentinelHost`. Publish and verify the shared packages first. Pin them in Hub and the consumer.
- [ ] Update the [reviewed directory](generator/hub-registrations.json) from that release. Test the exact identity, advertised capabilities, settings-only route and Profiles support. Every integration ID must resolve to a monitored peer or dependency. Publish Hub support before calling the ecosystem release complete.
- [ ] Exercise the actual Hub card and Quick Launch shortcut, direct settings, plugin states and permission controls. Verify meaningful fresh data and an unavailable state when disconnected. Test all layouts, drag, resize, Preview, Cancel, Save, update migration and restart. Check the [test matrix](TEST_MATRIX.md).
- [ ] Verify independent installation, no Hub or optional providers, unload and re-enable, missing or malformed IPC, mismatched versions, restricted installation, opt-out and character change. Do not start automation or modify a setting on discovery. Require explicit consent for shared data or spending. Check that no personal data appears in public artifacts.
- [ ] Run the owning repository's Windows build and tests. Compare the downloaded release against the approved installer, icon, manifest, API version and bundled Core. Register public ownership in `release/distribution.mjs`, the source in `generator/plugins.json` and the icon in `generator/obsidian-icons.json`.
- [ ] Run `npm test`, `node generator/generate-catalog.mjs --verify-assets --output candidate.json` and the public distribution smoke tests on Windows and Linux. Require exact child and catalog agreement, zero fallback warnings and matching install, update and testing links. Confirm the live feed after propagation. Keep published assets immutable.

The gate checks the Core directory inside the Hub ZIP, new host and command markers, declared Profiles compatibility and catalog membership. A new identity cannot claim an original compatibility adapter. Static checks complement the native dispatch and settings tests. A failed check keeps the release incomplete.

## Ecosystem expansion, 21 December 2026

The [release report](docs/ECOSYSTEM_EXPANSION.md) lists the 15 updated plugins, Core 0.8.1.1, package fingerprints, setup, automated checks and remaining in-game verification. The [worldwide levequest matrix](https://github.com/MarshalTitan/SentinelLeves/blob/main/coverage.csv) distinguishes partial support from implemented routes awaiting live testing.

## Appearance rollout on 21 December 2026

[Core 0.8.0.1](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.8.0.1) supplies the shared theme engine and retains the existing Hub directory. The previous column lists each plugin version before this rollout. Check the [package hashes](https://github.com/MarshalTitan/SentinelCore/releases/download/v0.8.0.1/package-hashes.json), [appearance guide](https://github.com/MarshalTitan/SentinelCore/blob/main/docs/APPEARANCE.md) and [theme gallery](https://github.com/MarshalTitan/SentinelCore/tree/main/docs/themes).

| Internal name | Release | Previous | Scope |
| --- | --- | --- | --- |
| SRankSentinel | [0.8.2.3](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.8.2.3) | 0.8.2.2 | Hunt pages and artwork |
| ClassySentinel | [0.8.7.3](https://github.com/MarshalTitan/ClassySentinel/releases/tag/v0.8.7.3) | 0.8.7.2 | Shared appearance and local preferences |
| SentinelProfiles | [0.2.2.3](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.2.3) | 0.2.2.2 | Appearance snapshots for profiles and characters |
| SentinelRelay | [0.5.0.20](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.20) | 0.5.0.19 | Shared appearance and local preferences |
| SentinelHUD | [0.8.10.6](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.10.6) | 0.8.10.5 | Shared appearance and local preferences |
| SentinelHub | [0.17.0.3](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.17.0.3) | 0.17.0.2 | Theme Manager, previews and plugin overrides |
| SentinelTrain | [0.1.0.22](https://github.com/MarshalTitan/SentinelTrain-Releases/releases/tag/v0.1.0.22) | 0.1.0.21 | Shared theme and local Train looks |
| SentinelLeves | [0.1.1.8](https://github.com/MarshalTitan/SentinelLeves/releases/tag/v0.1.1.8) | 0.1.1.7 | Shared palette on the existing Leves layout |
| SentinelScheduler | [0.1.1.6](https://github.com/MarshalTitan/Sentinel/releases/tag/v0.1.1.6) | 0.1.1.5 | Shared appearance and local preferences |
| SentinelRewind | [0.2.0.1](https://github.com/MarshalTitan/SentinelRewind/releases/tag/v0.2.0.1) | 0.2.0.0 | Capture pages and timeline |
| SentinelDuo | [0.2.0.3](https://github.com/MarshalTitan/SentinelDuo/releases/tag/v0.2.0.3) | 0.2.0.2 | Shared appearance and local preferences |
| SentinelGoals | [0.2.0.3](https://github.com/MarshalTitan/SentinelGoals/releases/tag/v0.2.0.3) | 0.2.0.2 | Cards and floating tracker |
| SentinelInventory | [0.1.0.2](https://github.com/MarshalTitan/SentinelInventory/releases/tag/v0.1.0.2) | 0.1.0.1 | Shared appearance and local preferences |
| SentinelSpoils | [0.1.0.1](https://github.com/MarshalTitan/SentinelSpoils/releases/tag/v0.1.0.1) | 0.1.0.0 | Shared appearance and local preferences |
| SentinelFarms | [0.1.0.2](https://github.com/MarshalTitan/SentinelFarms/releases/tag/v0.1.0.2) | 0.1.0.1 | Shared appearance and local preferences |
| SentinelReset | [0.2.0.2](https://github.com/MarshalTitan/SentinelReset/releases/tag/v0.2.0.2) | 0.2.0.1 | Shared appearance and local preferences |
| SentinelRoster | [0.1.0.1](https://github.com/MarshalTitan/SentinelRoster/releases/tag/v0.1.0.1) | 0.1.0.0 | Shared appearance and local preferences |
| SentinelGlamour | [0.1.0.3](https://github.com/MarshalTitan/SentinelGlamour/releases/tag/v0.1.0.3) | 0.1.0.2 | Shared appearance and local preferences |
| SentinelAtlas | [0.1.0.1](https://github.com/MarshalTitan/SentinelAtlas/releases/tag/v0.1.0.1) | 0.1.0.0 | Shared appearance and local preferences |
| SentinelExchange | [0.1.0.2](https://github.com/MarshalTitan/SentinelExchange/releases/tag/v0.1.0.2) | 0.1.0.1 | Shared appearance and local preferences |
| SentinelWorkshop | [0.1.0.8](https://github.com/MarshalTitan/SentinelWorkshop/releases/tag/v0.1.0.8) | 0.1.0.7 | Shared appearance and local preferences |
| SentinelAzure | [0.1.0.6](https://github.com/MarshalTitan/SentinelAzure/releases/tag/v0.1.0.6) | 0.1.0.5 | Shared appearance and local preferences |

The [Duo relay deployment](https://github.com/MarshalTitan/SentinelDuo/tree/relay-live/relay) follows the dedicated relay-live branch. The plugin follows main. Keep the protocol compatible while clients update. Verify the health endpoint and run the two-peer test before changing the default endpoint. The [two-player acceptance checks](TEST_MATRIX.md) cover the remaining game-client behavior.

Apply the [Obsidian installer standard](docs/OBSIDIAN_ICONS.md) to every release.

### Publication and recovery checks

1. Verify the Core packages against the published manifest, restore locked dependencies, then build and test the plugin. Compare bundled Core DLLs to the packages pinned for that release. Retained plugins can use an earlier Core.
2. For the twelve companion repositories, the main-branch commit marker `[publish-live]` allows publication after validation. Check the production archive for API 15, the exact internal name and version, required assemblies, icon and approved assets. Keep demo data and test harnesses out. Compare the public ZIP with the tested artifact before advertising the release.
3. For a first release, publish the child manifest and validate its links before adding the child to [the registry](generator/plugins.json). The [publisher allowlist](https://github.com/MarshalTitan/Sentinel/commit/2da663c76e0b78058d3897c9f9a2dbee737d77b5) authorizes the seven utilities separately. It does not add them to Dalamud.
4. Reconcile the full catalog. Verify one entry per supported plugin, exact child versions and install/update links, and unchanged metadata for retained releases. Verify Train against `SentinelTrain-Releases` and Scheduler against `MarshalTitan/Sentinel` on `scheduler-releases`.
5. For a broken optional integration, disable the affected card, shared reading or overlay while isolating the issue. For a binary defect, publish a corrected higher version from the last sound behavior. Preserve existing tags, archives, configuration and downgrade protection.

Use the [two-player acceptance checklist](TEST_MATRIX.md) after updating through Dalamud. The earlier entries below preserve the release history.

## Spoils, Farms and Reset first releases, 18 December 2026

[SentinelCore 0.6.0.1](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.6.0.1) supplies the local signal contract and shared companion window. The [published hash manifest](https://github.com/MarshalTitan/SentinelCore/releases/download/v0.6.0.1/package-hashes.json) identifies [commit aa896d6f](https://github.com/MarshalTitan/SentinelCore/commit/aa896d6f9c7f5e16815eff80f18f1d06d3a22371). Core remains a build dependency. The public Dalamud catalog contains 16 independently versioned plugins.

| Internal name | Release | Previous | Scope |
| --- | --- | --- | --- |
| SRankSentinel | [0.8.2.1](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.8.2.1) | 0.8.2.0 | Obsidian installer artwork |
| ClassySentinel | [0.8.7.1](https://github.com/MarshalTitan/ClassySentinel/releases/tag/v0.8.7.1) | 0.8.7.0 | Obsidian installer artwork |
| SentinelProfiles | [0.2.2.1](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.2.1) | 0.2.2.0 | Obsidian installer artwork |
| SentinelRelay | [0.5.0.18](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.18) | 0.5.0.17 | Obsidian installer artwork |
| SentinelHUD | [0.8.10.2](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.10.2) | 0.8.10.1 | Obsidian installer artwork |
| SentinelHub | [0.15.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.15.0.0) | 0.14.0.0 | Obsidian icon, plugin discovery, dashboard cards, shortcuts and read-only map hint |
| SentinelTrain | [0.1.0.19](https://github.com/MarshalTitan/SentinelTrain-Releases/releases/tag/v0.1.0.19) | 0.1.0.18 | Obsidian installer artwork |
| SentinelLeves | [0.1.1.6](https://github.com/MarshalTitan/SentinelLeves/releases/tag/v0.1.1.6) | 0.1.1.5 | Obsidian installer artwork |
| SentinelScheduler | [0.1.1.4](https://github.com/MarshalTitan/Sentinel/releases/tag/v0.1.1.4) | 0.1.1.3 | Obsidian installer artwork |
| SentinelRewind | [0.1.0.0](https://github.com/MarshalTitan/SentinelRewind/releases/tag/v0.1.0.0) | 0.1.0.0 | Retained release and artwork |
| SentinelDuo | [0.1.0.0](https://github.com/MarshalTitan/SentinelDuo/releases/tag/v0.1.0.0) | 0.1.0.0 | Retained release and artwork |
| SentinelGoals | [0.1.0.0](https://github.com/MarshalTitan/SentinelGoals/releases/tag/v0.1.0.0) | 0.1.0.0 | Retained release and artwork |
| SentinelInventory | [0.1.0.0](https://github.com/MarshalTitan/SentinelInventory/releases/tag/v0.1.0.0) | 0.1.0.0 | Retained release and artwork |
| SentinelSpoils | [0.1.0.0](https://github.com/MarshalTitan/SentinelSpoils/releases/tag/v0.1.0.0) | First release | Treasure ledger, map contributions, pool splitting and anonymous recap |
| SentinelFarms | [0.1.0.0](https://github.com/MarshalTitan/SentinelFarms/releases/tag/v0.1.0.0) | First release | Duty sessions, loot review, timings and exchange tracking |
| SentinelReset | [0.1.0.0](https://github.com/MarshalTitan/SentinelReset/releases/tag/v0.1.0.0) | First release | Daily and weekly cycles, character checklists and tracker |

Apply the [Obsidian installer standard](docs/OBSIDIAN_ICONS.md) to every release.

## Modern 3 Obsidian, second rollout on 18 December 2026

[Core 0.5.1.1](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.5.1.1) passed both workflows. All three downloaded libraries match the [published hashes](https://github.com/MarshalTitan/SentinelCore/releases/download/v0.5.1.1/package-hashes.json). API 15 plugins ship the exact Core and UI assemblies. HUD also ships the matching Dalamud adapter. Relay uses the stable 0.5 release line.

| Plugin | Release | Release commit | Workflow | Previous release |
|---|---|---|---|---|
| SRankSentinel | [0.8.1.0](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.8.1.0) | [3107d430](https://github.com/MarshalTitan/SRankSentinel/commit/3107d430bedd6e1d6c8043db858ee8dfa03718bd) | [50408765535](https://github.com/MarshalTitan/SRankSentinel/actions/runs/50408765535) | [0.8.0.0](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.8.0.0) |
| ClassySentinel | [0.8.7.0](https://github.com/MarshalTitan/ClassySentinel/releases/tag/v0.8.7.0) | [f139cf9c](https://github.com/MarshalTitan/ClassySentinel/commit/f139cf9c7d17b4c681e2d89bb43c6a03c35b7a84) | [50408664066](https://github.com/MarshalTitan/ClassySentinel/actions/runs/50408664066) | [0.8.6.7](https://github.com/MarshalTitan/ClassySentinel/releases/tag/v0.8.6.7) |
| SentinelProfiles | [0.2.2.0](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.2.0) | [8e2d5961](https://github.com/MarshalTitan/SentinelProfiles/commit/8e2d59610a132fdbef4444892d02edf519cfb3ca) | [50408593856](https://github.com/MarshalTitan/SentinelProfiles/actions/runs/50408593856) | [0.2.1.21](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.1.21) |
| SentinelRelay | [0.5.0.17](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.17) | [7df711d0](https://github.com/MarshalTitan/SentinelRelay/commit/7df711d0aaa0372a1fd6b857716b5fc3d6f3c308) | [50408597084](https://github.com/MarshalTitan/SentinelRelay/actions/runs/50408597084) | [0.5.0.16](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.16) |
| SentinelHUD | [0.8.10.0](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.10.0) | [80b37aeb](https://github.com/MarshalTitan/SentinelHUD/commit/80b37aebb76355602e5f934e19acc20a7fd7af25) | [50408732452](https://github.com/MarshalTitan/SentinelHUD/actions/runs/50408732452) | [0.8.9.12](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.9.12) |
| SentinelHub | [0.13.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.13.0.0) | [9d556a55](https://github.com/MarshalTitan/SentinelHub/commit/9d556a558e772cd60f3f0a614c226d98501e95a4) | [50408802926](https://github.com/MarshalTitan/SentinelHub/actions/runs/50408802926) | [0.12.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.12.0.0) |
| SentinelTrain | [0.1.0.17](https://github.com/MarshalTitan/SentinelTrain-Releases/releases/tag/v0.1.0.17) | [c7b4677e](https://github.com/MarshalTitan/SentinelTrain-Releases/commit/c7b4677e9eb8a63712c582d33fb0a0e4dd46e82d) | [50408770375](https://github.com/MarshalTitan/SentinelTrain-Releases/actions/runs/50408770375) | [0.1.0.16](https://github.com/MarshalTitan/SentinelTrain-Releases/releases/tag/v0.1.0.16) |
| SentinelLeves | [0.1.1.4](https://github.com/MarshalTitan/SentinelLeves/releases/tag/v0.1.1.4) | [ec90950b](https://github.com/MarshalTitan/SentinelLeves/commit/ec90950b8a9c2b9a51e6ec7bcd9cc36e125ae54b) | [50408674887](https://github.com/MarshalTitan/SentinelLeves/actions/runs/50408674887) | [0.1.1.3](https://github.com/MarshalTitan/SentinelLeves/releases/tag/v0.1.1.3) |
| SentinelScheduler | [0.1.1.2](https://github.com/MarshalTitan/Sentinel/releases/tag/v0.1.1.2) | [9f8b451c](https://github.com/MarshalTitan/Sentinel/commit/9f8b451c4cb4b26763e6cea0b82a340e0684334a) | [50408952519](https://github.com/MarshalTitan/Sentinel/actions/runs/50408952519) | [0.1.1.1](https://github.com/MarshalTitan/Sentinel/releases/tag/v0.1.1.1) |

Public downloads were checked against release digests, manifests, dependency versions and Core DLLs. The production artwork check covered 800 textures and both manifests. Switch an individual plugin to Modern 2 for a presentation rollback. For a binary defect, restore the relevant behavior from its previous release, increment the version and repeat the verified release process. Preserve immutable assets and never lower the live catalog version.

## Modern 3 rollout, 18 December 2026

[Core v0.5.0.1](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.5.0.1) published three [verified packages](https://github.com/MarshalTitan/SentinelCore/releases/download/v0.5.0.1/package-hashes.json). Hub and S Rank pin the same Core and UI package hashes. Both ZIPs carry the exact published DLLs, with file version 0.5.0.1 and binding version 0.4.1.0.

[Hub 0.12.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.12.0.0) passed [PR #45](https://github.com/MarshalTitan/SentinelHub/pull/45) checks. The [release source](https://github.com/MarshalTitan/SentinelHub/commit/0bed2e8ed11b5ebb279dc58218fd27a93553768d) matches the tested tree. The [publisher](https://github.com/MarshalTitan/SentinelHub/actions/runs/50377518063) promoted the verified child entry. Public ZIP size is 1,679,392 bytes with SHA-256 `8f2d26085d74006b1fcec27b2ee55c916eed0035f0b96f394898f55f47a5cb01`.

[S Rank 0.8.0.0](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.8.0.0) passed [PR #53](https://github.com/MarshalTitan/SRankSentinel/pull/53) checks. The [release source](https://github.com/MarshalTitan/SRankSentinel/commit/8cc048254fbdfe8040b9dd461870e47407a061eb) matches the tested tree. The [publisher](https://github.com/MarshalTitan/SRankSentinel/actions/runs/50377547545) promoted the verified child entry. Public ZIP size is 1,772,036 bytes with SHA-256 `953820ff3fd04ea4193133771cac8c517c9fc0dabe6a551010d6a831b4d1bd0b`.

For a UI rollback select Modern 2 independently. For a binary regression, revert the affected change against Hub 0.11.0.2 or S Rank 0.7.83.0 and release a new higher version through validation. Preserve published assets and catalog version ordering.

## Hub materia extraction, 17 December 2026

[PR #44](https://github.com/MarshalTitan/SentinelHub/pull/44) passed [Windows validation](https://github.com/MarshalTitan/SentinelHub/actions/runs/50089300041). The [release commit](https://github.com/MarshalTitan/SentinelHub/commit/90159ea023da4578700fc436b5e5efd58c0d3a77) has the same tree. The [publisher](https://github.com/MarshalTitan/SentinelHub/actions/runs/50089638072) verified the [0.11.0.2 ZIP](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.11.0.2) before promoting the child manifest. The central catalog copies the exact Hub entry. GitHub reports SHA-256 `c1b0395c4a7816519ba48e2b0ebdc7e04c105598a71391b72e1e1bcc15d22338` for the 613,407-byte asset. If extraction fails in game, disable Auto Extract Materia and check both bags after any storage transfer. The other three actions remain independent.

## Hub Readiness fixes, 17 December 2026

[PR #43](https://github.com/MarshalTitan/SentinelHub/pull/43) passed [Windows validation](https://github.com/MarshalTitan/SentinelHub/actions/runs/50080814596). The [release commit](https://github.com/MarshalTitan/SentinelHub/commit/8634c2d9bb4e85c47971c8dfd884261761366fc2) has the same tree. The [publisher](https://github.com/MarshalTitan/SentinelHub/actions/runs/50081202552) verified the [0.11.0.1 ZIP](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.11.0.1) before promoting the child manifest. The catalog copies the Hub entry unchanged. GitHub reports SHA-256 `55d3a52ed86bfa84c25fef42ffffb8bb50bcaae1007de6bed3dbe8ae38c3bf3b` for the 611,962-byte asset. If an action misbehaves, disable its Auto switch. After an interrupted saddlebag transfer, check both locations.

## Hub Readiness release, 17 December 2026

[PR #42](https://github.com/MarshalTitan/SentinelHub/pull/42) passed [Windows validation](https://github.com/MarshalTitan/SentinelHub/actions/runs/50005563511). The [release commit](https://github.com/MarshalTitan/SentinelHub/commit/337505c6c56d84c2a66d338ef363379821de3b39) has the same tree. The [publisher](https://github.com/MarshalTitan/SentinelHub/actions/runs/50005724343) validates the downloaded [0.11.0.0 ZIP](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.11.0.0) against the tested artifact before updating the child manifest. The central catalog consumes that entry unchanged. GitHub reports SHA-256 `e047b0e50ce556638e074744e9cb01434794636e71539e727e8734b76d57b129` for the 609,132-byte asset. For rollback, disable the individual actions. After an interrupted saddlebag transfer, check both inventory and storage.

## Compact UI rollout

Consumers pin Core 0.4.1.8 to the published package hashes. Relay uses its stable 0.5 branch for the public ZIP. Train’s public release repository builds its binary and corresponding source, verifies the downloads, and then advances its child manifest. Leves publishes a verified ZIP with its bundled icon before promoting its child manifest. Scheduler builds and checks its ZIP privately. The public `scheduler-releases` branch verifies that ZIP by hash and publishes it before its child manifest advances. Sentinel reconciles the registered children at the permanent catalog URL.

> NAVIGATION DELIVERY - 27 November 2026: shared Modern presentation and the focused SRank panel polish are published in Core 0.4.1.3, SRank 0.7.79.0, HUD 0.8.9.7, Hub 0.9.0.5, Profiles 0.2.1.17, Classy 0.8.6.3 and Relay stable 0.5.0.12. Gameplay/services remain unchanged; native automated UI validation is distinct from in-game acceptance. See [versions, scope and validation](docs/NAVIGATION_POLISH.md).

> CURRENT SUPPORT OVERRIDE - 21 November 2026: PvPSentinel, SentinelHunts, SentinelRemote and MinionFrontline are retired and unsupported. Older dated versions, procedures and acceptance records below are historical evidence, not installation or future-publication instructions. See [retirement status](docs/RETIREMENTS.md). Existing supported plugin behavior and Relay remote capabilities are preserved.

Applies to independent Sentinel repositories. [Inventory](SENTINEL_ECOSYSTEM.md) records published versions; [Phase 1 audit](docs/RELEASE_INFRASTRUCTURE_AUDIT.md) records infrastructure commits, checks and limits.

## Normal release contract

1. Inspect current source/instructions on a branch. Preserve InternalName, configuration, positions, themes and input behavior. Keep workflow/UI changes separate from gameplay.
2. Pin approved Core packages, locks and bundled assemblies exactly; verify hashes. The compact UI releases use Core 0.4.1.6 with verified immutable hashes. The separate SRank proving branch keeps its own navigation gate. Do not upgrade unrelated consumers implicitly.
3. Build, run relevant tests and validate the package on cloud runners. Obtain required in-game evidence before treating gameplay changes as complete. Acceptance is scoped to the tested build/scenario: the Phase 2 pass of existing SRank is a regression reference, not approval of a future shared-navigation build. UI/Profiles/facing work and unrelated choice/PvP gates remain separately recorded in the test matrix.
4. Increment the four-part version for changed plugin content. Publish the source/tag-linked ZIP, then download and validate its public contents. Never replace an existing asset.
5. Invoke the full-commit-pinned [shared action](.github/actions/distribute/action.yml) to promote the owning entry in the child's root repo.json. Do not pre-advertise an unavailable ZIP. The action preserves other entries, refuses downgrade/concurrent metadata overwrite and uses conditional blob-SHA writes with bounded retries.
6. Optionally notify central Sentinel with plugin-released. Missing/rejected notification warns and uses scheduled reconciliation; it never skips verification.
7. Wait for reconciliation and verify the exact public child and central entry, including all release URLs and metadata. The current bound is 90 minutes for the hourly schedule plus runner delay. Schedules can be delayed/dropped; a stale catalog at the deadline fails visibly.
8. Report source/tag/asset/CI links, catalog result and remaining live tests. Update the five canonical documents.

Permanent installation URL: https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json

## Current workflow entry points

| Repository | Publication trigger / scope | Revalidation and distribution |
|---|---|---|
| Core | Tag push or main Directory.Build.props version change; three NuGet libraries | Build/tests before publication; immutable exact-source assets, package-hashes.json (SHA256/SHA512), then public download/hash verification. No plugin ZIP/catalog entry. |
| SRank | Main change to SRankSentinel.csproj or manual main dispatch | Event source is checked out; same-source prerelease revalidation only; public ZIP then shared action. |
| HUD | Main commit containing [publish-live] | Existing same-source release can be revalidated; public ZIP then shared action. Manual catalog-sync is read-only recovery with optional notification. |
| Classy | Manual main dispatch or main change under .github/releases | No PR publication; same-source prerelease revalidation only; local/public ZIP checks then shared action. |
| Profiles | Manual main dispatch or main commit containing [publish-live] | Existing release is refused (immutable). New ZIP is verified before shared child promotion. |
| Relay | Stable 0.5 maintenance: `release-0.5` push containing [publish-live]. Main publisher remains separate for future development releases. | Immutable public ZIP validation, then default-branch child promotion and exact central reconciliation; exclude unreleased mobile work from stable maintenance. |

Each child has Release Infrastructure Checks: actionlint, PowerShell script parsing, asset/token policy checks and read-only token-free verification of published entries. Existing plugin build/test/package checks remain. Read the actual workflow before publication; triggers are intentionally not identical.

## Credentials and retirement

| Credential/location | Required? | Safe action after Phase 1 |
|---|---|---|
| Built-in GITHUB_TOKEN, each child | Yes for release upload/changed child manifest; repository contents:write | Retain normal workflow permissions. This is not a manually stored PAT. |
| DALAMUD_CATALOG_TOKEN, each of the six children | No; optional notification only | May delete that repository secret if hourly latency is acceptable. Do not revoke its underlying token until all other uses are checked. |
| Built-in GITHUB_TOKEN, central Sentinel | Yes for central conditional publication | Retain; generator uses its own repository token. |
| Other old PAT/secret names | Not inventoried through secret administration | Do not delete based on a guessed name. No additional custom secret was found in audited release code. |

No secrets were deleted or inspected. The child token never writes central repo.json. The shared action rejects unapproved repository/identity mappings. Central dispatch payloads remain notifications, not metadata authority.

The central workflow runs hourly at minute 17, manually, or on plugin-released. Invalid/unavailable known children retain last-known-good; new invalid or unregistered existing entries abort. A successful run can preserve an older entry, so verify the requested result. Central ZIP checks do not replace child DLL/package validation.

## Recovery and rollback

- First diagnose public ZIP, child manifest, notification and central result independently. Correct the child and run **Update Sentinel Catalog**, then read-only distribution verification.
- If interrupted before child promotion, rerun the same-source release where supported; otherwise make a reviewed child-manifest recovery after validating the public ZIP. Profiles' existing-release refusal remains explicit.
- Retired legacy **Update Plugin Entry** workflow/script and unused child upsert/duplicate waiter paths must not be restored as normal distribution.
- Automatic downgrade protection blocks a simple version rollback. Prefer a higher version containing reverted behavior; deliberate downgrade or retirement requires coordinated review.
- Add a registry identity only after its valid child release exists; retire registry and central entry together deliberately. Never restore retired identities.
- For documentation/workflow-only work, run applicable CI and inspect the diff. Do not bump plugin versions or manufacture releases to test infrastructure.

The next genuine changed-version release must demonstrate upload → child promotion → reconciliation → exact public verification. Read-only smoke and policy tests alone do not prove that future run.

## Controlled Phase 3 distribution

Core [0.4.0.0](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.4.0.0) is published from `67e52f5d4afb080042f9e526a6afae7480b01ff0`. Its [release run](https://github.com/MarshalTitan/SentinelCore/actions/runs/37569682234) built/tested, published all three libraries without asset replacement, and downloaded/verified their public hashes. No custom catalog token is needed for Core. [Core PR #3](https://github.com/MarshalTitan/SentinelCore/pull/3) additionally makes batched PowerShell build/test/pack steps fail on the first native command error; Core 0.4's release logs already show every command passed.

SRank 0.7.55.0 is a PR-only proving artifact, not a release or manifest promotion. Keep [PR #25](https://github.com/MarshalTitan/SRankSentinel/pull/25) unmerged until the supervised test passes, because merging its project-version change triggers normal publication. The public SRank and SentinelHunts entries remain 0.7.54.0 and 0.1.1.0 respectively. Use a separate dev-plugin load for testing, with the installed SRank copy disabled. Rollback is the session command or unloading the dev build and re-enabling accepted 0.7.54.0; no catalog downgrade is required.

## Landing foundation publication and consumer gate — 2026-10-07

Core [PR #4](https://github.com/MarshalTitan/SentinelCore/pull/4) merged at `e6527400680cddc39803321792b7c3b02fb0501d` and published immutable [0.4.1.0](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.4.1.0) / NuGet 0.4.1. [Release CI](https://github.com/MarshalTitan/SentinelCore/actions/runs/37643419684) passed build/tests, packed three libraries and downloaded/verified public SHA256 hashes. Landing is additive and disabled by default; existing installed consumers stay on their own pins. No installed Core plugin or catalog entry is introduced.

SRank PR #25's **0.7.60.0** remains a CI artifact only, not a plugin release or child/central promotion. Exact Core/UI pins, lock SHA512 and bundled DLL SHA256 validation identify the published packages. Do not merge its version change until the applicable supervised gates pass. Preserve SRank 0.7.54.0 and SentinelHunts 0.1.1.0 catalog identities.

Returned test evidence authorizes automatic continuation through routine implementation, CI, review, PR/release work and canonical reconciliation. A new FFXIV gate must include the exact tested artifact/build and rollback; never use a successful build as proof of game behavior or broaden a scoped live pass.

## Post-landing continuation — 2026-10-07

0.7.60.0 landing evidence closed the isolated mechanics gate and automatically authorized the next controlled consumer implementation. [SRank PR #25](https://github.com/MarshalTitan/SRankSentinel/pull/25) now prepares **0.7.61.0** using the same exact published Core 0.4.1 packages. There is no new Core release, plugin release, asset replacement or child/central promotion. Keep the version-changing PR unpublished pending actual shared ordinary-hunt follow/handoff/safe landing/tag/kill/return. Public rollback remains SRank **0.7.54.0**, with the independent SentinelHunts entry unchanged. See TEST_MATRIX.md for scoped live evidence and the consumer gate.


Independent live-state reconciliation at **2026-10-07 16:05 UTC**: [Profiles PR #2](https://github.com/MarshalTitan/SentinelProfiles/pull/2), source `291c3e777f7839463e4ac925ea72135f3e40b71d`, published [0.2.1.3](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.1.3). Inspected UI source adds scrollable actions/editor, measured state-control reflow and a 680-logical-pixel minimum in both themes; profile/restart semantics are unchanged. Published asset metadata SHA256 `39695578453ab4ea1a345fdf541fe4e586c9b54982ec3b7f50a49e9e2c771aab` was read, not independently rehashed. Child/central manifest objects match. This is separate from navigation: its [visual/controller acceptance](https://github.com/MarshalTitan/SentinelProfiles/blob/291c3e777f7839463e4ac925ea72135f3e40b71d/docs/UI_VALIDATION.md) remains pending and is not part of the SRank proving procedure. Earlier dated 0.2.1.2 baseline reports remain historical.

## Sentinel Hub MVP — 2026-10-16 UTC

Hub follows the standard child-release chain. `MarshalTitan/SentinelHub` cloud CI restores exact hash-verified Core/UI 0.4.1 locks, parses PowerShell release scripts, tests policy/native UI, builds the ZIP and validates its identity/API/version and exact bundled libraries. A main push with `[publish-live]` publishes only after validation passes. The version-linked public ZIP must match the validated artifact; existing releases/assets are refused, never replaced.

First-child bootstrap creates root repo.json only after the installable public ZIP validates. Shared distribution is pinned to Sentinel commit `311b9d3446cca61c50213a320445f3e1d57a96f6`. It promotes/verifies only the Hub child; the central registry and generated candidate are handled by a separate central PR after release validation. The public registered-identity smoke distinguishes authorized future children from published entries while retaining mandatory verification of every existing public identity.

0.1.0.0 is the first usable beta, awaiting FFXIV acceptance. Rollback is disabling/uninstalling Hub; no consumer migration or catalog downgrade is needed. No HUD cleanup or utility release is part of this publication.

Publication: [Hub source ac1e7411788b](https://github.com/MarshalTitan/SentinelHub/commit/ac1e7411788ba89b973073576d421a9c2a024127), [cloud run](https://github.com/MarshalTitan/SentinelHub/actions/runs/38846452080), [release 0.1.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.1.0.0). Public asset SHA256 `7ee080adf3cec91e92f4b106aa0720ddf925a023ddb1a258da74a177ed0c0690`.

[Central registration PR #20](https://github.com/MarshalTitan/Sentinel/pull/20) merged after generator/asset and Linux/Windows publication checks passed. Exact public child/central Hub readback was verified after merge; seven prior catalog objects remain unchanged. The [post-merge central run](https://github.com/MarshalTitan/Sentinel/actions/runs/38846833272) passed.

## Hub 0.2 / HUD 0.8.4.6 proving release — 2026-10-16 UTC

Publish HUD's additive compatibility bridge first; it preserves the runtime and config for absent/old Hub. Publish Hub's default-OFF utility only after cloud policy/peer-simulation/native-UI/package checks pass. Both releases remain source/version-linked and immutable; publicly download/validate before child promotion. Hub workflow versions/artifact names now derive from the project, avoiding stale 0.1 publication constants.

Installed Hub manifest validation now requires correct IconUrl/RepoUrl and verifies the public PNG. The 0.1 missing installed IconUrl was confirmed directly from its published ZIP; no screenshot/browser access was required for diagnosis.

Reconcile both authoritative child objects centrally, preserving the other six entries including the historical Hunts catalog object. No child writes central repo.json. Record exact public equality before completion. This is opt-in proving publication, not acceptance of native timer behavior; no HUD cleanup/Quest Convenience migration is released.

Publication evidence: Hub source `884fa0d7512111d61128cfd1b8378d8fcbbc8166`, [0.2.0.0 release](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.2.0.0), [cloud release run](https://github.com/MarshalTitan/SentinelHub/actions/runs/38850365423); public ZIP SHA256 `03cf0905bafc58e9c4a99554648aea105007864787da3a0374dd65011f80bb35`. HUD source `8be0102d9d438407eb3ca9ce30fd6817589074e4`, [0.8.4.6 release](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.4.6), [release run](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38850004862); public ZIP SHA256 `016becfc8824355421fedeb15d963bc4acefe55991b70ed473f296880482c8fa`. Both public package validation steps passed before child promotion. Exact public central readback is required before reporting task completion.


Candidate publication checks: during a pull request, a changed/new entry must exactly match its authoritative child fetched through the public Contents API and pass icon/ZIP validation. Unchanged published entries still require exact child/central equality. After merge, every registered identity requires exact public equality, including missing entries; a bounded five-minute wait covers CDN propagation. Seventeen distribution policy tests cover ownership, conflicts, timeouts and candidate-phase failure cases.


Independent public raw readback at **2026-10-16 04:32 UTC** confirmed exact authoritative child/central objects for Hub **0.2.0.0** and HUD **0.8.4.6**, eight total entries and all six unrelated objects unchanged. [Central PR #23](https://github.com/MarshalTitan/Sentinel/pull/23) passed generator/public-assets and Linux/Windows checks and merged as `afa082021a8a19be178d3650e6362ec71f4e4dee`. [Strict post-merge validation](https://github.com/MarshalTitan/Sentinel/actions/runs/38851108841) verifies every identity without candidate deferral. In-game Anti-AFK acceptance remains pending.

## Quest Convenience proving release — 2026-10-16 UTC

Anti-AFK's scoped four-step PASS authorizes routine continuation to Quest migration. Publish **HUD 0.8.4.7** compatibility before **Hub 0.3.0.0**. Retain optional primitive IPC and HUD's original preferences/engines. Hub defaults OFF/Manual and requires acknowledgment before native actions; package publication does not remove the native acceptance gate.

Cloud validation retains exact Core pins, package identity/icon checks and immutable source/version ZIPs. New checks enforce complete accepted native/policy source equality, pending-state revocation, public preference/independent-lease compatibility and narrow native UI states. Public ZIPs must validate before child promotion; Hub must match the tested artifact. Reconcile exact authoritative child objects centrally and preserve all six unrelated entries, including historical SentinelHunts. Post-merge smoke checks every public identity.

Rollback is disabling only Hub Quest Convenience or unloading Hub; HUD retains its original settings and engine. No downgrade or config rewrite. [Supervised procedure](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/QUEST_CONVENIENCE_MIGRATION.md) must pass before separate HUD cleanup. Anti-AFK, Quest defaults, preserved source and the tested reward mode remain separate evidence categories.

HUD source `f4f135f94895615cfbbdfdf04a3e71936d2205e1`, [release run 38852990176](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38852990176), [0.8.4.7](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.4.7); public asset metadata SHA256 `a43a27fd5f46a3224d0d1100654dc9ab597c7f6eff94653e3e815c661c20779b`. Final Hub PR head `279e5d1a9e5c1762b1a1b5d7a3c5456d598b06b4` passed [38853135394](https://github.com/MarshalTitan/SentinelHub/actions/runs/38853135394); merged/release source `ae8f4a9be9d6d3adbe867970136075ff90f72505`.

Publication evidence: [Hub PR #4](https://github.com/MarshalTitan/SentinelHub/pull/4), [source ae8f4a9be9d6](https://github.com/MarshalTitan/SentinelHub/commit/ae8f4a9be9d6d3adbe867970136075ff90f72505), [main/release 38853259121](https://github.com/MarshalTitan/SentinelHub/actions/runs/38853259121), [0.3.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.3.0.0); public ZIP SHA256 `823d55b2a0ce68b7082b4eb0454bff0cbe9dd49a8cf629e0ca6f6233e40af85f`. HUD [source f4f135f94895](https://github.com/MarshalTitan/SentinelHUD/commit/f4f135f94895615cfbbdfdf04a3e71936d2205e1), [release 38852990176](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38852990176), [0.8.4.7](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.4.7), public ZIP SHA256 `a43a27fd5f46a3224d0d1100654dc9ab597c7f6eff94653e3e815c661c20779b`. Both public ZIP-validation steps passed before child promotion; Hub additionally hash-compared its public ZIP with the validated artifact. Exact public central equality and post-merge distribution checks are required before reporting availability complete.

## HUD utility cleanup release — 2026-10-16 UTC

The user replied **PASS** at **2026-10-16 01:08 America/Toronto** to the latest Quest Convenience checklist: ordinary dialogue/manual choices, cutscene skipping, manual and chosen automatic rewards, and off/reload ownership behavior. The instruction identified **Hub 0.3.0.0 / HUD 0.8.4.7**; versions were not independently restated. Reward mode was not named and submarine was not separately confirmed. This closes that scoped replacement gate; it does not certify all modes, all original checklist cases, logout/dual-reload races or unreported scenarios. Accepted Hub native code and saved settings are unchanged by cleanup.

Publish **Hub 0.3.1.0 first**, then **HUD 0.8.5.1**, after exact-head cloud checks. No release asset replacement. Keep Core/UI pins and all unrelated catalog objects unchanged; aggregate validated authoritative child objects exactly and require strict post-merge equality.

**Hub 0.3.1.0 / HUD 0.8.5.1** form the separate utility cleanup stage. HUD removes the Anti-AFK and Quest native services, framework call sites and action controls; its Convenience page shows retained preferences for explicit import. Schema 12, original preference values and v1 IPC import/claim/release contracts remain. Claims validate compatible requesting Hub and bounded tokens but have no native action callback. Hub changes only ownership guidance, metadata and compatibility tests; accepted engine/controller/configuration code and Core/UI pins (Hub 0.4.1, HUD 0.3.1) are unchanged. Camera/visual modules and six unrelated catalog identities remain unchanged.

**Cleanup in-game acceptance is pending.** [Exact procedure and rollback](https://github.com/MarshalTitan/SentinelHUD/blob/main/docs/UTILITY_CLEANUP.md): confirm versions/settings and HUD's migration notice; with Hub utilities enabled prove ordinary text/manual choice; turn utilities OFF and verify manual dialogue/no increasing Hub check counter after 35 seconds; disable Hub while HUD/camera continue working, then re-enable/restore options and reload HUD once. With HUD 0.8.5.0, disabling Hub leaves utility actions OFF instead of resuming old HUD engines. Rollback: turn Hub utilities OFF before restoring HUD 0.8.4.7 and review its retained old preferences. Do not repeat the prior full idle/cutscene/reward checklist for this structural cleanup.


Cloud PR validation: [Hub #5](https://github.com/MarshalTitan/SentinelHub/pull/5), exact head `e77bed56f8892aa1e2a18974741f21a1024f82e2`, [38854695201](https://github.com/MarshalTitan/SentinelHub/actions/runs/38854695201) PASS; **36 policy groups / 810 native UI cases**, accepted native/policy complete source equality, locked Core/UI 0.4.1, package/icon validation. [HUD #7](https://github.com/MarshalTitan/SentinelHUD/pull/7), exact head `d4c9471dde6578b9e699df767d2d2b3a2f3d7b67`, [build 38854697124](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38854697124) and [infrastructure 38854697198](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38854697198) PASS; **53 Core groups** (32 utility-preference combinations in the added group), **11 pinned Core UI / 7 native UI groups**, exact Core/UI 0.3.1 and package validation. Compiler zero warnings/errors in inspected code-build logs; runner action deprecation notices are separate. Neither automated result certifies live cleanup behavior.

Metadata correction: HUD **0.8.5.0** removed the native engines, but distribution inspection caught stale separate installed/catalog descriptions. **0.8.5.1** corrects those descriptions without changing runtime code or replacing the immutable 0.8.5.0 asset. Package validation now requires exact project/template/catalog/packaged description agreement. The final cleanup test pair uses Hub 0.3.1.0 and HUD 0.8.5.1.

Initial cleanup publication completed successfully: Hub source `2cd19bbec5a33f424c07722a188320dea2353acb`, [release run 38854919454](https://github.com/MarshalTitan/SentinelHub/actions/runs/38854919454), [0.3.1.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.3.1.0), public ZIP SHA256 `30aaf6d355c079cd95f316c5d5184aeca4f2e84a7e0eb94f0c272fc27232bc8d` (release metadata plus workflow public ZIP/hash comparison). HUD cleanup source `53ad2faa9c52bab9766da68a780b849dd9efbfd0`, [release 38855124978](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38855124978), [0.8.5.0](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.5.0); public ZIP digest read from asset metadata `4908f6d3757bb3569ebcea104f324ec8cabd9f5d506db54a6b28659b5e1f109c`, public package validation PASS. [Central #26](https://github.com/MarshalTitan/Sentinel/pull/26), merge `8dfc5475f13304af597db27b4f4ddad9ab3b3913`, [PR 38855381203](https://github.com/MarshalTitan/Sentinel/actions/runs/38855381203) and [strict main 38855458356](https://github.com/MarshalTitan/Sentinel/actions/runs/38855458356) PASS. Exact raw readback matched both child objects; all six unrelated objects were unchanged.

Metadata patch [HUD #8](https://github.com/MarshalTitan/SentinelHUD/pull/8), exact head `a9ed5b9defa81b3a9d2aed831e1c8e4cacdf9267`, [build 38855433828](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38855433828) and [infrastructure 38855433846](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38855433846) PASS. 53/53 Core, 11/11 pinned UI and 7/7 native UI groups; 0 warnings/errors; 0.8.5.1 package validates exact project/template/catalog/installed description agreement. Merge/release source `7e77dceb46a469476e375e37739fa119ac174885` changes no C# runtime/configuration file.

Final HUD metadata artifact: [0.8.5.1](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.5.1), source `7e77dceb46a469476e375e37739fa119ac174885`, [release workflow 38855597090](https://github.com/MarshalTitan/SentinelHUD/actions/runs/38855597090). Public ZIP validation, including exact installed description agreement, passed before child promotion. Asset-metadata SHA256 `80df7fd504ca233087575532161aa4d686006d3007e514703ac04041bfcace94` was read; this is not an independently downloaded hash. The shared release workflow requires exact central equality before completion. Final catalog reconciliation copies this child object and unchanged Hub 0.3.1.0 exactly; all six unrelated entries stay unchanged. Generator/public-asset and Linux/Windows distribution checks govern the candidate and strict main verification. The remaining human gate is the narrow cleanup procedure above.

## Cleanup PASS and live/dev inventory correction — 2026-10-16 UTC

The user replied **PASS** at **2026-10-16 01:38 America/Toronto** to the four-step utility-cleanup checklist for the preceding instructed pair **Hub 0.3.1.0 / HUD 0.8.5.1**: settings retained, Hub dialogue/manual choices, both modules Off with unchanged Anti-AFK counter, and HUD/camera independence plus Hub re-enable/HUD reload. Versions were not separately restated in the reply. This closes that scoped cleanup gate. The same message reports a separate Hub Plugins inventory defect: the SRank development copy's version was shown instead of installed live **0.7.56.0**. This does not recertify unreported earlier reward modes/submarine scenarios or navigation gates.

**Hub 0.3.1.1** corrects component inventory selection. Dalamud's public IsDev and effective Version identify instances; when both copies exist, the non-dev installation supplies version, load/restriction state and fresh settings-button eligibility regardless of enumeration order. A dev-only installation remains visible with an explicit development label. Versions are read from the selected installation, not hardcoded to 0.7.56.0 or inferred from the remote catalog. Dependency lookup/probes, utility controllers/native algorithms/settings, Core/UI pins, HUD and all SRank source/binaries remain unchanged.

The focused [inventory check](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/LIVE_DEV_DISCOVERY.md) remains: update Hub to 0.3.1.1, /shub → Dashboard → Refresh inventory, then Plugins; with live SRank 0.7.56.0 and dev both installed, expect **0.7.56.0 / Installation: live** and the live loaded/not-loaded state. Dashboard must agree. No repeat utility/idle/cutscene/reward checklist. Rollback is Hub 0.3.1.0; no config deletion or SRank/HUD change. After this correction, Latency/Weaving remains a separate source/measurement/conflict-design stage with default OFF; no compensation/hooks are enabled.

Exact-head validation: [Hub #6](https://github.com/MarshalTitan/SentinelHub/pull/6), source `4faede2d14326be4c345f5018cc882b01a58fa93`, [cloud 38857061266](https://github.com/MarshalTitan/SentinelHub/actions/runs/38857061266) PASS. **39 policy groups** and **1,002 native UI cases** (672 page/state/width/theme/scale including dev-only/duplicate rows, 42 Anti-AFK, 288 Quest) passed; existing keyboard/controller/collapse/restore/privacy tests retained. Full accepted Quest native/policy source equality, locked Core/UI 0.4.1, packaged bytes/identity/icon validation and compilation with zero warnings/errors passed. Public Dalamud IExposedPlugin.IsDev and Version were checked against official source before implementation. Merge/release source `3cb54022c37a5eeceb58ff340476ac2e0a40f56b`. Automated tests do not close the focused live display check.

Publication: [Hub 0.3.1.1](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.3.1.1), source `3cb54022c37a5eeceb58ff340476ac2e0a40f56b`, [release run 38857207541](https://github.com/MarshalTitan/SentinelHub/actions/runs/38857207541). Public installable ZIP validation and public-to-validated-artifact SHA256 comparison passed before child promotion; public asset SHA256 `a537464bc9e661ff33a2377e6c67eb81261f8d57548b2600e03eddd374f34d84`. Exact authoritative child object is reconciled centrally, preserving all seven other objects including SRank 0.7.56.0 and HUD 0.8.5.1. Shared release completion requires exact public central equality. [Docs-only #7](https://github.com/MarshalTitan/SentinelHub/pull/7), [cloud 38857291633](https://github.com/MarshalTitan/SentinelHub/actions/runs/38857291633) PASS, corrects the refresh instruction to Dashboard before opening Plugins; it changes no release binary. Strict main catalog validation remains mandatory after reconciliation.

## Latency / Weaving implementation and proving — 2026-10-16 UTC

The user explicitly requested “our version of NoClippy” at **2026-10-16 01:55 America/Toronto**. This authorizes the separate Latency/Weaving implementation/proving stage after scoped utility cleanup acceptance. It does not report a PASS for the still-separate live/dev inventory display check or any native latency behavior.

**Hub 0.4.0.0** implements an independent, default-OFF **Latency / Weaving** module: Off / Measure only / Compensate. It correlates the local actor's latest successful natural-instant Spell/Weaponskill/Ability request with its native response, retaining no pointer across callbacks. A normal intact 0.5–0.8 s server lock, standard predicted lock, plausible countdown and a response within 500 ms are required. Correction is bounded by a fixed 40 ms response buffer and maximum 250 ms reduction; only local remaining AnimationLock is written after the original handler. Natural cast-time actions (including instant-cast effects), nonstandard/long locks, stale/reordered/duplicate/invalid effects, packets, cooldowns and action selection are excluded. No status prediction or packet-send hook is added.

Hooks are created lazily only with an explicit active mode and ready character, and disposed on Off/logout/transition/death/territory/mode changes or conflict. A shared tested transaction forwards Original and its arguments exactly once even when observations fail. Native setup/contention faults latch until Off. Any loaded NoClippy copy blocks; named XivAlexander modules and identifying exports (including renamed proxies) block without override. Full module checks precede eligible response writes; unavailable checks pause, and unexpected lock changes stop the session. Detection is scoped to known identities/exports and invariants, not every possible custom modifier. Diagnostics export only typed state and bounded numbers; no actor/action IDs, module paths, packets or private plugin configuration. HubVersion now derives from Hub's own assembly.

**At publication, native in-game acceptance was pending** under [the exact Measure→Compensate procedure and rollback](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/LATENCY_WEAVING.md). Update Hub 0.4.0.0; /shub → Utilities → Latency / Weaving. Confirm NoClippy conflict blocks, then Off and disable other compensators. At a training dummy with rotation automation off, measure about ten instant actions and confirm samples with zero applied adjustments; only then try normal single/double weaving in Compensate for about a minute. Above 40 ms response, applied counts should grow; low-delay zero correction is valid. Check Off, zoning and one Hub reload. Return version/job/response, counts and felt better/unchanged/worse plus any untested step. If measuring yields zero eligible samples, stop before Compensate and report state/job. Rollback is Off/disable Hub or Hub 0.3.1.1; no configuration deletion. Publication, numerical tests and compilation do not prove native correctness, real conflict detection or improvement.

Accepted Anti-AFK/Quest native code/settings, live/dev selection, Core/UI pins (Hub 0.4.1, HUD 0.3.1), HUD 0.8.5.1 and seven unrelated catalog identities remain unchanged by this stage. Existing hunt/PvP/navigation gates remain separate.

Cloud source/validation: [Hub #8](https://github.com/MarshalTitan/SentinelHub/pull/8), final head `941d94778ccb2552319bf2103a5fd1a2799f3c13`, [38860383806](https://github.com/MarshalTitan/SentinelHub/actions/runs/38860383806) **PASS**. **50 policy groups** include the full compensation lattice, metadata eligibility, correlation/replay/expiry, contention, hook-factory lifecycle, exact-once original helper, conflict classification, default-Off settings and numerical/privacy export. **1,200 native UI cases** = 672 page/state/width/theme/scale + 42 Anti-AFK + 288 Quest + 198 latency mode/state/theme/scale; keyboard/controller/collapse/restore and scroll/no-settings-mutation checks passed. Native typed delegate/product compilation had **zero warnings/errors**. Complete accepted Quest source/policy comparison, Core/UI 0.4.1 lock/hash/bundled bytes, scripts, installed metadata/icon/API/version and new exact description agreement passed. First run's old “no Latency field” assertion was updated to assert the new preference remains Off; this was test maintenance for the additive setting, not a native failure. Merge/release source `2e5b7a9b49ea8fb8bc7019536dbafe48e9126eea`.

Publication: [Hub 0.4.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.4.0.0), source `2e5b7a9b49ea8fb8bc7019536dbafe48e9126eea`, [main/release 38860815114](https://github.com/MarshalTitan/SentinelHub/actions/runs/38860815114). Release validation repeated all required checks, then public ZIP validation and public-to-validated-artifact hash comparison passed before child promotion. Public ZIP SHA256 `d062bb03e8d8b339a696a81f7b6df8933c46991f0b8c45bb5c430cd5e131cb22`. Catalog reconciliation copies the authoritative child object exactly and preserves the other seven identities. Shared release completion and strict main catalog verification require exact public equality. Publication alone does not establish native acceptance; the later scoped play-test evidence is recorded below.

## Latency / Weaving scoped play-test PASS — 2026-10-17 UTC

The user replied “I'd say PASS. I am not exactly sure how it works, but things seem good?” after the Hub 0.4.0.0 proving instructions. The attached screenshot `image(20261017-021946).png` shows **Compensate / Active**, **28 samples / 28 applied adjustments**, **313 ms last / 233 ms average action response**, **250 ms last calculated correction**, and **5,146 ms applied total**. The screenshot does not show the Hub version or job; 0.4.0.0 is the instructed build, not independently visible version evidence.

This records a **scoped normal-play PASS with active compensation and no problem reported**. It is not an explicit better-versus-Off comparison or an independent timing measurement. Known-conflict blocking, Measure-only zero writes, Off stopping counts, excluded-action behavior and zoning were not separately reported and remain unconfirmed under the [focused procedure](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/LATENCY_WEAVING.md). The separate live/dev inventory display check and existing hunt/PvP/navigation gates are unchanged.

Action-response values include server/frame delay, not raw network ping. The module reduces extra local waiting after eligible instant-action responses, retaining a 40 ms buffer and a 250 ms per-action cap; it does not speed cooldowns or invoke actions. The applied total accumulates individual corrections, not demonstrated encounter time saved or damage gain. This evidence update changes documentation only; Hub remains 0.4.0.0 with default-Off settings and unchanged native code/catalog.

Follow-up at **2026-10-16 22:26 America/Toronto (2026-10-17 UTC)**: the user reported “re-enabling everything and reloaded Hub. Everything still seems to work”. This adds a **scoped re-enable / Hub reload PASS** to the normal-play result. The reply does not identify every re-enabled component, restate version/job, provide post-reload counters, or separately confirm zoning/conflict handling. It does not establish that NoClippy/XivAlexander can run alongside Hub compensation; the single-compensator requirement remains. No new fault or regression was reported.

## Hub inventory display PASS and latency clarification — 2026-10-17 UTC

At **2026-10-16 22:32 America/Toronto**, the user confirmed “yup it shows correctly” in response to the focused Hub Plugins check for the installed live **SRankSentinel 0.7.56.0** instead of the development copy. This closes the reported live/dev version-display issue as a scoped user PASS. Hub 0.4.0.0 was the current instructed build; the reply did not separately restate Hub version or certify every inventory permutation, Dashboard/state/quick-open path. Existing automated selection coverage remains separate.

The user also clarified at 22:28 that “everything” meant Hub's own features and that they have **never used NoClippy**. The earlier reload PASS therefore concerns Hub features; real NoClippy conflict blocking remains untested. Installing another compensator is not required to continue independent Hub work.

**Measure only remains available** as the observation-without-writes troubleshooting mode. The user asked whether to retain it; the recommendation is to keep it, with Compensate for normal use. No removal or native behavior change is made. Normal-play/re-enable/reload acceptance remains scoped as above, and remaining latency scenarios and unrelated hunt/PvP/navigation gates are unchanged. This is a documentation-only reconciliation, with no new binary, version, settings or catalog changes.

## Remote controls publication hold — 2026-10-17 UTC

SRank [#28](https://github.com/MarshalTitan/SRankSentinel/pull/28), candidate 0.7.62.0, and
Relay [#11](https://github.com/MarshalTitan/SentinelRelay/pull/11), candidate 0.5.0.6, are
draft PR-only artifacts. Do not merge their version changes or create releases until
Primary Tester passes the scoped real-game status/skip/reset/isolation gate. Existing releases
SRank 0.7.56.0 / Relay 0.5.0.5 remain rollback; no assets/child/central entries are changed.
The separate navigation PR #25 remains untouched/unpublished.

After returned evidence passes, carry normal review/merge/build/test/publication through
for each compatible consumer, verify immutable release ZIPs, child manifest promotion and
exact public central equality, then update canonical records. Keep the new permission OFF
by default for every character, including upgrades. Core stays unchanged: latest 0.4.1
is published, but this feature retains the consumers' compatible exact 0.3.1 pins.
Only Primary Tester is the initial proving profile; prepare Secondary Tester acceptance separately.

Exact source/artifact/CI evidence is pinned in [the remote-control test record](TEST_MATRIX.md#exact-candidate-source-ci-and-downloads). New SRank contract/UI-equivalence checks are required in both build and future release workflows. Existing publication triggers and immutable-asset/distribution behavior are unchanged.

## Remote controls: authorized normal-update delivery — 2026-10-17 UTC

The user asked to update the live plugins instead of installing dev builds. This
**supersedes the earlier remote-feature dev-only publication hold**, not the required
native acceptance record. SRank **0.7.62.0** ([#28](https://github.com/MarshalTitan/SRankSentinel/pull/28))
and Relay **0.5.0.6** ([#11](https://github.com/MarshalTitan/SentinelRelay/pull/11)) are delivered
through the existing permanent Sentinel catalog. Relay's independent per-character
**Allow SRankSentinel remote controls** permission defaults OFF on new and existing profiles.
Existing UI recovery bodies, hunt policy, chat/screenshot behavior and exact Core/UI
0.3.1 pins remain unchanged. Core 0.4.1 stays published without a new release.

Both feature PRs were marked ready after the user's new instruction. Release source:
SRank `8abf63ede74eab3b794da06a1a5e6870506e4c2b`;
Relay `228996970a2b61d9e16578be8fbe8d3a9efe158c` (existing `[publish-live]` trigger).
Final pre-merge CI passed at SRank `a3a939362ddb1b67d8fa72d04a60bf6ca5b50d9d`
and Relay `ab0fc3cf79710ee54ddb1c5cf5d33abf10db4874`; these subsequent changes were
delivery documentation/release notes only. Publication repeats automated tests and
validates public ZIPs before child promotion; child repos never write the central catalog.

Native proof remains pending and must not be relabeled PASS. The initial held versions/
artifact hashes above describe the earlier candidate snapshot. Immediate rollback is
the new permission OFF/save; prior immutable SRank 0.7.56.0 / Relay 0.5.0.5 releases remain.

### Normal publication and integrity evidence

[SRank 0.7.62.0](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.7.62.0),
source `8abf63ede74eab3b794da06a1a5e6870506e4c2b`,
[release run 38998030447](https://github.com/MarshalTitan/SRankSentinel/actions/runs/38998030447).
Public asset metadata SHA256:
`fc80d34253e149a95401d183c58598853832336e9dff85b1ae53ac57e36e6707`.

[Relay 0.5.0.6](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.6),
source `228996970a2b61d9e16578be8fbe8d3a9efe158c`,
[release run 38998043832](https://github.com/MarshalTitan/SentinelRelay/actions/runs/38998043832).
Public asset metadata SHA256:
`41bec3ea51b4cf41414756036c642aaa9df1733ec90dca3dfd0bf0826d3d4619`.

Release workflows repeat their automated suites and download/validate public ZIPs
before authoritative child promotion. These digests were read from GitHub release
metadata, not independently recomputed by the architect. Child and central objects
for both new versions match exactly; six other central objects remain byte-value
equivalent to the prior catalog, including SentinelHunts. Core/UI pins are unchanged.
The final pre-merge checks also passed at
[SRank 38997935074](https://github.com/MarshalTitan/SRankSentinel/actions/runs/38997935074)
and [Relay 38997938930](https://github.com/MarshalTitan/SentinelRelay/actions/runs/38997938930).
This is delivery/automated evidence, not a new native PASS.

## Relay territory-label patch — 2026-10-17 UTC

The user returned successful remote-control evidence and requested map names in replies.
Relay-only 0.5.0.7 uses the existing normal `[publish-live]` path after CI and diff review.
SRank stays 0.7.62.0; no Core release, IPC migration, new permission or catalog entry.
Immutable public ZIP validation precedes child promotion; optional notification is
followed by exact public child/central verification. Preserve the seven other catalog
objects. The user-reported status/reset PASS applies to the prior live pair; publication
of the label patch is not independent native validation of localized name lookup.

Delivery: [Relay PR #12](https://github.com/MarshalTitan/SentinelRelay/pull/12),
merge/release source `2cd747b815de6b4f2d30ac354c0a317c71c946fa`;
[final PR CI 38999806224](https://github.com/MarshalTitan/SentinelRelay/actions/runs/38999806224)
passed 57/57 existing tests and 12/12 remote groups, product build with zero warnings/errors,
exact Core 0.3.1 and installable package validation. Release repeats those checks:
[38999883616](https://github.com/MarshalTitan/SentinelRelay/actions/runs/38999883616).
Published [v0.5.0.7](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.7)
asset `SentinelRelay.zip` metadata SHA256:
`ed7e6946feb6a52aade2b5085d0c80fb9e9e16ce3d054932b1a74d8ba11503af`.
The digest is from GitHub metadata, not independently rehashed by the architect.
Public ZIP/version validation precedes child promotion; exact child/central equality
and all seven unchanged unrelated catalog objects are verified before closing delivery.

Catalog reconciliation [39000020828](https://github.com/MarshalTitan/Sentinel/actions/runs/39000020828)
succeeded at `29246d11657ffadcf658aa4ef18b5bdbe5190f8b`. Exact public child/central
Relay 0.5.0.7 objects match; eight entries remain and the other seven are unchanged.

## Completed handoff UI and Profiles bar delivery — 2026-10-17 UTC

Publish HUD 0.8.5.2, Hub 0.4.0.1 and Profiles 0.2.1.7 independently after their CI and diff
reviews, using normal updates. Either HUD/Hub order is compatible. Profiles retains
manual main dispatch and additionally accepts an explicit main `[publish-live]` marker;
ordinary main commits and PRs never publish. Immutable assets and exact distribution
verification are unchanged.

HUD package CI previously hardcoded 0.8.5.1 and failed the new version correctly.
It now reads the four-part project version for validation/artifact naming, retaining
strict package/version checks. No release checks were bypassed or published assets replaced.
Each release validates its public ZIP before authoritative child promotion, optional
notification, central reconciliation and exact public verification. Preserve all five
unrelated catalog objects and SentinelHunts. No Core/SRank/PvP release accompanies this work.

[Exact PR/CI/source/public asset evidence](TEST_MATRIX.md#releasesource-evidence) records the three immutable releases.
Public child/central objects match all three new versions; eight identities remain and
all five unrelated objects are unchanged. Native display/cleanup observation remains scoped.

## Mount Collection publication — 2026-10-17 UTC

[Hub #12](https://github.com/MarshalTitan/SentinelHub/pull/12), final head `0f2e0a225cdce0b678f13ee44062a4b3e4667e23`, passed [PR CI 39004931436](https://github.com/MarshalTitan/SentinelHub/actions/runs/39004931436): **67 policy groups, 1,364 native UI cases**, zero compiler warnings/errors, installed metadata/package checks and exact Core/UI 0.4.1 bundled bytes. Squash/release source `3c2a5a50dd3bc937bb45ffc648a676eb825f2140` has the exact tested tree.

[Hub v0.5.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.5.0.0), [release workflow 39005065871](https://github.com/MarshalTitan/SentinelHub/actions/runs/39005065871), repeats required validation. Public ZIP validation and public-to-tested-artifact hash equality passed before child promotion. GitHub asset metadata digest: `sha256:81c19e1c92451a03c9b46339aba14caba470bef9df5a8217154aa4a2c62538b4` (metadata read; not independently rehashed by the architect). The immutable prior Hub 0.4.0.1 asset is retained.

This reconciliation copies the authoritative public Hub child object exactly and preserves the other seven catalog objects, including historical SentinelHunts. Strict central CI and the child release's final exact-catalog verification remain required before delivery is closed. No Core/consumer release or native utility change accompanies this module. Native acceptance stays open under [MOUNT_COLLECTION.md](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/MOUNT_COLLECTION.md); source/metadata coverage limits are explicit.

## Mount acquisition enrichment publication — Hub 0.5.1.0, 2026-10-17 UTC

[Hub #13](https://github.com/MarshalTitan/SentinelHub/pull/13), tested head `7851d24e282b3338d1a278871fcc55a457900c61`, [PR validation 39006872306](https://github.com/MarshalTitan/SentinelHub/actions/runs/39006872306) PASS: **75 policy groups, 1364 native UI cases and installable ZIP validation**. Release source `34ca50bebeed0c2367b2c79929505f33f8ec3a27` has the exact tested tree `eaa07764eb834c25a94784a16676d7c5467adfba`. [Hub v0.5.1.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.5.1.0), [normal release workflow 39006972086](https://github.com/MarshalTitan/SentinelHub/actions/runs/39006972086).

Only Hub changes. Product builds use committed resources and make no acquisition API call. A separate source-audit workflow fetched a complete 356-result API response before integration. The source proposal, explicit API reuse permission, exact retrieval timestamp/original-response SHA256 and attribution are recorded in the Hub provenance document; the FFXIV Collect application's MIT license is not substituted for a database grant. Official store title/URL facts and Edelina vendor facts are independently maintained.

Publish immutable versioned assets through the existing validate/publish/distribute path, validate public ZIP/Core/version metadata and compare its SHA with the tested artifact before promotion. Central repo.json must copy the authoritative public Hub 0.5.1.0 child object exactly while preserving the other seven objects. Strict central CI and the release's final exact public-catalog verification remain required. No replacement asset, Core release or native utility change is part of this delivery. Native acquisition/count/token/context acceptance remains pending.

Release asset metadata: SentinelHub.zip, 342201 bytes, `sha256:c29343bb4ef18d7042ec4b857a9ef119b849b3792324375d3c7262edb29f66ba`. This is GitHub's asset digest; the release pipeline independently compares the public ZIP with the tested artifact. Child promotion commit `9dea4ad1d8477eedd35196e38eff7e5a37f2344d` is version 0.5.1.0. The normal catalog reconciliation commit `456828e25ab68e140d668907b9cb52e3d73c5866` already copied that Hub object exactly and preserved the other seven catalog objects. This follow-up updates canonical documentation without rewriting the reconciled catalog.

## Fashion Accessories release — Hub 0.6.0.0, 2026-10-18 UTC

[Hub #14](https://github.com/MarshalTitan/SentinelHub/pull/14), tested head `a5a26e86ec278c8d89c9d07e2fe7beb631dc7213`, [PR CI 39140216877](https://github.com/MarshalTitan/SentinelHub/actions/runs/39140216877) PASS: **87 policy groups, 1648 native UI cases, typed reader fixtures against FFXIVClientStructs 7.57.0.9386 and installable package validation**. Exact-tree release source `6dd61dc9926edd5e1205426ba94d67715085d87e` / tree `72610af673a9f126b0f2cbd70f545d8b1b95ce27`. [Hub v0.6.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.6.0.0), [normal release workflow 39140412825](https://github.com/MarshalTitan/SentinelHub/actions/runs/39140412825).

The source/API/license audit and source proposal preceded import; source-audit workflows cross-checked the complete identity sets against a public Ornament game-sheet view and a permitted FFXIV Collect snapshot. No raw external game-row dataset is shipped. Product build/tests use committed resources and make no acquisition API call. Own unlocks and remote identity data are not persisted/exported. The new native surface is read-only and default-OFF; source definitions are current typed SDK fields, not unmanaged hooks or copied offsets.

Publish through the existing immutable validate/publish/distribute workflow, validate package/version/Core contents and public ZIP versus tested artifact equality, then promote the child. Verify authoritative child repo.json against the central catalog exactly, preserving the other seven entries. All five canonical documents must be reconciled and strict central Windows/Linux distribution checks must pass before delivery closes. Core/UI remain 0.4.1; no utility/Mount catalog/token engine change is part of this release. Supervised Fashion/shared-identification acceptance remains pending.

Publication evidence: `SentinelHub.zip`, 373451 bytes, GitHub asset metadata digest `sha256:978f75867fb6d4d58896b076a6cd7e4b3573f17f795155ad672399873220a11c` (metadata read, not independently rehashed by the architect). The release pipeline validates the public ZIP against the tested artifact. Child promotion commit `9aec4202373bee5e3b10adda35287987c6340b38` publishes version 0.6.0.0. This reconciliation copies that authoritative public Hub object exactly and preserves the other seven catalog entries; it also updates all five canonical documents. Strict PR/post-merge catalog CI and final public-child/central equality are required, with supervised game acceptance still pending.


## Hub 0.7.0.0 — release and scoped acceptance (2026-10-18)

[Hub release](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.7.0.0), source `8e449cd4e75001a277ffdce2ca45e725801f1293`, [release PR #15](https://github.com/MarshalTitan/SentinelHub/pull/15). The final focused gate passed at **16:13 America/Toronto**: the user confirmed compact Anti-AFK with extra text gone, Activity working after reload, and better card spacing at wide/narrow sizes. Earlier responsive-button/pause-removal, Health feedback, Anti-AFK active-check/Off and Inspector menu/accessory/emote results retain their exact scope. Unreported scenarios are not retroactively marked PASS.

Deliver Health/Dependency Doctor, sanitized optional Diagnostics, reviewed Compatibility, passive Mount/Fashion/supported-loop-emote Inspector, and bounded session-only Activity. Candidate barding, global pause and settings backup/restore are omitted. Core/UI remain exactly **0.4.1**; Mount/Fashion data/layout/track/token code and accepted native utility engines are unchanged. No consumer release or new metadata import is included.

Live faults and Activity stay in RAM (64 faults / 200 grouped events); they clear with Hub reload/game close. Startup retires only the earlier exact recent-activity.json. Explicit Export atomically replaces one diagnostics/sentinel-diagnostics.zip; saved preferences and older user exports remain intact. Tight cards preserve canonical padding, both themes, resizing, responsive actions and input behavior. Current engine-free HUD needs no obsolete handoff; older engine-bearing builds retain safeguards.

[Main validation/publication run 39162571980](https://github.com/MarshalTitan/SentinelHub/actions/runs/39162571980) passed 107 policy groups / **1990 native UI cases**, typed ornament/emote fixtures (FFXIVClientStructs 7.57.0.9386), input/collapse/stack and package/exact Core checks, with zero compiler warnings/errors. The publish script validates the downloaded public ZIP and requires its hash to equal the tested main CI artifact. Public asset metadata: SentinelHub.zip, 429065 bytes, SHA256 `7a7ded95f95e5d7fc581f7d64ca4736518c88c6e22fd7f6dfe26e0edc6e8367b` (metadata read; byte equality is pipeline-verified).

Authoritative child promotion commit: `d7549f53fe7b2c0e4104d7c07ad36bd2d4851208`. This reconciliation copies its **exact 0.7.0.0 Hub object** into the central catalog and preserves all seven other entries (eight total). Package publication and child promotion precede central reconciliation; optional notification did not start an immediate central updater, so the normal distribution verifier waits for this catalog update. Strict central validation and Windows/Linux distribution checks are required before merge; the publisher must then observe exact public equality.

The final proving product/UI source was `2a02f29aa48cd5c59b5117e80a0d42cc7489f220`; release preparation `0f54a98383baced01cf99631624d08a1af4e2850` changed six documentation files only and passed PR validation. Merge `8e449cd4e75001a277ffdce2ca45e725801f1293` has exactly the validated preparation tree `10c453f2e7120b5c47da2c028ab644d28bb3bd0d` and triggered one normal [publish-live] pipeline. The immutable release is never replaced. A documentation-only child closeout [PR #16](https://github.com/MarshalTitan/SentinelHub/pull/16) removes stale candidate wording and records live-use instructions without rebuilding/replacing the public asset.

Central [PR #41](https://github.com/MarshalTitan/Sentinel/pull/41) reconciles all five canonical documents and the exact authoritative Hub catalog entry. Recheck child/public central equality and seven-entry preservation after merge; retain strict post-merge catalog checks. Users disable the isolated dev copy, enable/update live Hub through the same custom-repository URL and confirm 0.7.0.0. Configuration remains intact.

## Hub performance and Profiles integration — 2026-10-26

Hub [0.7.1.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.7.1.0) is published from `c820f42c0efd346850ec64fdc592c6fba6dbeec7` ([release PR #18](https://github.com/MarshalTitan/SentinelHub/pull/18), [main CI/publication](https://github.com/MarshalTitan/SentinelHub/actions/runs/40416160899)). Profiles [0.2.1.8](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.1.8) is published from `580d455129553478044a49e7442e0059e621d29d` ([release PR #10](https://github.com/MarshalTitan/SentinelProfiles/pull/10), [publication](https://github.com/MarshalTitan/SentinelProfiles/actions/runs/40415955842)). Profiles was published before Hub. The original feature branches and implementation commits remain preserved; release continuations changed documentation only beyond their tested implementation heads.

Hub passes 114 policy groups, 2,116 UI cases and scheduling/lifecycle fixtures. Profiles passes 20 core tests. Builds and installable-package checks pass. Independently downloaded public ZIPs match GitHub SHA256 digests: Hub `8bb0120ca2826d6b9c09f9ab285742c497748a026e334b3920d51041ee5c4ce3`; Profiles `1796380571d20ed46526b56ad9953caf1fd5c069f220af4ce49750bf1e99cf92`. Every packaged file matches the corresponding main-build CI artifact, and Hub's entire public ZIP is byte-identical to its tested artifact. Core/UI pins remain Hub 0.4.1 and Profiles 0.3.1.

This reconciliation copies the authoritative Hub and Profiles child manifest objects exactly, preserving all six unrelated entries and the permanent installation URL. Release assets are immutable. Live movement/camera, interaction and combined Profiles validation remains **pending**; publication and synthetic measurements do not establish that movement stutter is resolved.

Release notes and PR descriptions use technical scope/validation wording only. Profiles publishes first; Hub follows after the Profiles public ZIP and authoritative child are available. Original draft PRs #9/#17 are superseded by the merged release continuations #10/#18 without modifying their implementation branches. Normal release and distribution checks remain enabled. The first catalog update committed successfully but its public readback timed out during propagation; final source/public equality and successful distribution verification are required before reporting completion. No asset replacement or catalog downgrade is used.

## Hub Treasure Maps publication — 2026-10-27

Hub [0.8.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.0.0) is published from `f425cef4771f5374d139f298d9eb1d390fd4d159` through [PR #19](https://github.com/MarshalTitan/SentinelHub/pull/19) and [normal main validate/publish/distribute run 40577854677](https://github.com/MarshalTitan/SentinelHub/actions/runs/40577854677). The merged tree is identical to the CI-passed release-preparation tree. Main validation passes 124 policy groups, 2,308 enumerated UI cases, lifecycle/thread/event-order and zero-allocation idle guards, build with no warnings/errors, and exact Core/UI 0.4.1/package checks.

The public `SentinelHub.zip` is 468914 bytes; GitHub asset metadata digest `sha256:1cb4e46a635de7d8fc1dbfd53ea1505465438f61c21a72aaa769446db24a3280`. The normal publisher downloaded and validated that public ZIP and required its SHA256 to equal the tested main-build artifact before child promotion. The owning Hub manifest now advertises 0.8.0.0. This reconciliation copies that exact authoritative object centrally and updates all five canonical documents while preserving the seven unrelated catalog objects. No asset replacement, downgrade, consumer migration or additional plugin release is performed. Strict central validation and exact public child/central readback remain the distribution closeout checks.

Treasure Maps remains Off until enabled. Normal live repository updates deliver the release; no separate development installation or manual ZIP testing is required. Native/map/chat and actual gameplay performance remain unverified by automated tests, and no in-game PASS is claimed. [Implementation, API/licensing review and optional game verification](https://github.com/MarshalTitan/SentinelHub/blob/v0.8.0.0/docs/TREASURE_MAPS.md).

## Treasure Maps binding hotfix publication — 2026-10-27

Hub [0.8.0.1](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.0.1) is published from `3d5e5039dfc653d802cd1ceb8f1c74aec12eef14` through [fix PR #20](https://github.com/MarshalTitan/SentinelHub/pull/20) and [main release run 40582926222](https://github.com/MarshalTitan/SentinelHub/actions/runs/40582926222). The merge tree exactly matches the validated PR tree. PR and main validation pass 126 policy groups, the existing 2,308 UI cases, lifecycle/event-order/idle allocation fixtures, build/package checks and exact Core/UI 0.4.1 verification, with zero compiler warnings/errors.

The initial observer selected an unrelated UI helper. The correction verifies the treasure caller's rank/spot/mode setup and the callee argument reads before hooking, using pristine scan bytes and original-address rel32 resolution. Independent offline inspection of game 2026.10.16.0000.0000 identifies one correct caller/handler. This is not represented as observed in-game opening or coordinate/performance acceptance. Queues, preferences, chat actions and prior performance scheduling are unchanged; no extra polling or dependency is introduced.

Public `SentinelHub.zip`: 470115 bytes, GitHub metadata digest `sha256:4eac199ea21ac671e20231825441abee4497ad881eb18acd8fefeca1258263fc`. The normal publisher downloaded/validated the public ZIP and required equality with the tested main CI artifact before Hub child promotion. This reconciliation copies the exact 0.8.0.1 child object, preserves the seven unrelated entries and updates all five canonical documents. Release assets remain immutable; the normal live repository distributes the fix without a separate development installation. Strict central checks and final public equality close distribution.

## Floating Treasure Queue close publication — Hub 0.8.0.2, 2026-10-27

[Hub PR #21](https://github.com/MarshalTitan/SentinelHub/pull/21) publishes [0.8.0.2](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.0.2) from `2f7e67fecd4aa1742650cc084965ad948e978c55` through [main release run 40588067989](https://github.com/MarshalTitan/SentinelHub/actions/runs/40588067989). The merged tree equals the validated PR tree. Main validation passes 126 policy groups, 2,314 UI cases including six real X/Show/Hide flows, dormant/lifecycle/decipher regressions, zero compiler warnings/errors and exact Core/UI 0.4.1/package checks.

The X closure is persisted in PostDraw before the next PreOpenCheck can reopen it; the later OnClose callback is idempotent. The new UI regression fails with the old close path and passes with the fix. Queue contents, saved geometry, previous performance scheduling and the 0.8.0.1 decipher binding are unchanged. There is no new in-game decipher acceptance claim.

Public SentinelHub.zip: 470180 bytes; GitHub asset digest `sha256:4fe00dd9aeb6a7c04768805cfbad101236f41dfbdcf4b696eafce6f47b57be10`. The normal publisher downloaded and validated it against the tested artifact before child promotion. This reconciliation copies the exact Hub 0.8.0.2 child, preserves the seven unrelated entries and updates all five canonical documents. Normal live updates deliver the change; immutable release assets are not replaced. Strict central checks and exact public readback close distribution.

## Treasure queue UI parity publication — Hub 0.8.1.0, 2026-10-28 America/Toronto

[Hub PR #22](https://github.com/MarshalTitan/SentinelHub/pull/22) publishes [0.8.1.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.1.0) from `ec09aff1021d167c6a819483f985621accbbd84b` through [main release run 40794785860](https://github.com/MarshalTitan/SentinelHub/actions/runs/40794785860). The merge tree exactly equals the CI-passed PR tree. Main build has zero warnings/errors; 126 policy groups, 2,434 UI cases, controller order/recovery and existing lifecycle/idle/package/Core checks pass. New coverage includes 96 popup placements and 24 action flows; the former renderer fails the intrinsic popup-width assertion.

Both views now expose every action on every row, including visible Up/Down controls, and the floating window scrolls all unfinished entries. Native intrinsic menu items correct the clipped More popup and retain ImGui's viewport positioning and input/clip isolation. The existing shared controller, persistence, Next Map, Complete/Undo, chat/share behavior, native detection, X close, geometry, settings and Core/UI 0.4.1 are unchanged. No polling or background work is added; synthetic idle measurements are not a new felt-gameplay PASS.

Public SentinelHub.zip is 470501 bytes; GitHub asset digest `sha256:d88b13c89e84c4ad12293b29b3f25499bcf979d10aa0a5b2e8226fce023719aa`. The normal publisher downloaded/validated the public ZIP and required equality with the tested main artifact before promoting the child. This reconciliation copies that exact 0.8.1.0 Hub object, preserves seven unrelated entries and updates all five canonical documents. Normal live plugin updates deliver the release without a development installation or asset replacement. Strict central checks and exact public child/central equality close distribution.


## Treasure queue icons and drag publication — Hub 0.8.1.1, 2026-10-28 America/Toronto

[Hub PR #23](https://github.com/MarshalTitan/SentinelHub/pull/23) publishes [0.8.1.1](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.1.1) from `bbe96a0e5038368ff46a0287df3f9bff145909ed` through [main release run 40800736490](https://github.com/MarshalTitan/SentinelHub/actions/runs/40800736490). The merge tree equals the PR-CI-tested tree. Main build has zero warnings/errors; 127 policy groups, the existing 2,434 UI cases and 12 additional native link/drag flows pass, along with package/Core and dormant-allocation checks.

Both windows use icon-labeled More options and draggable owner/location links. Drops reorder once by source/target identity; no-op/stale/canceled/self drops retain saved data. Existing arrows, exact map flags, Next Map, Complete/Undo, X/Show/Hide, detection, capture, sharing and scheduling remain intact. No in-game rendering or movement PASS is inferred from automated fixtures.

Public SentinelHub.zip: 473105 bytes; GitHub digest `sha256:662302baea5230e9bbf74d5399fa01e6406ab41922015c1521bbf87dfbf0bdd8`. The normal publisher validated the public ZIP and required equality with the tested artifact before promoting the child. This reconciliation copies the exact authoritative 0.8.1.1 Hub object, preserves all seven unrelated objects and updates all five canonical documents. Normal live updates deliver the immutable release; no development installation or replacement asset is needed. Strict central tests and exact public readback close distribution.


## Treasure queue card publication — Hub 0.8.2.0, 2026-10-28 America/Toronto

[Hub PR #24](https://github.com/MarshalTitan/SentinelHub/pull/24) publishes [0.8.2.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.2.0) from `87450897fe2f3088773ca95facd8764002c3f9ef` through [main release run 40805717729](https://github.com/MarshalTitan/SentinelHub/actions/runs/40805717729). Its merge tree equals the PR-CI-tested tree. Main build has zero warnings/errors; 127 policy groups, 2,554 UI cases and exact package/Core checks pass. Coverage includes 144 popup placements, 36 queue action flows, 12 native drag flows and 48 card geometry/color/cache cases across normal/fractional/large font scales. Native draw-data renders were inspected offline; no in-game rendering or movement claim is made.

Both queue views use dark responsive cards, teal accents, blue map links and outlined icon controls. Card presentation and captions are cached while inputs remain unchanged. Existing queue data/actions, X/Show/Hide, native detection, capture/sharing and dormant scheduling are preserved; Core/UI stay 0.4.1.

Public SentinelHub.zip: 480740 bytes; GitHub digest `sha256:da31988dcce297ef77e6337ebacde196680980a075a4d4b79f598f2f6c046bd2`. The normal publisher validates the public ZIP against the tested artifact before child promotion. This reconciliation copies the exact 0.8.2.0 child object and preserves the seven unrelated entries, with all five canonical documents updated. Normal live updates deliver the immutable asset. Strict central checks and exact public child/central readback close distribution.


## Treasure queue Core shell publication — Hub 0.8.2.1, 2026-10-28 America/Toronto

[Hub PR #25](https://github.com/MarshalTitan/SentinelHub/pull/25) publishes [0.8.2.1](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.2.1) from `2f6020306260e483f72b305b34d044cd2db82d3d` through [main release run 40810066014](https://github.com/MarshalTitan/SentinelHub/actions/runs/40810066014). The merge tree equals the PR-CI-tested tree. Main build has zero warnings/errors; 127 policy groups, 2,562 UI cases and package/Core checks pass. Eight new Core shell scenarios exercise actual minimize/expand/X, scaling, geometry/JSON recovery, theme changes, recreated minimized windows, reduced motion and dormant queue reads; existing card/popup/drag/X/Show/Hide coverage remains green.

The floating queue adopts the pinned Core/UI 0.4.1 shell around the unchanged dark rounded cards, teal accents, blue links and responsive icon controls. The new default-false FloatingCollapsed preference preserves expanded geometry; logical/native sizing follows WindowHost's one-scale boundary. No controller, native map/chat adapter, hook, dependency pin or background scheduling change is included. Offline native draw-data inspection is not in-game visual or movement acceptance.

Public SentinelHub.zip: 482197 bytes; GitHub digest `sha256:1459be91f1021537370c101a7420287ef07c88c510f3d01ba989a05394173a03`. The normal publisher validates the public ZIP against the tested artifact before child promotion. This reconciliation copies that exact child object and preserves the seven unrelated entries, updating all five canonical documents. Normal live plugin updates deliver the immutable release. Strict central checks and exact public readback close distribution.

## Coordinated Death Recaps publication — 2026-11-01 America/Toronto

HUD [0.8.9.0](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.9.0) was published first from `eb6073214df5e8fcb7e19f36c262d1f994896c45` through [PR #17](https://github.com/MarshalTitan/SentinelHUD/pull/17) and [main publication 41368182456](https://github.com/MarshalTitan/SentinelHUD/actions/runs/41368182456). Hub [0.9.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.9.0.0) follows from `f9871a86029015e89dc880d6fa7e6408b3efbbeb` through [PR #26](https://github.com/MarshalTitan/SentinelHub/pull/26) and [main validation/publication 41368780923](https://github.com/MarshalTitan/SentinelHub/actions/runs/41368780923). Both merge trees equal their PR-CI-tested trees. Main builds have zero compiler warnings/errors. HUD passes 76 Core, 11 pinned Core UI and 13 native HUD UI groups. Hub passes 138 policies and 2,642 UI cases plus packet/controller/lifecycle/idle fixtures. Core pins remain unchanged.

Public asset metadata: SentinelHUD.zip 441239 bytes, `sha256:eee2ac987b40b398e0743eb9ed412a1db90de92eb78ee5c08a9d009a55df55b2`; SentinelHub.zip 519263 bytes, `sha256:7530a54bea23c3d2c1606175528fefee73d9549e7def45346ea6d1c93bd8e132`. Publishers downloaded and validated public packages before child promotion; Hub additionally requires byte equality with its tested main artifact. Assets remain immutable. This reconciliation copies the exact Hub child object, retains the already-promoted HUD object and preserves the six unrelated entries, updating all five canonical documents. Strict central CI and exact public child/central equality close distribution.

Death Recaps is delivered through the normal live custom-repository channel without a development installation. Direct action details are optional/experimental and off by default. Exact fatal attribution remains unavailable. Actual PvE/PvP capture, native compatibility and movement/camera acceptance remain pending; synthetic tests and offline native rendering do not establish game correctness. [Detailed limits and game procedure](https://github.com/MarshalTitan/SentinelHub/blob/v0.9.0.0/docs/DEATH_RECAPS.md).


## Independent HUD and stable Relay patches — 2026-11-16 America/Toronto

HUD #20 used the existing marked main publisher. Relay #22 used `release-0.5`, based on the published 0.5.0.7 source plus its manifest-only commit; the branch publisher requires an explicit `[publish-live]` push and a 0.5.x.x version. The default branch remains the authoritative child manifest source and the 0.6 development code was not packaged. Both release jobs repeat tests and validate immutable public ZIPs before child promotion and exact central verification. Revalidation can only reuse the identical release source and existing asset.

## Relay keyword maintenance release - 2026-11-21 America/Toronto

[Relay #24](https://github.com/MarshalTitan/SentinelRelay/pull/24) publishes **0.5.0.10** from stable source `22f4ed1a9b9e9d5b418fcc50503460d89759421e`. [Final PR CI](https://github.com/MarshalTitan/SentinelRelay/actions/runs/44958124477) and release-policy checks passed before the explicit stable `[publish-live]` merge. The stable baseline manifest was aligned with the already available 0.5.0.9 entry; the new version was not pre-advertised. [Publisher](https://github.com/MarshalTitan/SentinelRelay/actions/runs/44958239052) repeats tests/build/package checks, publishes the immutable ZIP, validates the public download, then invokes the existing pinned shared distribution action. Public ZIP independently downloaded and verified: SHA-256 `069d35061b5e5f04ccbb029b2f664feb30163ea4904141c00b6d96e8fef8bd26`; manifest version/API/required files and both bundled Core/UI DLLs match the exact vendored packages. Child manifest blob `b3e7283df5a8dca2e58bc98cf63a3613686ca6b3` and central catalog blob `7327d55c3e567148fa0dbd3c08b2b80ebcb47c12` advertise identical Relay 0.5.0.10 entries and all three release URLs. All seven other central entries are unchanged.

[Main #23](https://github.com/MarshalTitan/SentinelRelay/pull/23) separately merged the focused fix without a version bump or publication marker. Core/UI pins, matching/formatter code and all unrelated plugins remain unchanged. Installed-game acceptance is separately pending in TEST_MATRIX.md.

