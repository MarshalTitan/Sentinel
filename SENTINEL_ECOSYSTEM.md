# Sentinel Ecosystem

## One control center, independent plugins

Open **Sentinel Hub** with `/shub`. In Modern 3 Obsidian choose **Dashboard → Customize** to add any registered card, remove it or drag its title to reorder. Up and Down work as alternatives. Choose Standard, Wide, Tall or Large. Preview cannot start a plugin action. Select **Save layout** to persist the changes. Cancel discards the draft.

Start from Home, Crafting, Hunting, Fishing or Daily Tasks. Give a copy a name for a custom layout. Each layout has its own cards, sizes and up to twelve Quick Launch shortcuts. Missing plugins keep their places. Use **Plugins** for installation, integration states and settings. Profiles controls plugin load preferences. Gameplay automation and sharing stay under each plugin's own controls.

Hub registration, a meaningful status card, Quick Launch, dependency monitoring, direct settings access, Profiles compatibility, useful optional integrations and independent operation are mandatory for every existing and future plugin. See the [shared interface](ARCHITECTURE.md) and [release checks](RELEASE_PROCESS.md).

### Production, collections and multiple clients

| Open | Start here | Limits |
| --- | --- | --- |
| [Roster](https://github.com/MarshalTitan/SentinelRoster) `/sroster` | Review local characters, wealth, jobs, stock, resets and ventures. Use privacy mode for shared screens. | Clients share observations under one Windows user account. Local snapshots are plaintext. Offline readings show their age. Gil deltas include transfers. |
| [Workshop](https://github.com/MarshalTitan/SentinelWorkshop) `/sworkshop` | Preview an order and material reservations. Configure limits, select acquisition routes and supervise the first order. Stop with `/sworkshop stop`. | Automatic synthesis requires a supported inn. The bundled Raphael worker supports ordinary recipes. Select retainers, split oversized stacks and reach farming areas manually. |
| [Exchange](https://github.com/MarshalTitan/SentinelExchange) `/sexchange` | Check balances, unlocks, costs and caps. Open the vendor or appraiser and review the proposed transaction. | Workshop requests require individual review. Mixed costs, uncertain stock and unsupported menus require manual handling. |
| [Glamour](https://github.com/MarshalTitan/SentinelGlamour) `/sglamour` | Inspect outfit ownership, plan missing pieces and try on supported items. | Revisit the relevant storage to refresh it. Optional FFXIV Collect enrichment requires network access and noncommercial use. |
| [Atlas](https://github.com/MarshalTitan/SentinelAtlas) `/satlas` | Browse territories, toggle map layers, pin objectives and compare shared gaps. | Unknown and reference entries stay separate from verified completion. Both friends must enable sharing for the matching collection and Atlas. |

No hosted service is required for these five plugins to run independently. Duo's live comparison is optional. A shared computer account can read local Roster snapshots even when the display uses aliases.

## Seven tracking and sharing companions

Use `/xlplugins` to install or update through the [Sentinel catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json). Every plugin has its own release, preferences and command. You can use these seven without Hub. None sends telemetry or requires a hosted account. Local configuration, exported files and clipboard history still need protection.

### Track rewards and reset cycles

- [Spoils](https://github.com/MarshalTitan/SentinelSpoils) can read a hint from the Hub map queue. Review observations in `/sspoils review`. Confirm owners, portal outcomes, progress, recipients and prices before splitting the pool. Copying the anonymous recap leaves posting up to you.
- [Farms](https://github.com/MarshalTitan/SentinelFarms) tracks the armed duty. Keep unknown times out of clear averages. Review item observations and exchange requirements. Optional companion readings never change Goals, Duo or Inventory.
- [Reset](https://github.com/MarshalTitan/SentinelReset) combines game readings, optional duty counters and manual checklists per character. Check the source and cycle before claiming a reward. Toggle the floating tracker with `/sreset overlay`.

In `/shub` open **Dashboard → Customize** to pin any of these cards or assign one of twelve Quick Launch slots. Existing layouts are retained.

### Investigate a problem with Rewind

Open `/srewind` and choose the sources and retention in **Recording**. After a problem, select **Capture Issue** or use `/srewind capture 5`. The available ranges are 1, 5, 10, 15 and 30 minutes, limited by what remains in memory. Review the frozen timeline before selecting **Export ZIP**. The saved report covers every recorded category in the selected interval, even if the timeline is filtered.

The ZIP contains a chronological report, structured events, recording settings, timing summaries, plugin versions and dependency observations. The optional image shows the sanitized Rewind timeline panel. Preview and approve it for each capture. The recorder excludes chat, raw logs, coordinates and character names. Timestamps, territory numbers and plugin lists can still identify play patterns. Share a reviewed report yourself. **Clear memory** and logout leave previously exported files on disk.

### Connect with friends in Duo

1. Both players open `/sduo add` on the characters they want to use. Leave the prefilled [Sentinel relay](https://github.com/MarshalTitan/SentinelDuo/tree/main/relay) in place. Choose a local nickname.
2. One player creates an invite and sends the code privately. The other enters it, checks the relay address and accepts within ten minutes. Keep both clients online until paired.
3. Select each friend in **Friends**. Availability is visible after pairing. Gameplay fields start off. Choose the fields that person should receive. To share aggregate Goals or Reset counts, also enable their local sharing switches in **Tracking** or **Customize**.
4. Use **Together** to compare progress. Busy keeps sharing. Unavailable withdraws information when delivered. Offline closes the link and leaves last-known data visible. Disconnect deletes the local credential and requires a new invite. An offline partner may still need to remove their copy.

The hosted relay can take time to wake. Both players must be connected to exchange changes. Up to 16 friendships per character reconnect automatically. Live credentials and received live data use Windows user protection. Protect local configurations and clipboard history. No account or game identifier is needed to find a partner.

The separate **Snapshots** page (`/sduo share`) still supports manual encrypted clipboard exchanges. Accepted manual data can remain in local configuration in plaintext. Clear any unwanted snapshot on both computers. See [Duo's setup and privacy guide](https://github.com/MarshalTitan/SentinelDuo#add-a-friend).

### See what Reset counted

Select **Confirmed** or **History** to distinguish active completions from archived ones. A unique activity contributes at most once in its current cycle. Grand Company and Cactpot tasks have their own boundaries. An unchanged weekly objective survives a daily rollover. Use `/sreset refresh` to request fresh available readings. An explicit correction takes precedence for that cycle until automatic readings are resumed.

The [Reset guide](https://github.com/MarshalTitan/SentinelReset#how-confirmation-works) explains which readings require opening an in-game window, observing a result or confirming a reward yourself.

### Track progress with Goals

Open `/sgoals achievements`, search by name, reward or requirement and choose **Add to Goals**. A numerical reading establishes a baseline. Gains start with the next increase. A confirmed unlock can lack a numerical counter. If a count is unavailable, select the achievement in the game, close its window and choose **Read** while idle. History groups observed changes by UTC day, including changes first seen after an absence. See the [watchlist guide](https://github.com/MarshalTitan/SentinelGoals#achievement-watchlist).

Open `/sgoals` and select **New goal**. Set a target, priority and optional deadline. Pin favorites, inspect gains and archive completed goals. Use `/sgoals overlay` for the compact tracker. To display up to two pins in HUD, enable **Tracking → Share pins with Sentinel HUD** in Goals and enable pinned goals in HUD's **General** settings.

| Source | What a gain means |
| --- | --- |
| Game | Changes in known unlocks, job levels, rod fishing logs or achievements. Open Achievements in game to load its data. Achievements show numerical progress when the game supplies a matching counter. |
| Local | New personal S or A rank credits, completed battleleves, completed duties including PvP losses, or entries added to the Hub treasure map queue. The queue counter measures additions even if the map is never completed. |
| Manual | A baseline and adjustments you enter yourself. Use this for unsupported counters such as PvP series experience. |

Local counters start at zero and require an active goal and a loaded event source. Past or missed events cannot be recovered. Game-derived goals keep the last saved reading while waiting for fresh data.

Daily, weekly and monthly gains follow UTC, with weeks starting Monday. Lifetime gain starts from the goal's baseline. Estimated dates depend on recent progress. Assign two unfinished goals to the same activity to see a possible overlap. Scheduler can supply the next Big Fish window and reservation state. Without a usable forecast, check your plans before starting. Suggestions never queue or start activities.

### Check bags and supplies with Inventory

Open `/sinventory search` to compare quantities by location and quality. Observe main bags, equipped gear, Armoury Chest, supported currency and crystal containers, saddlebags and retainer storage. Manually open each saddlebag and retainer. Recheck cached observations whenever you move a stack. Clear remembered storage if a retainer is replaced, because remembered retainers use numbered roster slots.

Use **Review** to inspect the reason for a possible sale, desynthesis, expert delivery or market listing. Categories can overlap. Market eligibility provides no sale price. Protect favorites and any progression or glamour items you value. Automatic protection depends on available data and cannot recognize every future relic ingredient. Inventory never sells, discards, transfers, desynthesizes or submits items. A protection affects Inventory's suggestions only.

Under `/sinventory supplies`, set a positive minimum for a category or specific item. Minima and protection rules apply across characters. Observed storage is separated by character. Enable **Share warnings with Hub Readiness** for low supplies on Hub's Readiness, Treasure Maps and Plugins pages and warnings on selected launch shortcuts. Carried supply counts exclude remembered storage.

### Optional Hub cards

In `/shub`, open **Plugins** to see installation and load state. The **Up next** card shows whole minutes to Scheduler’s next Big Fish window, **Open**, **Busy** or **Unavailable**. In Obsidian, add a companion card to the dashboard to open the plugin or review its summary. Rewind shows issue counts and a capture action. Duo exposes availability and a suggested activity only if you enable its local sharing option. Goals displays up to two pinned counters without custom labels. Inventory reports free slots, cleanup candidates and low supply counts. Turning off detailed supply warnings leaves the aggregate Inventory card available.

## Earlier Obsidian rollout across 16 plugins

On dependency pages, emerald means loaded, red identifies an unmet requirement for the active configuration and neutral means optional or unknown. Read the text for operational readiness. One usable announcement provider satisfies S Rank. Full Combat Assist adds BossMod and the chosen rotation provider only when enabled. In Profiles, the live status stays distinct from the requested state.

Use the header slider in Hub's floating windows, including Treasure Maps, and the Goals and Reset trackers. Minimize retains the tracker contents. The Hub queue background and individual card opacity remain separate.

Each plugin bundles its compatible SentinelCore libraries and runs independently. New installs start in Modern 3 / Obsidian. Existing theme choices persist. Choose Modern 2 or adjust Obsidian text size in each plugin's appearance settings. Train retains its other Glasswork themes.

In Hub, open **Dashboard → Customize → Add a card** to pin destinations including More pages. Rearrange or remove cards, choose up to twelve Quick Launch links, then select **Preview** and **Save layout**. **Cancel** discards the draft. **Reset layout** restores the original four widgets and shortcuts when saved. Zone and hunt artwork ships in the owning plugin's normal update and can be switched off. See [release and rollback versions](RELEASE_PROCESS.md).

## Earlier releases and acceptance records

The entries below describe the scope at the time of each release. Use the [current release table](RELEASE_PROCESS.md) for installation and upgrade decisions.

## Modern 3 Obsidian, 18 December 2026

[Hub 0.12.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.12.0.0) and [S Rank 0.8.0.0](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.8.0.0) ship the first Obsidian dashboards. Both plugins remain independent. Select Modern 3 / Obsidian under Appearance in Hub or Theme in S Rank. Existing theme choices stay in place. New installations default to Obsidian. More in Hub and Hunt controls in S Rank retain access to the rest of each plugin.

## Sentinel Hub 0.11.0.2

Open `/shub` and expand **Readiness → Character checks**. Each automatic action starts off and works independently of its reminder. Choose equipped Repair All, materia extraction, an inventory meal or Main Tank stance recovery. Extraction defaults to 10 idle seconds in a sanctuary and leaves the extraction list closed. The panel shows the slot and reason for a failed extraction. Opening saddlebag storage requires a separate choice. [Settings and operating limits](https://github.com/MarshalTitan/SentinelHub/blob/v0.11.0.2/docs/READINESS_COLLECTIONS.md) cover material costs, fishing and interrupted transfers.

## Compact UI releases

| Component | Version |
|---|---|
| [SentinelCore](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.4.1.8) | 0.4.1.8 |
| [S Rank Sentinel](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.7.82.3) | 0.7.82.3 |
| [Classy Sentinel](https://github.com/MarshalTitan/ClassySentinel/releases/tag/v0.8.6.7) | 0.8.6.7 |
| [Sentinel Profiles](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.1.21) | 0.2.1.21 |
| [Sentinel Relay](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.16) | 0.5.0.16 |
| [Sentinel HUD](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.9.12) | 0.8.9.12 |
| [Sentinel Hub](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.10.0.6) | 0.10.0.6 |
| [Sentinel Train](https://github.com/MarshalTitan/SentinelTrain-Releases/releases/tag/v0.1.0.6) | 0.1.0.6 |
| [Sentinel Leves](https://github.com/MarshalTitan/SentinelLeves/releases/tag/v0.1.0.3) | 0.1.0.3 |
| [Sentinel Scheduler](https://github.com/MarshalTitan/Sentinel/releases/tag/v0.1.1.1) | 0.1.1.1 |

Drag the main window’s opacity slider or Ctrl+click it, enter a whole percentage from 20 to 100, and press Enter. Each plugin saves its own value. The canvas and passive settings panels follow the slider. Buttons, switches, dropdowns, menu options and text lose half as much opacity. A 20% background keeps controls at 60% of their normal opacity. Gameplay overlays retain their own settings.

S Rank Sentinel loads its bundled installer crest in the header. Loaded plugin cards use a rounded green badge. Hub uses the same card layout for Leves as for the other plugins. Profiles and HUD have narrower secondary panes.

The [current catalog](repo.json) owns live versions. See the [test matrix](TEST_MATRIX.md) for the in-game checklist.

> NAVIGATION DELIVERY - 27 November 2026: shared Modern presentation and the focused SRank panel polish are published in Core 0.4.1.3, SRank 0.7.79.0, HUD 0.8.9.7, Hub 0.9.0.5, Profiles 0.2.1.17, Classy 0.8.6.3 and Relay stable 0.5.0.12. Gameplay/services remain unchanged; native automated UI validation is distinct from in-game acceptance. See [versions, scope and validation](docs/NAVIGATION_POLISH.md).

> CURRENT SUPPORT OVERRIDE - 21 November 2026: PvPSentinel, SentinelHunts, SentinelRemote and MinionFrontline are retired and unsupported. Older dated versions, procedures and acceptance records below are historical evidence, not installation or future-publication instructions. See [retirement status](docs/RETIREMENTS.md). Existing supported plugin behavior and Relay remote capabilities are preserved.

Retirement inventory verified **2026-11-21 America/Toronto**; prior coordinated Death Recaps evidence is dated **2026-11-01 America/Toronto**; earlier dated gameplay evidence retains its original scope. This is the coordination index; [Architecture](ARCHITECTURE.md), [Roadmap](ROADMAP.md), [Release process](RELEASE_PROCESS.md), and [Test matrix](TEST_MATRIX.md) own their respective detail.

## Operating agreement and evidence

The user steers priorities and performs in-game acceptance. The architect coordinates the entire ecosystem and carries routine implementation, automated testing, PR creation/merge, release and catalog verification through automatically within the agreed scope. Stop only for destructive ambiguity, unavailable permissions, or required in-game validation; continue independent work that is not blocked. Use cloud execution/GitHub for routine work; use the user's PC only when live game access or testing requires it. Preserve independent plugin repositories, existing behavior, configurations, identities, and explicit opt-ins unless the user explicitly requests the change.

A live-test result is authorization to resume the current engineering phase automatically: classify evidence, reconcile canonical records, implement the next source-supported change, test/review/fix, advance routine PR/release/catalog work and prepare the next proving build. Do not wait for another “proceed”. Stop only at real FFXIV validation, product-direction conflict, destructive/irreversible ambiguity or unresolved credentials/permissions. Every FFXIV gate names the exact build/download, settings/commands, shortest procedure, PASS behavior, required evidence and rollback. Maintain the active queue in ROADMAP.md; independent low-risk work may continue while a human test is pending, in separate PRs/builds that cannot invalidate that test.

Break work into reviewable stages: verify current source/releases and evidence; define the narrow change and compatibility constraints; implement and run relevant automated checks; obtain required in-game acceptance; publish and verify child/central manifests; reconcile these five documents. Keep published functionality, implemented candidates, planned work, reported issues and pending validation distinct. Update the applicable documents whenever verified reality changes during ecosystem work; record blockers with the exact evidence or decision needed.

**Published** means an accessible release/catalog artifact, not proof of in-game correctness. **Implemented** means inspected source; **planned** means work still to do; **reported issue** means user evidence without a verified current-build closure; **unverified** means evidence is missing. Source-of-truth order: live repository source; published releases/assets; live workflows/manifests; canonical ecosystem Markdown; current active chats; historical chats. Resolve source-versus-release differences explicitly; an implemented head is not automatically a published binary.

The user confirmed Hub/Trains scope and the broad execution order on 2026-10-06 America/Toronto; those decisions are recorded in [Roadmap](ROADMAP.md). Earlier incomplete chat retrieval no longer blocks this scope.

## Verified inventory

All six supported plugins bundle compatible Core/UI **0.4.1.3**. This is shared UI adoption; the separate SRank shared-movement proving branch remains gated and unmerged. The catalog contains six supported installable identities.

| Component | Published identity | Responsibility and current boundary |
|---|---|---|
| SentinelCore | [v0.4.1.3](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.4.1.3); NuGet 0.4.1.3 | Shared Modern presentation and existing library APIs; all supported consumers bundle this compatible release. Movement adoption remains independently gated. No installed Core plugin/catalog entry. |
| Central Sentinel | [current catalog](https://github.com/MarshalTitan/Sentinel/blob/main/repo.json) | Approved registry, deterministic aggregation, validation, last-known-good fallback and automated reconciliation. |
| SRankSentinel | [v0.7.79.0](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.7.79.0) (prerelease) | S/SS report intake, same-DC queue/travel, safe parking, one gated tag, positive kill evidence and recovery; companion/history UI. |
| SentinelHUD | [v0.8.9.7](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.9.7) | Visual HUD, existing encounter features and live Targeting Me Counter; bounded deaths-only v1 history for Hub reuses its scan. Currency Tracker preserves saved selections on reload. Utility engines remain in Hub. |
| ClassySentinel | [v0.8.6.3](https://github.com/MarshalTitan/ClassySentinel/releases/tag/v0.8.6.3) (prerelease) | Exact gear-set launcher, dynamic job classification, multiple sets and scoped controller capture. |
| SentinelProfiles | [v0.2.1.17](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.1.17) (prerelease) | Manual three-state profiles, drift/server-info reporting and cached versioned Hub overview with guarded open-only action. Apply/restart semantics remain unchanged; shared Core/UI 0.4.1.3 presentation is adopted; combined live validation pending. |
| SentinelRelay | [v0.5.0.12](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.12) | Per-character webhooks, authorized replies, hunt rewards, opt-in game-window screenshots and SRank recovery controls. Keyword rules independently monitor their saved channels, with one delivery/ping and expandable saved-channel summaries. Stable 0.5 source; unreleased mobile work is excluded. |
| Sentinel Hub | [v0.9.0.5](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.9.0.5) beta | Optional control center with Profiles, utilities, collections/inspection, Treasure Maps and local Death Recaps. Duty snapshots are enabled; experimental direct action capture stays Off. Targeter evidence is separate from damage. Previous performance behaviour is preserved; shared Core/UI 0.4.1.3 presentation is adopted; actual game validation remains pending. |
| Sentinel Trains | Planned; scope confirmed | Independent A-rank train automation consuming future shared navigation; does not replace SRankSentinel. |

GitHub's stable-only latest-release endpoint returned 404 for SRank, Classy and Profiles; release lists and exact catalog tags verified their prereleases instead. Never interpret that 404 as “unpublished.”

## Important reconciliations

- The current shared presentation release is **0.4.1.3**, tag **v0.4.1.3**, source `0d59460cc592f1589600e11e4e9e04478667b629`. UI package SHA-256: `e24369d5736eb3c10939de6c1e3f7565c06b34943a98dce4df9ec84a9662189c`. Consumer CI downloads and verifies immutable packages and locked SHA-512 values; release workflows verify packaged assemblies. Earlier 0.3.1 references below are dated engineering records.
- SRank source includes direct Faloop integration as well as HuntAlerts/Sonar despite older introductory descriptions. Personal reward credit is distinct from report/tag/kill evidence; [Plugin.History.cs](https://github.com/MarshalTitan/SRankSentinel/blob/0731a00e9186ec916718e6c031d4f0b163a6a3e6/Plugin.History.cs) gates receipt matching and enabled-expansion recording.
- Historical, retired PvPSentinel [readiness code](https://github.com/MarshalTitan/PvPSentinel/blob/d47e8b7429c135fec2976c1e980175f33787c4f3/Strategy/FrontlinePilotReadiness.cs) permits travel with responsive, loaded RSR even when its mode reports Off. Generic external/native modes do not satisfy the current automatic-pilot connection gate. Queue/requeue remains disabled.
- Relay's earlier hosted-service/slash-command architecture is superseded. Its prefixes are ordinary Discord messages polled by the plugin, not registered application commands.
- HUD/Classy/Profiles Modern minimize/restore and Classy controller behavior passed the user's 2026-10-06 report. Do not extend that acceptance to untested consumers or all full-game restart semantics.

## Historical gameplay source audit

These are source snapshots, not a claim that every head is a release tag target; release workflows can add manifest-only commits.

- [Sentinel `1f703528c428`](https://github.com/MarshalTitan/Sentinel/commit/1f703528c428fc993945aafb85a27bdd0742932e)
- [SentinelCore `300703b360a5`](https://github.com/MarshalTitan/SentinelCore/commit/300703b360a58fb4b73bf7675d31fe8cab4614cd)
- [SRankSentinel `0731a00e9186`](https://github.com/MarshalTitan/SRankSentinel/commit/0731a00e9186ec916718e6c031d4f0b163a6a3e6)
- [PvPSentinel `d47e8b7429c1`](https://github.com/MarshalTitan/PvPSentinel/commit/d47e8b7429c135fec2976c1e980175f33787c4f3)
- [SentinelHUD `e7d53978a282`](https://github.com/MarshalTitan/SentinelHUD/commit/e7d53978a2821ffc4cb6613de4b92511caad415d)
- [ClassySentinel `8763b77a1f8b`](https://github.com/MarshalTitan/ClassySentinel/commit/8763b77a1f8b8fcc4a01845d108715b4431565d7)
- [SentinelProfiles `23610575f0a9`](https://github.com/MarshalTitan/SentinelProfiles/commit/23610575f0a9f20a31f003866cfcb60ea1b4caf8)
- [SentinelRelay `d2401031bd20`](https://github.com/MarshalTitan/SentinelRelay/commit/d2401031bd20430c37d2bc0d64a98aa17c157954)

## Historical release-infrastructure phase completed

Phase 1 merged in all six child repositories; see [release process](RELEASE_PROCESS.md) and [audit/evidence](docs/RELEASE_INFRASTRUCTURE_AUDIT.md). One pinned CI action in Sentinel maintains child manifests and verifies exact public distribution with optional notification. This introduces no runtime plugin coupling. Classy PR publication and asset replacement were removed; SentinelHunts now has a complete child-manifest path. Published plugin versions and all seven catalog entries were unchanged by Phase 1. Core subsequently advanced to 0.4.0 for isolated Phase 3 foundations.

## Phase 2 live evidence and Phase 3 readiness

The user's 2026-10-06 22:40 America/Toronto report is recorded in [current-build acceptance](TEST_MATRIX.md#current-build-supervised-acceptance). Reported passes: HUD/Classy/Profiles minimize/restore, Classy controller behavior, HUD submarine skipping, and SRank 0.7.54.0 ordinary mount/travel/fluid flight/configured-% tag/reward-wait/return. Exceptions: Profiles PROFILE ACTIONS clipping and ambiguous full-game-restart behavior, SRank history height and away/sideways facing. Narrower responsive UI widths are requested. PvP 0.3.1.23 was not tested; unrelated HUD choices/rewards and exceptional hunt recovery remain open. Screenshots were inaccessible; the written report is the evidence, with its version/context limits recorded.

**Phase 3 foundations are published; consumer adoption remains gated.** Core 0.4.1.0 adds opt-in bounded landing after [PR #4](https://github.com/MarshalTitan/SentinelCore/pull/4), retaining operation ownership until stable physical ground evidence or failure. [SRank PR #25](https://github.com/MarshalTitan/SRankSentinel/pull/25) prepares **0.7.61.0**, commit `5e23d52bd750ecbef74d9b0f9ba80c879aee135e`, with exact bundled Core 0.4.1 packages. It remains unmerged/unpublished; public comparison and rollback remain **0.7.54.0**. The 0.7.59.0 probe passed readiness/mount/takeoff/pathfinding/following and user-reported flight cancellation/replacement; 0.7.60.0 now has a scoped physical landing/cancellation/resume PASS: human unmount/landing plus an inspected Landing → Arrived/GroundConfirmed replacement excerpt. No repeated probe is required. The next gate is actual ordinary-hunt approved protected flight followed by unchanged safe landing/tag/kill/return in 0.7.61.0. PvP baseline/migration and UI/facing work remain separate. See [Phase 3 evidence](docs/NAVIGATION_FOUNDATION.md).

Refresh the inventory, outstanding evidence and test results together when a release changes behavior. Do not copy “passed” counts from chat into current acceptance records.


Independent live-state reconciliation at **2026-10-07 16:05 UTC**: [Profiles PR #2](https://github.com/MarshalTitan/SentinelProfiles/pull/2), source `291c3e777f7839463e4ac925ea72135f3e40b71d`, published [0.2.1.3](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.1.3). Inspected UI source adds scrollable actions/editor, measured state-control reflow and a 680-logical-pixel minimum in both themes; profile/restart semantics are unchanged. Published asset metadata SHA256 `39695578453ab4ea1a345fdf541fe4e586c9b54982ec3b7f50a49e9e2c771aab` was read, not independently rehashed. Child/central manifest objects match. This is separate from navigation: its [visual/controller acceptance](https://github.com/MarshalTitan/SentinelProfiles/blob/291c3e777f7839463e4ac925ea72135f3e40b71d/docs/UI_VALIDATION.md) remains pending and is not part of the SRank proving procedure. Earlier dated 0.2.1.2 baseline reports remain historical.

## Sentinel Hub MVP — 2026-10-16 UTC

The explicit Hub build request reprioritized the previously deferred control center. **SentinelHub 0.1.0.0 beta** is now published and cataloged from its independent repository; [source/acceptance](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/ACCEPTANCE.md), [release](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.1.0.0).

Implemented: Core Modern/Classic shell, Dashboard, Plugins, Dependencies, Profiles status foundation, inactive Utilities plans, sanitized Hub diagnostics export, Appearance/About and fixed safe consumer settings commands. Installed/loaded/version state comes from public Dalamud discovery. Verified read-only probes cover MappingTheRealm, Lifestream, RotationSolverReborn and Splatoon. Loaded, responding, mesh-ready and consumer gameplay readiness are deliberately distinct.

**Known limits:** selected/last-applied profile, drift, consumer faults, Relay connection and updates remain unavailable/not queried where no safe public contract exists. No private config/reflection, profile application, game hooks or HUD utility migration is introduced. HUD still owns Anti-AFK/Quest Convenience; camera and visual presentation remain in HUD. Hub absence does not disable any consumer.

Hub alone bundles Core/UI **0.4.1** (published tag/source verified); the six prior plugin projects retain their own 0.3.1 UI pins. Latest public catalog versions inspected for this task are SRank **0.7.56.0**, Profiles **0.2.1.6**, and the other five previous entries unchanged. This publication adds the eighth entry and does not recertify any dated gameplay evidence. PR #25 remains open at `5e23d52bd750ecbef74d9b0f9ba80c879aee135e`; no navigation gate is advanced.

Automated validation and exact release/catalog verification are recorded in [Test matrix](TEST_MATRIX.md#sentinel-hub-mvp--2026-10-16-utc). **In-game acceptance pending.** Next recommended utility is default-OFF Anti-AFK, after dashboard acceptance and explicit single-owner transition design.

## Anti-AFK migration and Hub corrections — 2026-10-16 UTC

The user reported that Hub looks good, retired Sentinel Hunts as a test build for Hub inventory, and authorized migration. This is visual acceptance, not a separately confirmed pass of every MVP check.

Hub **0.2.0.0** removes Sentinel Hunts from its inventory/dependency uses and repairs the installed icon metadata. Cloud audit of the public 0.1 ZIP confirmed its installed manifest lacked IconUrl; the PNG itself was valid. The historical SentinelHunts catalog identity is not removed by this Dashboard-scoped request.

Hub now has an isolated **default-OFF Anti-AFK** engine with explicit optional preference import. HUD **0.8.4.6** retains its engine, saved setting and schema, adding only an optional ownership bridge. Absent/old Hub preserves HUD behavior. A compatible loaded HUD must acknowledge a fresh short claim before Hub writes; legacy/unknown installed HUD blocks Hub. Disable/logout/unload stops Hub's writer before release; HUD retains rollback ownership.

**Supervised Anti-AFK acceptance is pending.** No HUD cleanup, Quest Convenience/submarine/reward migration, camera change or latency engine is included. After the replacement passes the [exact live gate](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/ANTI_AFK_MIGRATION.md), continue the next separate migration under the operating agreement.

## Quest Convenience proving and Anti-AFK PASS — 2026-10-16 UTC

The user replied PASS at **2026-10-16 00:46 America/Toronto** to the latest four-step Anti-AFK checklist: Hub Active/HUD Managed, module OFF returns the retained HUD setting, Hub reload restores ownership, and idle beyond the configured automatic-away interval. The instruction referenced Hub **0.2.0.0** / HUD **0.8.4.6**; versions were not independently restated or inspected in the PASS reply. This closes that scoped supervised gate. It does not certify unreported original checklist cases, independent native instrumentation, all logout/dual-plugin reload races or all future builds. Anti-AFK source/settings are unchanged by Quest migration.

Published/cataloged **Hub 0.3.0.0** and **HUD 0.8.4.7** begin the next independent utility transition. Quest master and subfeatures default OFF/Manual on upgrade; explicit import copies only three public quest preferences and preserves HUD's original values. Loaded compatible HUD must synchronously suspend/acknowledge before Hub acts; installed legacy/unknown HUD blocks Hub. Pending confirmations/rewards clear on handoff, option change, logout/unload or native fault. Ordinary choices remain manual. The accepted submarine/base-addon fix and reward modes/fallbacks are preserved by complete source comparison.

**Quest native acceptance is pending** under [the exact gate](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/QUEST_CONVENIENCE_MIGRATION.md); report the reward mode and any untested scenario. HUD retains both original engines/settings for rollback. No cleanup, latency, camera, visual, hunt, PvP or Core package migration is included.

Source/publication/test evidence is recorded in RELEASE_PROCESS.md and TEST_MATRIX.md. The central candidate copies the two authoritative validated child objects exactly; all six unrelated catalog entries remain unchanged.

## Quest PASS and HUD utility cleanup — 2026-10-16 UTC

The user replied **PASS** at **2026-10-16 01:08 America/Toronto** to the latest Quest Convenience checklist: ordinary dialogue/manual choices, cutscene skipping, manual and chosen automatic rewards, and off/reload ownership behavior. The instruction identified **Hub 0.3.0.0 / HUD 0.8.4.7**; versions were not independently restated. Reward mode was not named and submarine was not separately confirmed. This closes that scoped replacement gate; it does not certify all modes, all original checklist cases, logout/dual-reload races or unreported scenarios. Accepted Hub native code and saved settings are unchanged by cleanup.

**Hub 0.3.1.0 / HUD 0.8.5.1** form the separate utility cleanup stage. HUD removes the Anti-AFK and Quest native services, framework call sites and action controls; its Convenience page shows retained preferences for explicit import. Schema 12, original preference values and v1 IPC import/claim/release contracts remain. Claims validate compatible requesting Hub and bounded tokens but have no native action callback. Hub changes only ownership guidance, metadata and compatibility tests; accepted engine/controller/configuration code and Core/UI pins (Hub 0.4.1, HUD 0.3.1) are unchanged. Camera/visual modules and six unrelated catalog identities remain unchanged.

**Cleanup in-game acceptance is pending.** [Exact procedure and rollback](https://github.com/MarshalTitan/SentinelHUD/blob/main/docs/UTILITY_CLEANUP.md): confirm versions/settings and HUD's migration notice; with Hub utilities enabled prove ordinary text/manual choice; turn utilities OFF and verify manual dialogue/no increasing Hub check counter after 35 seconds; disable Hub while HUD/camera continue working, then re-enable/restore options and reload HUD once. With HUD 0.8.5.0, disabling Hub leaves utility actions OFF instead of resuming old HUD engines. Rollback: turn Hub utilities OFF before restoring HUD 0.8.4.7 and review its retained old preferences. Do not repeat the prior full idle/cutscene/reward checklist for this structural cleanup.

Metadata correction: HUD **0.8.5.0** removed the native engines, but distribution inspection caught stale separate installed/catalog descriptions. **0.8.5.1** corrects those descriptions without changing runtime code or replacing the immutable 0.8.5.0 asset. Package validation now requires exact project/template/catalog/packaged description agreement. The final cleanup test pair uses Hub 0.3.1.0 and HUD 0.8.5.1.

## Cleanup PASS and live/dev inventory correction — 2026-10-16 UTC

The user replied **PASS** at **2026-10-16 01:38 America/Toronto** to the four-step utility-cleanup checklist for the preceding instructed pair **Hub 0.3.1.0 / HUD 0.8.5.1**: settings retained, Hub dialogue/manual choices, both modules Off with unchanged Anti-AFK counter, and HUD/camera independence plus Hub re-enable/HUD reload. Versions were not separately restated in the reply. This closes that scoped cleanup gate. The same message reports a separate Hub Plugins inventory defect: the SRank development copy's version was shown instead of installed live **0.7.56.0**. This does not recertify unreported earlier reward modes/submarine scenarios or navigation gates.

**Hub 0.3.1.1** corrects component inventory selection. Dalamud's public IsDev and effective Version identify instances; when both copies exist, the non-dev installation supplies version, load/restriction state and fresh settings-button eligibility regardless of enumeration order. A dev-only installation remains visible with an explicit development label. Versions are read from the selected installation, not hardcoded to 0.7.56.0 or inferred from the remote catalog. Dependency lookup/probes, utility controllers/native algorithms/settings, Core/UI pins, HUD and all SRank source/binaries remain unchanged.

The focused [inventory check](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/LIVE_DEV_DISCOVERY.md) remains: update Hub to 0.3.1.1, /shub → Dashboard → Refresh inventory, then Plugins; with live SRank 0.7.56.0 and dev both installed, expect **0.7.56.0 / Installation: live** and the live loaded/not-loaded state. Dashboard must agree. No repeat utility/idle/cutscene/reward checklist. Rollback is Hub 0.3.1.0; no config deletion or SRank/HUD change. After this correction, Latency/Weaving remains a separate source/measurement/conflict-design stage with default OFF; no compensation/hooks are enabled.

## Latency / Weaving implementation and proving — 2026-10-16 UTC

The user explicitly requested “our version of NoClippy” at **2026-10-16 01:55 America/Toronto**. This authorizes the separate Latency/Weaving implementation/proving stage after scoped utility cleanup acceptance. It does not report a PASS for the still-separate live/dev inventory display check or any native latency behavior.

**Hub 0.4.0.0** implements an independent, default-OFF **Latency / Weaving** module: Off / Measure only / Compensate. It correlates the local actor's latest successful natural-instant Spell/Weaponskill/Ability request with its native response, retaining no pointer across callbacks. A normal intact 0.5–0.8 s server lock, standard predicted lock, plausible countdown and a response within 500 ms are required. Correction is bounded by a fixed 40 ms response buffer and maximum 250 ms reduction; only local remaining AnimationLock is written after the original handler. Natural cast-time actions (including instant-cast effects), nonstandard/long locks, stale/reordered/duplicate/invalid effects, packets, cooldowns and action selection are excluded. No status prediction or packet-send hook is added.

Hooks are created lazily only with an explicit active mode and ready character, and disposed on Off/logout/transition/death/territory/mode changes or conflict. A shared tested transaction forwards Original and its arguments exactly once even when observations fail. Native setup/contention faults latch until Off. Any loaded NoClippy copy blocks; named XivAlexander modules and identifying exports (including renamed proxies) block without override. Full module checks precede eligible response writes; unavailable checks pause, and unexpected lock changes stop the session. Detection is scoped to known identities/exports and invariants, not every possible custom modifier. Diagnostics export only typed state and bounded numbers; no actor/action IDs, module paths, packets or private plugin configuration. HubVersion now derives from Hub's own assembly.

**At publication, native in-game acceptance was pending** under [the exact Measure→Compensate procedure and rollback](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/LATENCY_WEAVING.md). Update Hub 0.4.0.0; /shub → Utilities → Latency / Weaving. Confirm NoClippy conflict blocks, then Off and disable other compensators. At a training dummy with rotation automation off, measure about ten instant actions and confirm samples with zero applied adjustments; only then try normal single/double weaving in Compensate for about a minute. Above 40 ms response, applied counts should grow; low-delay zero correction is valid. Check Off, zoning and one Hub reload. Return version/job/response, counts and felt better/unchanged/worse plus any untested step. If measuring yields zero eligible samples, stop before Compensate and report state/job. Rollback is Off/disable Hub or Hub 0.3.1.1; no configuration deletion. Publication, numerical tests and compilation do not prove native correctness, real conflict detection or improvement.

Accepted Anti-AFK/Quest native code/settings, live/dev selection, Core/UI pins (Hub 0.4.1, HUD 0.3.1), HUD 0.8.5.1 and seven unrelated catalog identities remain unchanged by this stage. Existing hunt/PvP/navigation gates remain separate.

## Latency / Weaving scoped play-test PASS — 2026-10-17 UTC

The user replied “I'd say PASS. I am not exactly sure how it works, but things seem good?” after the Hub 0.4.0.0 proving instructions. The attached screenshot `image(20261017-021946).png` shows **Compensate / Active**, **28 samples / 28 applied adjustments**, **313 ms last / 233 ms average action response**, **250 ms last calculated correction**, and **5,146 ms applied total**. The screenshot does not show the Hub version or job; 0.4.0.0 is the instructed build, not independently visible version evidence.

This records a **scoped normal-play PASS with active compensation and no problem reported**. It is not an explicit better-versus-Off comparison or an independent timing measurement. Known-conflict blocking, Measure-only zero writes, Off stopping counts, excluded-action behavior and zoning were not separately reported and remain unconfirmed under the [focused procedure](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/LATENCY_WEAVING.md). The separate live/dev inventory display check and existing hunt/PvP/navigation gates are unchanged.

Action-response values include server/frame delay, not raw network ping. The module reduces extra local waiting after eligible instant-action responses, retaining a 40 ms buffer and a 250 ms per-action cap; it does not speed cooldowns or invoke actions. The applied total accumulates individual corrections, not demonstrated encounter time saved or damage gain. This evidence update changes documentation only; Hub remains 0.4.0.0 with default-Off settings and unchanged native code/catalog.

Follow-up at **2026-10-16 22:26 America/Toronto (2026-10-17 UTC)**: the user reported “re-enabling everything and reloaded Hub. Everything still seems to work”. This adds a **scoped re-enable / Hub reload PASS** to the normal-play result. The reply does not identify every re-enabled component, restate version/job, provide post-reload counters, or separately confirm zoning/conflict handling. It does not establish that NoClippy/XivAlexander can run alongside Hub compensation; the single-compensator requirement remains. No new fault or regression was reported.

## Hub inventory display PASS and latency clarification — 2026-10-17 UTC

At **2026-10-16 22:32 America/Toronto**, the user confirmed “yup it shows correctly” in response to the focused Hub Plugins check for the installed live **SRankSentinel 0.7.56.0** instead of the development copy. This closes the reported live/dev version-display issue as a scoped user PASS. Hub 0.4.0.0 was the current instructed build; the reply did not separately restate Hub version or certify every inventory permutation, Dashboard/state/quick-open path. Existing automated selection coverage remains separate.

The user also clarified at 22:28 that “everything” meant Hub's own features and that they have **never used NoClippy**. The earlier reload PASS therefore concerns Hub features; real NoClippy conflict blocking remains untested. Installing another compensator is not required to continue independent Hub work.

**Measure only remains available** as the observation-without-writes troubleshooting mode. The user asked whether to retain it; the recommendation is to keep it, with Compensate for normal use. No removal or native behavior change is made. Normal-play/re-enable/reload acceptance remains scoped as above, and remaining latency scenarios and unrelated hunt/PvP/navigation gates are unchanged. This is a documentation-only reconciliation, with no new binary, version, settings or catalog changes.

## Remote SRank controls — experimental, 2026-10-17 UTC

The user supplied a specific remote-control brief. Implemented candidates are **SRank 0.7.62.0**
([PR #28](https://github.com/MarshalTitan/SRankSentinel/pull/28)) and **Relay 0.5.0.6**
([PR #11](https://github.com/MarshalTitan/SentinelRelay/pull/11)); both remain draft/unmerged/unreleased.
These branches start from current live main, not navigation PR #25. Published rollback is
**SRank 0.7.56.0 / Relay 0.5.0.5**. Core latest **0.4.1** was inspected; existing compatible
Core/UI **0.3.1** pins remain unchanged. This task adds no Core release or catalog promotion.

Relay accepts only ordinary text `/srank status`, `/srank skip`, `/srank reset`,
`/srank reset confirm` through the existing authorized REST reader. A separate per-character
**Allow SRankSentinel remote controls** permission defaults OFF and can run without enabling
chat replies or outbound chat destinations. Three fixed versioned IPC functions call the
same extracted SRank UI operations. There is no UI simulation, arbitrary command/IPC,
remote desktop, backend, companion application or mandatory plugin coupling.

**In-game acceptance OPEN:** Primary Tester first, with the exact successful experimental pair:
status/UI agreement; safe skip with queue preservation; reset request does nothing until
same-user/channel/character confirmation within 30 seconds; UI-equivalent Ul'dah recovery;
isolation and permission OFF. Secondary Tester remains OFF until separately supervised. No game
actions or private Discord requests were performed by engineering. See the
[paired procedure](https://github.com/MarshalTitan/SentinelRelay/blob/main/docs/SRANK_REMOTE_CONTROLS.md).
Navigation PR #25, PvP migration and their prior gates remain unchanged.

## Remote controls: authorized normal-update delivery — 2026-10-17 UTC

The user asked to update the live plugins instead of installing dev builds. This
**supersedes the earlier remote-feature dev-only publication hold**, not the required
native acceptance record. SRank **0.7.62.0** ([#28](https://github.com/MarshalTitan/SRankSentinel/pull/28))
and Relay **0.5.0.6** ([#11](https://github.com/MarshalTitan/SentinelRelay/pull/11)) are delivered
through the existing permanent Sentinel catalog. Relay's independent per-character
**Allow SRankSentinel remote controls** permission defaults OFF on new and existing profiles.
Existing UI recovery bodies, hunt policy, chat/screenshot behavior and exact Core/UI
0.3.1 pins remain unchanged. Core 0.4.1 stays published without a new release.

**In-game acceptance remains OPEN.** Update both live plugins normally, keep dev copies
disabled, confirm versions, and enable the new permission for Primary Tester only under
Replies & Controls (Classic: Discord Replies), then save. Send ordinary text status,
safe skip, and reset/confirm within 30 seconds; verify UI agreement, retained skip
queue, reset queue clearing, isolation and permission OFF. Secondary Tester remains OFF until
separate acceptance. No game test is fabricated by live distribution.
[Current procedure](https://github.com/MarshalTitan/SentinelRelay/blob/main/docs/SRANK_REMOTE_CONTROLS.md).
Earlier dated candidate/rollback entries above remain historical; the normal-update
instruction here supersedes their dev installation steps.

## Remote controls live result and territory labels — 2026-10-17 UTC

At 2026-10-16 23:39 America/Toronto, the user reported “Everything is working great.”
The supplied screenshot shows SRank 0.7.62.0 status (enabled, Idle, queue 0, territory 250),
a reset request requiring confirmation, then an accepted confirmed reset in ResetToUldah
with queue 0. Record scoped user functional PASS for the live SRank 0.7.62.0 / Relay
0.5.0.6 pair; this does not independently prove active-hunt skip/queue retention, completed
return travel, expiry, cross-character isolation or permission-OFF negative cases.
The earlier silent-command report is superseded by this successful result; its cause
was not independently established.

Relay **0.5.0.7** adds the requested localized map name alongside the territory ID in
status/recovery replies. Resolve the SRank snapshot's territory through local game
TerritoryType/PlaceName data; unknown/missing data retains the numeric ID.
SRank remains **0.7.62.0**, v1 IPC is unchanged, and lookup failure cannot suppress
accepted recovery results or retry an action. Permissions/configuration/Core pins,
hunt policy and navigation are unchanged. Navigation PR #25 stays unpublished and
PvP shared-navigation migration stays blocked.

Update Relay through the normal Sentinel updater, then send one new `/srank status`.
Expect `Territory: <localized map name> (<ID>)`; only wrong/missing names need version,
territory ID and client language. Do not repeat unrelated recovery tests for this
presentation change. Immediate remote-control rollback is permission OFF/save;
the prior Relay 0.5.0.6 immutable release remains available.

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

## Completed utility transfer and Profiles server info — 2026-10-17 UTC

The user confirmed the second tester installed Hub and copied her settings. This closes
the need for the temporary import UI; it is not a new blanket certification of all native
quest/Anti-AFK cases.

- **HUD 0.8.5.2** removes the retired Modern Systems → Convenience entry, Classic tab,
  transfer page and saved-import diagnostic summary. Camera and visual HUD settings remain.
- **Hub 0.4.0.1** removes both utility Import buttons, saved-HUD summaries and transfer/version
  explanations in both themes. Existing utility opt-ins/values, latency behavior and native
  algorithms are unchanged.
- **Profiles 0.2.1.7** adds default-OFF **Show profile in server info bar**: Modern Appearance,
  Classic header. The entry reports the last applied profile, not editor selection.
  `!` indicates live explicit-state drift/missing plugins or apply problems. Applying/none
  are explicit; tooltip explains status and clicking only opens Profiles. It hides on
  logout/Off, respects Dalamud visibility/order, and is removed with its callback on unload.

Keep existing serialized utility preferences, schema and compatibility bridges for old
consumers/rollback. No automatic import, configuration deletion, mandatory new coupling,
Core upgrade or profile apply/restart semantics change. HUD/Profiles retain Core 0.3.1;
Hub retains 0.4.1. Navigation PR #25 and PvP migration gates remain separate.

Focused native observation after normal updates: confirm the retired UI is absent and
Hub values unchanged; enable the Profiles bar, apply a safe normal profile, select another
for editing (bar retains applied name), hover/click, Off/On and reload Profiles once.
Expected: correct applied name or explicit warning, accessible controls, no duplicate/ghost
entry. If hidden, inspect Dalamud's Server Info Bar setting for Sentinel Profiles.
Return failures only with version/theme and concise screenshot/description; no config/secrets.
Immediate rollback: bar option OFF or affected Hub utility OFF; retain saved settings.
Prior immutable HUD 0.8.5.1 / Hub 0.4.0.0 / Profiles 0.2.1.6 remain binary comparison points.

## Passive Mount Collection — 2026-10-17 UTC

The user explicitly authorized implementation/test/publication at 2026-10-17 00:47 America/Toronto. **Hub 0.5.0.0** adds an independent read-only local mount browser, own-character unlocks, search/sort, seats/actions/BGM, known game-sheet acquisition links, market-item eligibility, six Sentinel-authored trial/meta tracks and guarded main-bag totem progress. Player context lookup defaults OFF; clicking its menu action opens the ridden mount in Hub. No target-info hook, tooltip modification, mount summon, item use or exchange.

WhichMount's README was a behavioral reference only; no AGPL implementation/CSV/resources or third-party mount dataset imported. Metadata source/coverage is documented in the [audit](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/MOUNT_COLLECTION_METADATA.md). Release expansion mapping is limited to 47 authored track member/reward keys, unresolved keys stay unknown, and current obtainability is not invented. **Native acceptance pending** under the [four-step checklist and rollback](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/MOUNT_COLLECTION.md). Prior utility settings/native algorithms, Core pins and unrelated hunt/PvP/navigation gates remain unchanged.

## Mount acquisition enrichment — Hub 0.5.1.0, 2026-10-17 UTC

The user's Chrysomallos screenshot exposed missing gil-shop traversal in the initial module. Hub now adds GilShopItem/GilShop links, NQ base prices and explicit requirements, supported special-shop cost labels, and an independently recorded official Edelina source: Mor Dhona (X:22.1, Y:4.8), 50,000,000 gil for Chrysomallos / Gilded Mikoshi / Magitek Avenger G1 unlock items.

The proposed source was reported **before import**: FFXIV Collect's creator explicitly permits API data use in other projects. A dated, attributed 356-mount acquisition/introduction-patch snapshot is embedded offline; exact numeric ID and English identity must match the local client. It includes 46 explicit Online Store sources; 45 have independently reviewed official product links and Bennu uses the official mount catalog. Store, collector/promotion, historical event and in-game categories remain distinct. Runtime shows source/patch coverage and rejected identities; global current availability is still **Not checked**, not inferred. [Full source/permission audit](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/MOUNT_COLLECTION_METADATA.md) and [credits](https://github.com/MarshalTitan/SentinelHub/blob/main/THIRD_PARTY_NOTICES.md).

[Hub #13](https://github.com/MarshalTitan/SentinelHub/pull/13), tested head `7851d24e282b3338d1a278871fcc55a457900c61`, [PR validation 39006872306](https://github.com/MarshalTitan/SentinelHub/actions/runs/39006872306) PASS: **75 policy groups, 1364 native UI cases and installable ZIP validation**. Release source `34ca50bebeed0c2367b2c79929505f33f8ec3a27` has the exact tested tree `eaa07764eb834c25a94784a16676d7c5467adfba`. [Hub v0.5.1.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.5.1.0), [normal release workflow 39006972086](https://github.com/MarshalTitan/SentinelHub/actions/runs/39006972086). **Supervised mount acceptance remains pending**, including the reported source regression. No WhichMount code/CSV/data, target hooks or runtime acquisition network dependency is introduced. Existing utilities/Core pins and unrelated gates retain their scope.

## Fashion Accessories and shared identification — Hub 0.6.0.0, 2026-10-18 UTC

The user requested a deep current-API/data-rights audit before implementing Fashion Accessories, describing the existing Mounts module as successfully implemented. Hub adds an independent passive page with local Ornament names/icons/IDs, public own unlock state, item/shop/reward mappings and source/market/store/expansion filters. A dated permitted FFXIV Collect snapshot covers all **52 independently cross-checked current catalog identities**, with acquisition text for 51; Mandragora Parasol remains unverified. Four retained spectacle rows are excluded after the official Facewear conversion. The catalog is not a claim that every entry is currently obtainable.

No public current-ornament property was found in current Dalamud; the opted-in reader uses current typed Character.OrnamentData.OrnamentId on the framework thread. AutoUmbrellaOrnamentId is excluded. A shared Sentinel Hub: Identify player action replaces the mount-only subscription, preserves the saved Mount opt-in, and adds a separate default-OFF Fashion option. Numeric tickets revalidate player object/entity/slot/session/territory/age/lifetime; loading/transformed/stale actors become unavailable. None active, disabled and unknown IDs are distinct. No actor pointer/name is retained, target hook/equip action added or other-player collection queried.

The source proposal preceded import. Explicit API reuse permission and attribution are distinct from the application's MIT software license; no WhichMount or non-permissive implementation/data is copied. [Full audit](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/FASHION_ACCESSORIES_AUDIT.md). Availability corrections have official evidence and expiry; only one gil-sale route is dated Yes, other current availability remains Unknown. Recorded cash-shop sources are not live-stock claims.

[Hub #14](https://github.com/MarshalTitan/SentinelHub/pull/14), tested head `a5a26e86ec278c8d89c9d07e2fe7beb631dc7213`, [PR CI 39140216877](https://github.com/MarshalTitan/SentinelHub/actions/runs/39140216877) PASS: **87 policy groups, 1648 native UI cases, typed reader fixtures against FFXIVClientStructs 7.57.0.9386 and installable package validation**. Exact-tree release source `6dd61dc9926edd5e1205426ba94d67715085d87e` / tree `72610af673a9f126b0f2cbd70f545d8b1b95ce27`. [Hub v0.6.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.6.0.0), [normal release workflow 39140412825](https://github.com/MarshalTitan/SentinelHub/actions/runs/39140412825). **Supervised Fashion and combined Mount identification acceptance remains pending** under [the short checklist](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/FASHION_ACCESSORIES.md). Utility algorithms, Mount catalog/token runtime, Core/UI 0.4.1 and unrelated hunt/PvP/navigation gates retain their existing scope.


### Scoped in-game Fashion acceptance — 2026-10-18 11:58 America/Toronto

The user reported: "It works for a player I inspected" and "PASS" after Hub 0.6.0.0 delivery. Record **PASS for live accessory identification on that inspected player**. This is the first reported live recognition result for the new module. Accessory type/ID and separate name/icon, own unlock/source, no-accessory/stale actor, Mount regression, reload and narrow-layout checks were not individually reported; keep those items unconfirmed. No broader acceptance or failure is inferred, and no code/release/catalog change is required by this report.


## Hub 0.7.0.0 — release and scoped acceptance (2026-10-18)

[Hub release](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.7.0.0), source `8e449cd4e75001a277ffdce2ca45e725801f1293`, [release PR #15](https://github.com/MarshalTitan/SentinelHub/pull/15). The final focused gate passed at **16:13 America/Toronto**: the user confirmed compact Anti-AFK with extra text gone, Activity working after reload, and better card spacing at wide/narrow sizes. Earlier responsive-button/pause-removal, Health feedback, Anti-AFK active-check/Off and Inspector menu/accessory/emote results retain their exact scope. Unreported scenarios are not retroactively marked PASS.

Deliver Health/Dependency Doctor, sanitized optional Diagnostics, reviewed Compatibility, passive Mount/Fashion/supported-loop-emote Inspector, and bounded session-only Activity. Candidate barding, global pause and settings backup/restore are omitted. Core/UI remain exactly **0.4.1**; Mount/Fashion data/layout/track/token code and accepted native utility engines are unchanged. No consumer release or new metadata import is included.

Live faults and Activity stay in RAM (64 faults / 200 grouped events); they clear with Hub reload/game close. Startup retires only the earlier exact recent-activity.json. Explicit Export atomically replaces one diagnostics/sentinel-diagnostics.zip; saved preferences and older user exports remain intact. Tight cards preserve canonical padding, both themes, resizing, responsive actions and input behavior. Current engine-free HUD needs no obsolete handoff; older engine-bearing builds retain safeguards.

[Main validation/publication run 39162571980](https://github.com/MarshalTitan/SentinelHub/actions/runs/39162571980) passed 107 policy groups / **1990 native UI cases**, typed ornament/emote fixtures (FFXIVClientStructs 7.57.0.9386), input/collapse/stack and package/exact Core checks, with zero compiler warnings/errors. The publish script validates the downloaded public ZIP and requires its hash to equal the tested main CI artifact. Public asset metadata: SentinelHub.zip, 429065 bytes, SHA256 `7a7ded95f95e5d7fc581f7d64ca4736518c88c6e22fd7f6dfe26e0edc6e8367b` (metadata read; byte equality is pipeline-verified).

Authoritative child promotion commit: `d7549f53fe7b2c0e4104d7c07ad36bd2d4851208`. This reconciliation copies its **exact 0.7.0.0 Hub object** into the central catalog and preserves all seven other entries (eight total). Package publication and child promotion precede central reconciliation; optional notification did not start an immediate central updater, so the normal distribution verifier waits for this catalog update. Strict central validation and Windows/Linux distribution checks are required before merge; the publisher must then observe exact public equality.

Hub is optional. HUD visuals/camera, SRank/PvP policy, Profiles, Classy and Relay retain their own controls and independent packages. Anti-AFK/Quest now belong to Hub; HUD 0.8.5.2 has neither native engine nor a user-facing Anti-AFK setting. Hub's compact switch reflects actual Active/Off/Waiting/Blocked/Unavailable status. Its native timer cadence remains ten seconds, while ownership polling is bounded to one second with immediate Off/login handling.

The retained emote facts use the previously audited explicit FFXIV Collect API reuse invitation, separate from its software license. No AGPL implementation/data is incorporated. The removed barding snapshot is not bundled. Activity does not accumulate disk history; normal settings remain persistent and manual exports remain deliberate files.

## Hub performance and Profiles integration — 2026-10-26

Hub [0.7.1.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.7.1.0) is published from `c820f42c0efd346850ec64fdc592c6fba6dbeec7` ([release PR #18](https://github.com/MarshalTitan/SentinelHub/pull/18), [main CI/publication](https://github.com/MarshalTitan/SentinelHub/actions/runs/40416160899)). Profiles [0.2.1.8](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.1.8) is published from `580d455129553478044a49e7442e0059e621d29d` ([release PR #10](https://github.com/MarshalTitan/SentinelProfiles/pull/10), [publication](https://github.com/MarshalTitan/SentinelProfiles/actions/runs/40415955842)). Profiles was published before Hub. The original feature branches and implementation commits remain preserved; release continuations changed documentation only beyond their tested implementation heads.

Hub passes 114 policy groups, 2,116 UI cases and scheduling/lifecycle fixtures. Profiles passes 20 core tests. Builds and installable-package checks pass. Independently downloaded public ZIPs match GitHub SHA256 digests: Hub `8bb0120ca2826d6b9c09f9ab285742c497748a026e334b3920d51041ee5c4ce3`; Profiles `1796380571d20ed46526b56ad9953caf1fd5c069f220af4ce49750bf1e99cf92`. Every packaged file matches the corresponding main-build CI artifact, and Hub's entire public ZIP is byte-identical to its tested artifact. Core/UI pins remain Hub 0.4.1 and Profiles 0.3.1.

This reconciliation copies the authoritative Hub and Profiles child manifest objects exactly, preserving all six unrelated entries and the permanent installation URL. Release assets are immutable. Live movement/camera, interaction and combined Profiles validation remains **pending**; publication and synthetic measurements do not establish that movement stutter is resolved.

## Hub Treasure Maps — 2026-10-27

Hub [0.8.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.0.0) adds default-Off Treasure Maps, structured Party/optional Alliance flag capture, a character-scoped unfinished queue, Open/Next, manual `/p <flag>` sharing preparation, Complete with 15-second Undo, Delete/reorder and a separate floating queue. It preserves the event-driven performance improvements and Core/UI 0.4.1. Other plugins and their catalog entries remain unchanged.

Build/package and policy/UI/lifecycle/idle fixtures pass; actual native/map/chat and movement behavior remains unverified by automated tests. The release uses the existing live plugin repository; a separate test ZIP is not required. [Release PR](https://github.com/MarshalTitan/SentinelHub/pull/19), [technical audit and limitations](https://github.com/MarshalTitan/SentinelHub/blob/v0.8.0.0/docs/TREASURE_MAPS.md).

## Hub decipher detection correction — 2026-10-27

Hub [0.8.0.1](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.0.1) replaces the first Treasure Maps release's incorrect native anchor. It now identifies the treasure caller by its rank/spot/mode setup and validates the callee ABI before hooking; the binding was checked offline against game 2026.10.16.0000.0000. Normal live updates deliver the correction. Existing queues, preferences, Core/UI 0.4.1 and prior performance improvements are preserved.

126 policy groups and existing UI/lifecycle/performance/package checks pass. Offline binding verification remains separate from actual map opening, location accuracy and movement observations. No other plugin version or unrelated catalog entry changes. [Release fix](https://github.com/MarshalTitan/SentinelHub/pull/20).

## Floating Treasure Queue close correction — 2026-10-27

Hub [0.8.0.2](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.0.2) synchronizes the floating queue's title-bar X with Hub's Show/Hide preference and saves the closed state once. Normal live updates retain the 0.8.0.1 decipher binding, queue contents, geometry and earlier performance improvements. Six added native UI flows bring the UI total to 2,314 cases; no other plugin or catalog object changes.

## Treasure queue UI parity — 2026-10-28 America/Toronto

Hub [0.8.1.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.1.0) gives both queue views every action, visible Up/Down arrows, readable viewport-contained More menus and the full scrollable floating queue. Existing queue persistence, Next Map, Complete/Undo, sharing, decipher detection and X/Show/Hide are retained. Build/package, 126 policy groups and 2,434 UI cases pass; no native, dependency or background-processing changes accompany the UI update.


## Treasure queue icons and draggable links — 2026-10-28 America/Toronto

Hub [0.8.1.1](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.1.1) adds icons beside More actions and draggable owner/location links in both queue views, including cross-window reorder and a placement preview. Order changes are atomic, shared and persisted; existing arrows, exact flags, Next Map, Complete/Undo, manual Share, X/Show/Hide, detection and dormant processing remain intact. 127 policy groups, existing UI regressions and 12 new native drag flows pass. No new dependency or game hook is introduced.


## Treasure queue card design — 2026-10-28 America/Toronto

Hub [0.8.2.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.2.0) introduces matching dark cards, teal accents, blue map links, icon buttons and responsive inline/stacked layouts in both queues, with matching floating chrome. Cached presentation retains lightweight drawing. Existing state, menus, drags, Next, Complete/Undo, X/Show/Hide, detection and sharing are preserved. 127 policy groups, 2,554 UI cases and package/Core checks pass; no native adapter, dependency or background scheduling change is included.


## Treasure queue Core window layout — 2026-10-28 America/Toronto

Hub [0.8.2.1](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.8.2.1) uses the shared Core Modern 2 shell around the floating queue, matching Hub's navy canvas, ambient background, custom header and navigation. The existing dark cards, teal accents, blue links, icon controls and responsive layouts remain. Native minimize/expand/X, saved geometry, Show/Hide, reduced motion and card/popup/drag regressions pass with 127 policy groups and 2,562 UI cases. No dependency, native adapter or controller change is included.

## Death Recaps delivery — 2026-11-01 America/Toronto

Hub [0.9.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.9.0.0) adds Death Recaps from `f9871a86029015e89dc880d6fa7e6408b3efbbeb` ([PR #26](https://github.com/MarshalTitan/SentinelHub/pull/26)). HUD [0.8.9.0](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.9.0), source `eb6073214df5e8fcb7e19f36c262d1f994896c45` ([PR #17](https://github.com/MarshalTitan/SentinelHUD/pull/17)), publishes the narrow deaths-only contract first. Hub remains independent when HUD is absent. Local history, privacy, 10/30/60-second review, Frontline targeter jobs/maxima/freshness and synthetic popup previews are included. Exact fatal blow and pre-hit HP/shield HP remain unavailable; optional direct action capture is experimental and off by default.

Publication uses normal live custom-repository updates. Automated tests do not establish actual native attribution, Frontline observations or game frame-time impact; those remain pending. No separate development installation, unrelated plugin release, telemetry or automatic action is introduced. [Implementation and acceptance](https://github.com/MarshalTitan/SentinelHub/blob/v0.9.0.0/docs/DEATH_RECAPS.md).


## HUD currency persistence and Relay tell alerts — 2026-11-16 America/Toronto

These are independent releases delivered through the normal Sentinel catalog. HUD 0.8.9.3 fixes reappearing disabled currencies; Relay 0.5.0.8 alerts once for each forwarded incoming tell. No Core upgrade. [Validation and exact sources](TEST_MATRIX.md#hud-currency-restart-and-relay-tell-alerts--2026-11-16-americatoronto).

## Relay independent keywords - 2026-11-21 America/Toronto

Relay **0.5.0.10** ships independent normal-filter OR channel-scoped keyword admission and compact saved-rule channel expansion. [Stable release PR #24](https://github.com/MarshalTitan/SentinelRelay/pull/24) preserves shipped tell alerts and exact Core/UI 0.3.1.1 packages; [main PR #23](https://github.com/MarshalTitan/SentinelRelay/pull/23) carries the same focused change forward without publishing mobile work. Automated build/package checks pass; installed-game FC/Discord and arrow interaction remain pending. [Evidence and test procedure](TEST_MATRIX.md#relay-independent-keywords---2026-11-21-americatoronto).

