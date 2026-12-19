# Architecture

## Permanent Hub contract

Sentinel Hub is the central control center. A plugin owns its own settings, activity and permission decisions and must also work with Hub absent. Do not introduce a hard dependency between plugin assemblies. Each one packages its own verified SentinelCore libraries.

1. Register a stable internal name, display name, short title, icon, purpose, settings command and integration IDs in the [Core directory](https://github.com/MarshalTitan/SentinelCore/blob/main/src/SentinelCore/Ipc/HubCatalog.json). The same ID is used by discovery, dashboard layouts, Quick Launch, Profiles and the public catalog. Release Core first. Pin that package in Hub and the new plugin. The directory embedded in the released Hub package must agree with [the reviewed catalog copy](generator/hub-registrations.json).
2. Create a [SentinelHost](https://github.com/MarshalTitan/SentinelCore/blob/main/src/SentinelCore.UI/SentinelHost.cs) with the reviewed command and a bounded, meaningful live summary. The host registers versioned local endpoints and removes them on disposal. New entries use the Summary adapter. The original eight peers retain compatibility adapters for existing production versions. The Hub row opens Appearance locally.
3. Provide optional direct integrations only where useful. Keep user control in the owning plugin. Never read a peer's private configuration, execute text returned by IPC, enable automation on discovery, or infer permission from a loaded state. Existing automation toggles, sharing choices, reserves and manual review always take precedence.
4. Verify the [Hub release checklist](RELEASE_PROCESS.md) before declaring a plugin complete. The catalog validates the packaged Core directory, host and command markers, Profiles declarations and installer assets. Native tests must still exercise the actual UI, state transitions and denied actions.

| Endpoint under `Sentinel.<InternalName>.` | Contract |
| --- | --- |
| `Registration.v1` | Read-only schema 1 JSON. Describes identity, dashboard, Quick Launch, Profiles, supported actions, settings route and optional integrations. Descriptive data grants no permissions. |
| `Summary.v1` | Read-only string. Return at most two plain lines and 160 characters of current information. Avoid names, chat, IDs, tokens and expensive work. Empty, failed or malformed responses must be treated as unavailable. |
| `OpenSettings.v1` | Explicit user action returning a Boolean. Reveal the owning window. Older releases use the approved local settings command, which may toggle an already-open window. |
| `Health.v1` | Optional integer readiness observation. Missing or unknown responses cannot certify readiness. |
| `Capture.v1` | Rewind's additional user-initiated local preview. Export still requires review inside Rewind. |

Dashboard layouts store IDs, sizes, shortcut order and the active layout. Older card and shortcut preferences migrate into Home. Missing plugins retain their slots. Visible cards request a refresh on the next framework tick. Hub caches a summary for two seconds in memory and resets it on character changes. A button press rechecks installation, restrictions and load state before it dispatches. Customization preview never dispatches.

[Production](https://github.com/MarshalTitan/SentinelCore/blob/main/src/SentinelCore/Ipc/Production.cs) defines shared activity and query contracts. A process-local activity lease coordinates participating automation within one client. Older providers need explicit busy and capability checks. Workshop and Exchange require a confirmed receipt before crediting an action. Optional queries never turn a remembered storage location into permission to move an item.

## Earlier local integrations and Core 0.6.1.1

Each plugin owns its configuration and bundles a compatible Core. [Core 0.6.1.1](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.6.1.1) adds full-row availability states, selected table colors and scalable floating controls. Existing consumers can continue using earlier packages. Installation, load state and operational readiness are separate observations.

### Process-local contracts

| Channel | Payload and use |
| --- | --- |
| `Sentinel.SentinelCore.Signal.v1` | Broadcast of three integers for source, event kind and a value from 0 through 100,000. Receivers validate the codes and handle calls from sender threads. |
| `Sentinel.<InternalName>.Summary.v1` | Each companion returns up to two lines of cached text. Hub requests visible summaries on framework updates, at most once per channel every two seconds. |
| `Sentinel.SentinelHub.Treasure.v1` | On request, Spoils reads an anonymous queue count and map rank hint. The call cannot change the queue. |
| `Sentinel.SentinelRewind.Capture.v1` | Explicit Boolean request result. A successful request opens Rewind for review. Export is a separate action. |
| `Sentinel.SentinelInventory.Readiness.v1` | Optional short list of low supplies. Empty also covers disabled sharing or unavailable inventory. |
| `Sentinel.SentinelScheduler.Window.v1` | Minutes to the next pending Big Fish window, rounded up. Zero means open, −1 unavailable and −2 occupied. A sample older than three seconds is unavailable. |
| `Sentinel.SentinelGoals.Duo.v1` | Opt-in counts of tracked, completed and pinned goals. |
| `Sentinel.SentinelReset.Duo.v1` | Opt-in daily and weekly done and total counts. |
| `Sentinel.SentinelGoals.Hud.v1` | Optional pinned counter summary without custom labels. HUD visibility and sharing in Goals are separate settings. |

IPC is available to other plugins in the same process. Treat observations as advisory. An installed plugin, loaded DLL or responding channel alone cannot establish gameplay readiness or authenticate a sender. No channel above carries a Duo key, partner snapshot, raw game log or exported archive.

Farms reads optional Goals, Duo and Inventory summaries for its Companions view. Goals observes duty completions independently. Farms never adds a second credit.

### Producers and observations

- **Rewind** keeps a local queue of up to 8,192 entries, subject to retention. It samples movement, target and travel casts four times per second, observes condition and territory transitions, batches frame intervals and checks known plugin availability. Short events can escape sampling. A slow frame can coincide with loading or another plugin's work. The report cannot assign a cause from timing alone.
- **S Rank, Train, Leves, Scheduler and Hub** report selected transitions through Core. Decisions, requests and confirmed outcomes are distinct. Goals counts confirmed personal S and A rank credits, completed battleleves and new Hub map entries. An SS credit does not advance an S goal. Hub defers dispatch until after processing its own state changes. Map reordering, undo, queue clear and character binding do not award a new map entry. Readiness submissions can be followed by rejection. The game still controls the outcome.
- **Goals** separates game-derived values from local counters and manual adjustments. It uses Dalamud duty completions, game sheets and unlock state, available workflow busy signals and Scheduler's read-only timing. Group suggestions use estimated activity durations and the configured fishing reserve. No automatic queue or travel request is generated.
- **Inventory** groups item observations by location and quality, retaining timestamps for remembered storage. Incomplete main bags suspend analysis. Shortage alerts use carried supplies. Equipped gear, gearset, item metadata and protection rules affect review eligibility. The plugin cannot mutate inventory.
- **Duo** collects bounded readings during active sharing. Per-friend lists of allowed fields apply before transmission. Aggregate Goals and Reset totals also require permission in their respective plugins. The relay carries no IPC identifiers or custom task names.

### Data boundaries

Rewind records known codes and limited numbers in memory. An explicit export can include an approved image of its timeline panel. Duo keeps its session key in memory and stores accepted partner data in the local configuration in plaintext. Anyone with the shared key can read or author snapshots. Local character keys separate journals and storage observations but offer no file encryption. Protect configuration backups and clear clipboard history after exchanging a Duo key. The standalone tools and manual snapshots work offline. Only Duo live sharing requires a relay.

### Live friends

The [Duo relay](https://github.com/MarshalTitan/SentinelDuo/tree/relay-live/relay) is a single, stateless service. It pairs outbound secure WebSockets on an opaque room value. Friends authenticate a second TLS connection end to end. The host key is pinned by a private, single-use invite. New pair credentials are protected locally. Reconnection uses the saved credential. The relay cannot deliver updates to an offline device. It can observe IP addresses, connection times and traffic sizes.

There is no directory or database. Deploy one replica with WebSocket upgrades enabled and check `/health`. The hosted endpoint is `wss://sentinel-duo.onrender.com/v1`. A restart drops sockets and clients reconnect. Manual snapshots use the existing independent workflow.

## Modern 3 presentation

[Core.UI 0.6.0.1](https://github.com/MarshalTitan/SentinelCore/tree/v0.6.0.1/src/SentinelCore.UI) scopes its palette and font handles to the drawing window. The isolated font atlas builds on demand. Canvas labels use the same raster for measurement and a single pixel-aligned draw. Modern 2 keeps its existing tokens. Each plugin stores its own theme and Obsidian text size.

Hub migrates widget order and visibility to stable card identifiers. Editing uses a separate draft and previews are read-only. Local zone and hunt manifests are read once on demand. The provider owns texture lifetimes. Each artwork resolver keeps up to eight shared image requests and reads only the current frame's wrap. Hub uses territory ID. S Rank uses DataId or an already confirmed SS profile, never an inferred target from a zone. Rendering does not start travel, combat or tagging.

## Readiness actions in Hub 0.11.0.2

The framework thread samples Readiness. Repairs, extraction and a selected meal share one inventory subscription. Bag changes schedule a fresh check. Auto Tank Stance and Main Tank together allow stance recovery, including in combat. Hub checks the synced level and any required unlock, then verifies the current status and adjusted action before activation.

Repairs, food and extraction wait for combat to end. While fishing, Hub may observe critical damage and recheck it when the rod is ready between casts. Extraction runs last. An idle check gates each request by activity, location and duty state. On the same framework update Hub selects a validated container and slot and performs the self-targeted extraction action. Hub checks that same piece for a spiritbond reset only after both steps succeed. It defers a failed regular slot for one minute and waits two minutes after three consecutive failures.

Saddlebag access and automatic opening have separate switches. Hub verifies the withdrawn piece and the original empty slot before returning gear. A zone change discards pending slot operations. No additional plugin or network service is required.

## Compact configuration windows

Core 0.4.1.6 provides the compact application layout, responsive header and status cards, background opacity control, and bundled crest renderer. Each plugin owns its opacity preference. Classic places the control at the top of the client area below the native title bar. Train retains its Glasswork shell and uses Core for the opacity control and status cards. Hub uses Profiles’ match and drift signals for saved-profile tinting. The main-window setting is independent of HUD modules and floating windows.

> NAVIGATION DELIVERY - 27 November 2026: shared Modern presentation and the focused SRank panel polish are published in Core 0.4.1.3, SRank 0.7.79.0, HUD 0.8.9.7, Hub 0.9.0.5, Profiles 0.2.1.17, Classy 0.8.6.3 and Relay stable 0.5.0.12. Gameplay/services remain unchanged; native automated UI validation is distinct from in-game acceptance. See [versions, scope and validation](docs/NAVIGATION_POLISH.md).

> CURRENT SUPPORT OVERRIDE - 21 November 2026: PvPSentinel, SentinelHunts, SentinelRemote and MinionFrontline are retired and unsupported. Older dated versions, procedures and acceptance records below are historical evidence, not installation or future-publication instructions. See [retirement status](docs/RETIREMENTS.md). Existing supported plugin behavior and Relay remote capabilities are preserved.

Status and version snapshot: [Sentinel Ecosystem](SENTINEL_ECOSYSTEM.md). “Required” below describes the coordination contract; explicitly identified gaps are not implemented capabilities.

## Ownership and dependencies

| Owner | Owns | Must not become |
|---|---|---|
| Sentinel catalog | Registry, generated manifest, validation and reconciliation | Monorepo for plugin implementations or owner of child version metadata |
| SentinelCore | Versioned shared configuration, lifecycle, diagnostics, job metadata, safe IPC and UI primitives | Required installed plugin, live service, or implicit upgrade of every consumer |
| Each plugin | Domain policy, runtime adapters, configuration migration, window lifetime, release and evidence | Private fork of Core palettes, shells or shared widgets |
| Sentinel Hub | Optional inventory/dependency/readiness, quick-open actions, Profiles status foundation, diagnostics; future opt-in shared utility engines | Mandatory runtime service or replacement for hunt, Frontline, gear, Profiles, Relay or visual HUD domains |
| Future Trains | A-rank train domain policy consuming shared navigation | Replacement for SRankSentinel or another independent movement stack |

Core generic code targets .NET 10 without Dalamud. Core.Dalamud and Core.UI target Windows/Dalamud API 15 and depend toward the generic library. Each consumer pins and bundles its required packages. See [Core architecture](https://github.com/MarshalTitan/SentinelCore/blob/300703b360a58fb4b73bf7675d31fe8cab4614cd/docs/ARCHITECTURE.md) and [adoption contract](https://github.com/MarshalTitan/SentinelCore/blob/300703b360a58fb4b73bf7675d31fe8cab4614cd/ADOPTION.md). Core 0.4 adds an opt-in, platform-neutral movement coordinator and diagnostics; it does not own world travel or a runtime service.

## Shared UI

Core UI 0.4.1.3 retains Classic and Modern 2 primitives, with shared borderless navigation, tooltip bubbles and header controls: compact custom header, fixed left icon rail, optional left secondary navigation, right content, responsive rows, cards/switches/status pills, ambient motion and reduced-motion behavior. Keep a single visible header in Modern, preserve Classic, and retain role/status colors that carry meaning.

Consumers own page definitions, icons, commands, window state, persistence and interactions. Minimize keeps the themed header and expand/close controls, retains expanded dimensions separately, and restores at the current position. A package update alone does not prove correct consumer integration. Verify scale, narrow widths, controller operation and reload in each consumer; no automation behavior changes should be hidden in a UI migration.

Confirmed responsive-UI requirements from the 2026-10-06 acceptance report (partially shipped independently; Profiles 0.2.1.3 actions/reflow repair awaits live visual/controller proof): smaller supported window widths with correct wrapping/reflow and accessible controls; fix Profiles PROFILE ACTIONS clipping; bottom-anchor SRank Clear History controls and let its scrollable SPAWN REPORTS region consume remaining height. Measure Core and consumer minimum-size constraints before changing them. Preserve persisted placement, Classic and controller/keyboard interaction; do not bundle these changes with movement migration.

## Navigation and combat

**Implemented:** SRank owns hunt queue/travel/tag/recovery with its local vnavmesh and travel adapters. The former Frontline implementation is retained only as historical design evidence; it is not a supported consumer. Core 0.4 now contains tested common movement mechanics; SRank's opt-in PR is the first proving adapter.

**Shared contract now implemented, consumer proof pending:** preserve one movement owner per operation, cancellation on STOP/disposal/context loss, stale-result rejection, bounded retry budgets, physical arrival evidence, and diagnostic reasons. Do not introduce a second controller that competes for the same path. Common mechanics were identified from SRank and the former Frontline implementation; domain tactics remain separate. Cross-plugin arbitration remains planned, not guaranteed. An old operation must never stop or replace its successor's route. SRank is the first proving consumer. The user's pass of existing SRank 0.7.54.0 is the comparison baseline, not fulfillment of this future gate. Core's isolated tests pass; SRank PR #25 preserves the existing path as default and restricts shared movement to an explicit session-only ordinary-approach test. No migration of retired PvPSentinel is planned.

Core 0.4 shared mechanics include current-zone mesh/build readiness, asynchronous pathfinding distinct from following, operation-scoped ownership/cancellation, stale-result rejection, current-waypoint progress and bounded stalls, mount/takeoff, flight availability/replanning, landing projection, bounded recovery and correlation IDs. The source/IPC study and adapter contract are recorded in [Core navigation design](https://github.com/MarshalTitan/SentinelCore/blob/67e52f5d4afb080042f9e526a6afae7480b01ff0/docs/NAVIGATION.md). Public XeldarAlz repositories are architecture references only: do not copy AGPL source into Sentinel; implement Sentinel-owned equivalents independently.

SRank accepts positive kill evidence and distinguishes unresolved hunts from dead hunts; report absence alone is insufficient. Tag confirmation is not personal reward credit. PvP separates strategy/navigation from combat; RSR integration is read-only and actual action execution needs observation. Native MCH has Shadow/Observe and gated Active paths, but does not establish production readiness or automatic-pilot eligibility. Wrath must not be treated as a PvP auto-rotation service.

Historical PvPSentinel source and its [dynamic-follow contract](https://github.com/MarshalTitan/PvPSentinel/blob/d47e8b7429c135fec2976c1e980175f33787c4f3/docs/FRONTLINE_DYNAMIC_FOLLOW.md) remain comparative engineering evidence only. Its RSR, native combat and field-group implementations are unsupported; they are not current installation or migration guidance.

## Diagnostics and persistence

Core provides bounded buffers, changed/throttled diagnostics, safe IPC results and configuration coordination. Adoption is per consumer; there is no verified ecosystem-wide log collector. PvP additionally emits privacy-sanitized match events/summaries and entry-stage traces. SRank records passive history without allowing history-save failures to interrupt hunting. Relay uses bounded queues, rate limits and protected per-character secrets.

For shared diagnostics, prefer timestamp, plugin/version, operation/correlation ID, previous/new state, reason, external dependency state, physical context and result. Extract into Core only where multiple plugins benefit, and aim for a sanitized Export Diagnostics workflow. Preserve evidence needed to reproduce a failure; exclude credentials, tokens, saved secrets and unnecessary private chat. Core 0.4 provides an allowlisted, bounded navigation export (`sentinel.navigation.v1`) and typed transition records. It excludes arbitrary messages, exceptions, coordinates, actor IDs, names, config and chat; the older free-text DiagnosticBuffer is not exported. This is a navigation foundation, not yet a universal ecosystem collector.

Profiles uses public discovery and isolated native temporary enable/disable commands. It stores selected/last-applied IDs, applies disables before enables, verifies transitions and protects self-unload. The user reports a full-game-restart limitation and a retained last-applied display; selected-profile persistence versus actual loaded-state reapplication remains to be distinguished. Do not infer loss of saved profiles or silently migrate native collections.

## Self-healing distribution

The [registry](https://github.com/MarshalTitan/Sentinel/blob/1f703528c428fc993945aafb85a27bdd0742932e/generator/plugins.json) maps InternalName to child repository/branch. Central generation fetches authoritative child manifests, validates entries/assets and preserves registry order. Invalid/unavailable/stale known children retain structurally valid last-known-good entries; a new invalid child or unregistered existing entry aborts generation. Fallback preserves publication metadata, not a guarantee that an old asset remains downloadable.

The [publisher](https://github.com/MarshalTitan/Sentinel/blob/1f703528c428fc993945aafb85a27bdd0742932e/generator/publish-catalog.mjs) uses the current manifest blob SHA, refetches/retries conflicts and verifies public output. Dispatch payloads are notifications, never metadata authority. Notifications are optional accelerators. Scheduled reconciliation is an allowed token-free path; release completion still requires public-catalog verification. See [Release process](RELEASE_PROCESS.md).

## Shared release infrastructure

The commit-pinned [distribution action](.github/actions/distribute/action.yml) is build-time infrastructure in Sentinel, independent of SentinelCore/runtime plugins. After public package validation it uses the child's repository-scoped token to conditionally update only its own approved root-manifest entry, preserve siblings, reject downgrades/concurrent metadata changes, and retry SHA conflicts. Unchanged reruns do not churn LastUpdate. Optional cross-repository credentials are confined to notification; exact public child/central verification always runs and has a 90-minute bound. Linux/Windows tests exercise missing/rejected notification, stale catalog, conflicts and permission failures. No child writes the central manifest; the old direct-entry updater is retired.

## Relay boundary

[Relay architecture](https://github.com/MarshalTitan/SentinelRelay/blob/d2401031bd20430c37d2bc0d64a98aa17c157954/ARCHITECTURE.md) is direct webhook delivery plus optional authenticated REST polling. Channel/user/character binding, freshness, checkpointing, fixed chat allowlists and default-off permissions constrain replies. Screenshots capture only the active FFXIV client area. No arbitrary remote execution, desktop capture, hosted relay dependency or Dreamforge coupling is part of the published design.

## First proving adapter boundary

[SRank PR #25](https://github.com/MarshalTitan/SRankSentinel/pull/25) uses `/sranknavtest on` while idle. Off/reload restores the legacy default. Only ordinary long approach uses Core; visible-entity/scan-range handoff releases its lease before existing parking/landing/tag/kill/return policy. SS and approximate-coordinate recovery remain outside this proving slice. Failed proving disables Sentinel while retaining the hunt; it never silently counts a legacy fallback as a shared-path pass.

Core owns one operation per adapter on the framework thread. Task completions return data only; old handles cannot stop a successor. An unconfirmed Stop prevents ownership transfer. This is consumer-local ownership, not a cross-plugin lock; another plugin must not command vnavmesh during the supervised test.

Readiness combines a consumer-assigned zone epoch, loading state, stable IsReady and negative BuildProgress. Missing/unknown IPC fails closed. Upstream exposes no mesh-territory ID, so the adapter's observed-readiness inference must be validated during real zoning. Shared landing projection is a bounded primitive; it does not choose hunt parking or change facing.

## Bounded opt-in landing — Core 0.4.1

[Core PR #4](https://github.com/MarshalTitan/SentinelCore/pull/4) adds RequireLanding=false by default and an optional ILandingNavigationAdapter capability without changing existing positional constructors, INavigationAdapter members or previous enum values. Radius arrival starts Landing for opted-in requests; it is not success. Stop only the owned follower and invalidate its query, retain the operation, then request synchronous native landing at bounded intervals. There is no delayed cleanup with authority over a replacement. Cancel/dispose/zone changes revoke ownership; retired handles and late queries cannot stop or replace successors.

Success requires InFlight=false, Grounded=true, destination bounds and stable ground confirmation (0.75s). Grounded=null means unknown. A fixed 20s landing deadline is independent of repeated submissions; drift/dependency loss/timeout fail diagnostically rather than remounting, retrying indefinitely or claiming arrival. The sanitized v1 export gains nullable Grounded physical evidence and typed Landing/GroundConfirmed/timeout/rejection transitions. Native submission is never completion evidence.

SRank 0.7.60.0 enables this only for its disabled/Idle deterministic probe. Its adapter checks flight/mount/combat/follower and local projected-floor bounds before the existing native general action 23; fresh cleared-flight plus stable local height/mesh evidence confirms ground. This physical inference has a scoped 0.7.60.0 probe PASS; actual ordinary-hunt integration remains gated. Existing crowd-aware hunt parking/facing, S/SS, tags and return remain consumer-owned and unchanged. The repeatable armed landing cancellation/resume creates a distinct new lease; it does not resurrect the retired operation. PvP remains unmigrated.

## Approved ordinary parking consumer stage — 2026-10-07

Candidate **0.7.61.0**, commit `5e23d52bd750ecbef74d9b0f9ba80c879aee135e`, in [SRank PR #25](https://github.com/MarshalTitan/SRankSentinel/pull/25), extends session opt-in to ordinary **pre-tag protected flight parking** only after the existing path AND landing-ground-connectivity validation. Core receives a one-use immutable approved route; its query phase here accepts prevalidated consumer data rather than issuing a new unprotected query. Fresh entity/zone/path/clearance checks precede following; zero parking retries forbid requery outside approval. Original point selection, crowd safety, preference bookkeeping, alignment/landing revalidation and kill/reset/tag/return semantics remain consumer-owned. Planned landing handoff cancels the Core lease before legacy landing and records the correlated ParkingLandingHandoff event/last Core state. SS, unprotected fallback and post-tag retreat remain legacy. Failure stops proving/Sentinel, retains the hunt and exports; off during shared parking returns to LocateMark for safe legacy resampling.

The user reports physical unmount/landing and confirms cancellation stopped movement and resume landed. Inspected 0.7.60.0 excerpts: ProbeCancelled for `2d7c66c4-9243-41ed-b792-a6ed043477d0` at **15:37:23.812 UTC**; distinct replacement `75ac0f50-ebca-443c-aad4-9c4cfe4c6fc5` recorded **Landing → Arrived / GroundConfirmed** at **15:37:29.918 UTC**, ready/current-zone mesh and Following=false. Classify **PASS — scoped physical landing/cancellation/replacement**, based on the human report plus inspected transition/session excerpts. PhysicalContext/Result fields and the full attachments were not readable/contained in the excerpts; do not claim independent inspection of Grounded/InFlight fields or every cancellation race. No repeat 0.7.60.0 test is required. This closes the isolated mechanics landing gate, not actual shared hunt policy integration.

The shared layer has no hunt center, crowd model, target scoring or tag semantics. Consumer-held approval includes route/zone/entity identity only in memory, is cleared on cancellation and is excluded from sanitized exports. Core's actor remains the sole movement owner; no approval/task continuation can submit a route or stop a successor. Published Core 0.4.1 APIs/packages are sufficient; no Core re-release or unrelated consumer upgrade is needed.

Reviewed priority edges: revoke the old lease before any legacy parking replan/fallback follower; death yields ownership before Raise recovery. Preserve a failed parking rollback marker so explicit off resamples through LocateMark even after halt already cancelled the operation. No automatic fallback is added.

Unconfirmed follower stop during a policy replan blocks any replacement submission and disables Sentinel. Explicit off likewise keeps the parking rollback marker until stop confirmation. This failure behavior is covered in isolated consumer tests.

Planned Landing and death handoffs also require follower stop confirmation. A failed check disables Sentinel before native landing/recovery can tick, preserves rollback and emits no successful ParkingLandingHandoff. Off resamples through LocateMark after a confirmed stop even when the held domain state is Landing.

## Sentinel Hub MVP — 2026-10-16 UTC

Hub is an optional independent API-15 plugin, `SentinelHub`, command `/shub`. It bundles exact Core/UI 0.4.1 packages; it does not install a Core service or change other consumers' pins. Hub owns its local configuration, inventory/status projections, fixed quick-open router, typed bounded fault journal and `sentinel.hub.v1` export. Its engines are independent of rendering; the Utilities registry contains inactive plans only in 0.1.

Public `InstalledPlugins` observations and source-verified settings commands are sufficient for the MVP. Read-only vnavmesh/Lifestream/RSR/Splatoon probes are isolated per dependency. Discovery failure invalidates observations; unload is rechecked before a settings command. No consumer config reading, private reflection, plugin enabling, profile application, movement, actions or chat transmission is present. Profiles selection/drift and Relay connection remain unknown rather than inferred.

Core remains the canonical owner of palette, styles, application shell, rail, cards, switches, status pills and ambient motion. Hub uses a stable window identity, retains expanded size separately from Modern collapse, supports Classic, and has a 480×500 logical minimum audited against Core and all eight rail destinations. Native rendering and input checks are automated; actual saved placement and controller behavior require in-game acceptance.

Future utilities remain staged: Anti-AFK, then Quest Convenience, then independently implemented Latency/Weaving compensation. Default OFF; explicit single ownership prevents duplicate HUD/Hub behavior. Keep the accepted submarine fix, user choices and unrelated prompts intact. Separate HUD cleanup follows supervised replacement validation. Latency engine/settings belong in Hub; HUD may optionally render its status without requiring Hub. Camera and all visual/editor modules remain in HUD. Optional shared preference contracts should live in Core, with consumer-local fallback.

Distribution bootstrap: authorize Hub's repository/identity in the shared action first; validate and publish the immutable installable ZIP; only then create its child manifest and add the central registry/candidate entry through a central PR. Child workflows never write central repo.json. Publication smoke verifies all currently public registered identities; new candidate identities are covered by the generator's public-asset validation before central publication.

## Anti-AFK optional ownership — 2026-10-16 UTC

Hub 0.2 isolates a synchronous inactivity-timer adapter/engine from UI. It preserves HUD's 10-second check interval and above-30-second threshold, validating finite values. No synthetic input, movement, chat, gameplay action or asynchronous continuation is introduced. Faults stop writes until a bounded retry and remain local to the utility.

Optional primitive IPC v1: HUD ProtocolVersion(int), Preference(bool), TryClaim(session token)->bool and Release(session token)->bool; Hub exposes AntiAfk.Enabled(bool). HUD suspends synchronously and guards the first/hot-reload callback before claim. The private in-memory GUID claim expires after 3 seconds without renewal; other/stale tokens cannot steal/release a replacement. Unknown compatible-peer state fails closed. Hub requires current acknowledgment while HUD is loaded and blocks legacy/unknown installed HUD, including disabled old installations that could be hot-loaded.

No consumer assembly is bundled or required. Tests compile a pinned copy of the actual HUD lease source only into the test runner. Hub absence preserves the retained HUD implementation/config. Explicit Import copies only the public saved boolean. Disabling Hub stops its writer before lease release; missing/abrupt peers are bounded by the lease/request guard. Exports add only enum state and check count, never the claim token or private config.

Quest Convenience and camera stay in HUD. HUD cleanup is explicitly separate and gated on supervised native/IPC/reload acceptance.

## Quest Convenience single-owner stage — Hub 0.3 / HUD 0.8.4.7

Anti-AFK's latest four-step supervised gate has a scoped user PASS; its engine/settings remain unchanged. Quest Convenience is a separate default-OFF module with an independent instance of HUD's existing short lease. Optional primitive IPC v1 exposes protocol version, packed three-preference integer, token-scoped claim/release and Hub's requested-enabled bool. Synchronous suspension clears pending cutscene/reward work before acknowledgment; the per-update request guard covers startup/hot reload. Missing/old Hub retains HUD behavior; unknown compatible-peer state yields. No required consumer assembly or private configuration reads are added.

Hub adapts accepted HUD native service/policies at **758068f68a76d72660fb6e2740f22d592130fdd7** through namespace/config type changes only. CI compares the complete source text, retaining live AgentCutscene addon-ID matching, AtkUnitBase callbacks without derived-layout reads, request-bound confirmation/deadline, manual dialogue choices and original reward ranking/fallback/completion behavior. A pure session wraps synchronous native updates: ownership loss, option change, logout/disposal and errors clear pending state; faults retry no faster than once per second. No task continuation can act after handoff. Logs/exports do not grant ownership.

Master ON owns all three options, including Off/Manual. Import explicitly copies the packed public values, enables only if an imported feature is active, and never rewrites HUD preferences or Anti-AFK. The sanitized export adds only a typed Quest state; native status strings, quest/reward text, settings and tokens are excluded. The bounded local native diagnostic buffer is not exported. Core/UI stays 0.4.1 in Hub and 0.3.1 in HUD.

HUD retains its native fallback pending [supervised replacement acceptance](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/QUEST_CONVENIENCE_MIGRATION.md). Camera/visual UI, navigation and Latency/Weaving ownership are unchanged.

## HUD engine retirement — Hub 0.3.1 / HUD 0.8.5

The user replied **PASS** at **2026-10-16 01:08 America/Toronto** to the latest Quest Convenience checklist: ordinary dialogue/manual choices, cutscene skipping, manual and chosen automatic rewards, and off/reload ownership behavior. The instruction identified **Hub 0.3.0.0 / HUD 0.8.4.7**; versions were not independently restated. Reward mode was not named and submarine was not separately confirmed. This closes that scoped replacement gate; it does not certify all modes, all original checklist cases, logout/dual-reload races or unreported scenarios. Accepted Hub native code and saved settings are unchanged by cleanup.

**Hub 0.3.1.0 / HUD 0.8.5.1** form the separate utility cleanup stage. HUD removes the Anti-AFK and Quest native services, framework call sites and action controls; its Convenience page shows retained preferences for explicit import. Schema 12, original preference values and v1 IPC import/claim/release contracts remain. Claims validate compatible requesting Hub and bounded tokens but have no native action callback. Hub changes only ownership guidance, metadata and compatibility tests; accepted engine/controller/configuration code and Core/UI pins (Hub 0.4.1, HUD 0.3.1) are unchanged. Camera/visual modules and six unrelated catalog identities remain unchanged.

HUD's compatibility bridges retain independent short leases solely for v1 peers. Preference getters read the original serialized values; no import/claim rewrites configuration. Removal of native services means no fallback writer can run when Hub releases its claim. Earlier ownership descriptions above apply to the dated 0.8.4.6/0.8.4.7 builds. Hub's existing requirement for fresh acknowledgment from loaded compatible HUD remains unchanged. Pure historical policy fixtures remain covered; no native action helper remains in cleaned HUD.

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

## Remote recovery access boundary — 2026-10-17 UTC

[SRank #28](https://github.com/MarshalTitan/SRankSentinel/pull/28) owns three fixed v1
string→JSON endpoints: `SRankSentinel.Remote.v1.Status`,
`SRankSentinel.Remote.v1.SkipCurrentKeepQueue`,
`SRankSentinel.Remote.v1.StopResetThroughUldah`. The input is an expected local character
key, never a command/method name. Schema `sentinel.srank.remote.v1` includes Version,
Success, Reason and bounded Status (loaded/enabled/ready, character, state/status text,
territory, active hunt, queue and recovery). Character binding is omitted from JSON.
Status is read-only. Synchronous framework/current-player guards reject unloaded,
wrong-character, initializing/loading, disabled or already-resetting mutations; skip
also requires a current hunt. Exceptions do not cross IPC or expose exception text.

UI and IPC share the exact extracted existing ManualSkip recovery methods. Reset keeps
the original queue-clear semantics and neither action implicitly enables Sentinel.
The original hunt implementation remains under its source-hash audit after only exact
constructor/teardown hooks are removed. No detection/navigation/tag/kill/SS policy changes.

[Relay #11](https://github.com/MarshalTitan/SentinelRelay/pull/11) owns external authorization:
independent default-OFF permission, exact configured channel/user and actual logged-in
character, bot/webhook rejection, bounded age, persisted checkpoint before mutation,
in-memory consumed high-water guard and current-reader generation. Pending reset is
one-shot, bound to character/channel/user/reader generation and expires 30 seconds after
the original Discord timestamp. Reload/pause/logout/settings changes/observed reader
interruption clear intent; newer generations revoke older intent. Player, permission,
source authorization and reader generation are rechecked immediately before IPC.
No asynchronous task retains authority to recover a later character.

Only fixed IPC names are called; incompatible/missing/malformed providers become
unavailable. A failed response delivery never retries an action. Results say recovery
was requested, not physically completed. Existing per-character webhook sends compact
timestamp-free responses with mentions disabled. Typed requested/rejected/confirmed/
executed/failed logs contain correlation ID, operation, configured character, resulting
state and fixed reason, excluding tokens/webhooks/Discord IDs/raw message/full status.

This IPC is a trusted installed-plugin interface, not authentication against malicious
in-process plugins. Local SRank operation never depends on Relay; Relay remains usable
without SRank. The contract is domain-specific and stays in its owning repositories;
published Core/UI pins and navigation proving remain untouched.

## Remote-control live distribution boundary — 2026-10-17 UTC

The user superseded the earlier remote-feature publication hold and selected normal
live updates for SRank 0.7.62.0 / Relay 0.5.0.6. Shipping does not enable controls:
existing/new profiles retain the false default until explicitly saved. Character,
source, reader-generation, replay and confirmation guards remain exactly as tested.
Native acceptance is still pending; publication does not advance movement/PvP gates.

Navigation PR #25 stays at `5e23d52bd750ecbef74d9b0f9ba80c879aee135e` and is not merged.
Any later movement integration must preserve the current published main, including
the 0.7.56 routing fixes and new remote contract, rather than overwriting it with an
older proving branch. No Core upgrade or movement policy changes accompany this release.

## Relay territory presentation — 2026-10-17 UTC

Relay 0.5.0.7 owns map-name presentation for the existing SRank remote-status snapshot.
On the framework thread, resolve the snapshot's numeric Territory using Dalamud's
localized TerritoryType.PlaceName data. Retain the numeric ID and fall back to it if
the row, name or sheet is unavailable. Bound/sanitize the label for Discord.
This adds no IPC fields, domain policy, extra action dispatch, configuration migration,
Core changes or plugin-to-plugin dependency. Lookup exceptions are isolated from the
already accepted action and its result delivery. SRank remains 0.7.62.0/v1.

## Completed utility UI transfer and Profiles DTR — 2026-10-17 UTC

HUD/Hub remove presentation-only migration pages/import controls after both users copied
preferences. Serialized legacy values, v1 bridges and bounded legacy ownership safeguards
remain compatible; native utility engines and existing Hub opt-ins are unchanged.
Hidden HUD legacy content IDs retain their ordinal and render Camera if encountered.

Profiles owns its optional server-info entry through Dalamud's public IDtrBar API.
It reads LastAppliedProfile plus the existing DriftDetector and apply coordinator, never
SelectedProfile as activation. No auto-apply or new Hub status contract is introduced.
A persisted last-applied name is history; the current explicit-state drift warning prevents
it implying successful startup restoration. One stable entry updates at most twice per
second, honors user visibility/order, hides while logged out/Off and removes callback/entry
on disposal. Click opens settings only. Default OFF is additive without schema migration.
This single-consumer adapter belongs in Profiles, not Core or a mandatory Hub service.

## Passive collection ownership — Hub 0.5.0.0, 2026-10-17 UTC

Mount Collection belongs entirely to Hub and has no dependency on other utilities or consumer assemblies. An incremental framework-thread Lumina builder reads Mount/Item/Quest/Achievement/SpecialShop relationships. Sentinel owns six independently authored factual track definitions with official provenance; missing source/expansion/availability remains typed Unknown. Market eligibility is distinct from current market listings; BGM uniqueness is limited to the included mount database. See the [field-by-field audit](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/MOUNT_COLLECTION_METADATA.md).

Public Dalamud unlock/player/current-mount/context/texture APIs provide observations. A separate synchronous adapter copies only four loaded 35-slot main bags; partial/unloaded/invalid/symbolic inventory is unknown. Trial-token costs require recognized currency modes, direct item keys, one ordinary untradable Totem cost, zero collectability and one non-HQ reward. No inferred 99/run count, retainer access or inventory action. Ephemeral own-character snapshots clear on logout/session/territory/readiness/failure. No collection/inventory/other-player IDs enter configuration or diagnostics.

The opt-in context subscription revalidates object, own session, territory, player/mount, setting and lifetime on click, then opens Hub only. No native mount hooks or target-tooltip patching. Appended page ID preserves prior preferences; Core's existing layout option fits nine pages at the unchanged minimum. Utility algorithms/settings and exact Core/UI 0.4.1 remain unchanged.

## Offline mount acquisition enrichment — Hub 0.5.1.0, 2026-10-17 UTC

Mount Collection merges independently traversed local sheets with an embedded, dated FFXIV Collect acquisition/patch snapshot under its creator's explicit reuse invitation. It requires numeric ID plus exact case-insensitive English identity; missing/drifted identities remain unapplied and counted. Major release patches map to expansions; unknown/future/malformed values stay Unknown. Community provenance is explicit and separate from native unlock state and current availability.

GilShopItem parent keys resolve GilShop entries, NQ base prices and explicit quest/achievement/state/festival requirements. Direct-item special-shop costs have currency-mode/type/collectability guards; unresolved aliases remain labeled unresolved and uncounted. Original Edelina and official product URL/title facts augment source display without third-party images/prose. All UI names/icons and character unlock/inventory data remain local.

Source page buttons are explicit user actions with a fixed HTTPS host/path allowlist. There are no API calls during collection browsing or automatic metadata changes. A separate review-only workflow fetches one bounded candidate snapshot and never commits or deploys it. Metadata replacements require permission/provenance review and the ordinary tested release. No target hook, external character query, utility/native algorithm or Core change accompanies this enrichment.

## Independent fashion catalog and shared actor lookup — Hub 0.6.0.0, 2026-10-18 UTC

Fashion owns its policy, bounded Lumina builder, lazy controller, ephemeral own-character observations, metadata resources and responsive panel. It does not depend on Mount runtime or utility settings. IDs/names/icons and action-20086 item relationships come from local sheets. Exact ID/English identity gates community source/patch metadata; market/trade flags come from mapped local items. Retired Facewear IDs 22/25/26/32 are verified exclusions. Dated Sentinel official corrections are separate JSON and expire to Unknown; absent store/availability data is not converted to No.

One PlayerIdentificationMenu replaces the old MountContextMenu subscription. Existing Mount preferences survive; Fashion defaults OFF. On opening a normal player context menu, it captures a ten-second numeric ticket without actor/name/pointer retention. On a framework tick it re-fetches and validates object/entity/slot plus own session/territory, options, readiness and lifetime. Public mount state remains the Mount input; only opted-in Fashion reads typed OrnamentData.OrnamentId after draw/loading/transformation guards. It never substitutes the auto-umbrella preference or dereferences the ornament-object pointer. It rechecks the object-table entry after the read. No unmanaged hook, copied offsets, setup method, target-info/tooltip patch, action send or external character query is introduced.

Click-time results are informational snapshots, distinguish None/Off/UnknownId/Unavailable and can open either page; they clear on login/session/territory/options/disposal boundaries. Mount-only mode still offers the item only on mounted players. The tenth navigation icon uses Core's existing per-consumer rail-size option at the unchanged 480x500 minimum; no Core renderer/theme copy or package update. Native fixture compilation used FFXIVClientStructs 7.57.0.9386; real game replication remains a supervised gate.


## Hub 0.7.0.0 — release and scoped acceptance (2026-10-18)

[Hub release](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.7.0.0), source `8e449cd4e75001a277ffdce2ca45e725801f1293`, [release PR #15](https://github.com/MarshalTitan/SentinelHub/pull/15). The final focused gate passed at **16:13 America/Toronto**: the user confirmed compact Anti-AFK with extra text gone, Activity working after reload, and better card spacing at wide/narrow sizes. Earlier responsive-button/pause-removal, Health feedback, Anti-AFK active-check/Off and Inspector menu/accessory/emote results retain their exact scope. Unreported scenarios are not retroactively marked PASS.

Deliver Health/Dependency Doctor, sanitized optional Diagnostics, reviewed Compatibility, passive Mount/Fashion/supported-loop-emote Inspector, and bounded session-only Activity. Candidate barding, global pause and settings backup/restore are omitted. Core/UI remain exactly **0.4.1**; Mount/Fashion data/layout/track/token code and accepted native utility engines are unchanged. No consumer release or new metadata import is included.

Live faults and Activity stay in RAM (64 faults / 200 grouped events); they clear with Hub reload/game close. Startup retires only the earlier exact recent-activity.json. Explicit Export atomically replaces one diagnostics/sentinel-diagnostics.zip; saved preferences and older user exports remain intact. Tight cards preserve canonical padding, both themes, resizing, responsive actions and input behavior. Current engine-free HUD needs no obsolete handoff; older engine-bearing builds retain safeguards.

[Main validation/publication run 39162571980](https://github.com/MarshalTitan/SentinelHub/actions/runs/39162571980) passed 107 policy groups / **1990 native UI cases**, typed ornament/emote fixtures (FFXIVClientStructs 7.57.0.9386), input/collapse/stack and package/exact Core checks, with zero compiler warnings/errors. The publish script validates the downloaded public ZIP and requires its hash to equal the tested main CI artifact. Public asset metadata: SentinelHub.zip, 429065 bytes, SHA256 `7a7ded95f95e5d7fc581f7d64ca4736518c88c6e22fd7f6dfe26e0edc6e8367b` (metadata read; byte equality is pipeline-verified).

Authoritative child promotion commit: `d7549f53fe7b2c0e4104d7c07ad36bd2d4851208`. This reconciliation copies its **exact 0.7.0.0 Hub object** into the central catalog and preserves all seven other entries (eight total). Package publication and child promotion precede central reconciliation; optional notification did not start an immediate central updater, so the normal distribution verifier waits for this catalog update. Strict central validation and Windows/Linux distribution checks are required before merge; the publisher must then observe exact public equality.

Separate Sentinel-owned policies/services/panels handle health, provider projection, diagnostics, compatibility, inspection and events. Health separates inventory/runtime/dev/catalog/readiness and safely projects SRank primitives; unsupported contracts stay explicit. Inspector revalidates numeric actor/session/zone/lifetime tickets on the framework thread, and recognizes emotes only from explicit matching loop state. No new unmanaged hook or target-tooltip patch. The attributed 201-emote source snapshot is identity-gated; current obtainability remains Unknown. See [Hub audit](https://github.com/MarshalTitan/SentinelHub/blob/v0.7.0.0/docs/OPERATIONS_EXPANSION.md).

Optional activity/health/diagnostic contracts create no mandatory Hub dependency. Global pause and restoration IPC/services are absent. Stable saved page/utility preferences survive; retired candidate event codes remain invalid. No automatic history I/O remains apart from exact legacy-file retirement. Diagnostics writes only after explicit user export.

## Hub scheduling and Profiles overview — 2026-10-26

Hub 0.7.1.0 shares an event-invalidated plugin inventory with a bounded 60-second fallback. Health/Compatibility and Activity reuse snapshots. Closed collections and inactive Inspector remain dormant. Quest wakes for addon/condition changes with a 100-ms visibility fallback; accepted native timing and legacy ownership protection remain intact. Latency performs a mandatory pre-enable conflict scan and bounded active scans; native callbacks use conservative cached eligibility and named-module checks without full process enumeration.

Profiles 0.2.1.8 owns the versioned cached names/stable IDs, selected/last-applied, drift and busy projection. Revision notifications invalidate Hub's cache. Framework-thread Open selects/opens the existing editor without applying profiles or modifying plugin rules. No mandatory consumer dependency or configuration migration is added. Hub retains Core/UI 0.4.1; Profiles retains 0.3.1. [Contract](https://github.com/MarshalTitan/SentinelProfiles/blob/main/docs/HUB_IPC.md), [scheduling and limits](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/PERFORMANCE_PROFILES.md). Live validation remains pending.

## Hub Treasure Maps — 0.8.0.0, 2026-10-27

Treasure Maps adds a default-Off module with a shared controller for the full page and independent floating queue. Structured Party map links (Alliance opt-in) retain owner/home world, exact territory/map variant, signed raw coordinates, payload bytes and receipt time. Queues are persisted in Hub's local configuration by character content ID; Complete removes immediately, a single RAM Undo slot lasts 15 seconds, and Delete/reorder/explicit extra copies preserve independent owners. Share restores the real game flag and copies `/p <flag>` for manual sending through normal chat.

Chat, key-item and optional native map-view notifications feed a bounded ingress queue; game APIs and cached Lumina rank/spot/Level.Map resolution run on the framework thread. Idle ticks return before clocks/service reads/allocations. No repeated history scan, full inventory polling, background game APIs, network service or required peer plugin is added. Native observation forwards Original once and validates signature uniqueness/opcode/text bounds; runtime ABI and in-game behavior remain unverified by automated tests. Existing performance scheduling, utility behavior and Core/UI 0.4.1 are preserved. [Implementation/API/reference audit](https://github.com/MarshalTitan/SentinelHub/blob/v0.8.0.0/docs/TREASURE_MAPS.md).

## Treasure display binding correction — Hub 0.8.0.1, 2026-10-27

The initial generic singleton signature selected an unrelated one-argument UI helper instead of the treasure display function. The corrected observer binds the caller's rank/spot/mode register setup and independently validates the target handler's argument reads in the scanner's pristine image. Signed rel32 resolution, unique-match and executable bounds checks precede hook installation. Original forwarding, framework-thread processing, bounded ingress and dormant idle scheduling are unchanged.

Offline inspection of game 2026.10.16.0000.0000 finds one call at RVA 8E2F94 targeting CFB710 with the expected manager/rank/spot/mode ABI. Runtime code contains signatures and validation rather than fixed addresses. No packet parser, game binary or additional dependency is shipped. Actual in-game map opening remains distinct from offline ABI validation. [Binding audit](https://github.com/MarshalTitan/SentinelHub/blob/v0.8.0.1/docs/TREASURE_MAPS.md).

## Floating Treasure Queue close state — Hub 0.8.0.2, 2026-10-27

The floating queue persists native close state in PostDraw, after Dalamud applies the title-bar X and before the following PreOpenCheck can restore the saved open preference. OnClose is idempotent, preventing a second save when the host sends its deferred callback. Hub's Show/Hide control and the independent window share the same preference; queue data and remembered geometry are unchanged. No framework scheduling, game-hook or decipher-binding changes accompany this UI correction.

## Treasure queue UI parity — Hub 0.8.1.0, 2026-10-28 America/Toronto

One shared row renderer provides Open Flag, Share, Complete, visible boundary-aware Up/Down arrows and More in both views. Compact mode omits receipt timestamps; it no longer truncates the floating queue or hides actions on later entries. Natural-width buttons wrap within the content edge. Native MenuItem content replaces negative-width popup buttons, allowing independent auto-sized popup windows, viewport repositioning and correct clipping/input isolation.

The existing controller owns queue order, coalesced persistence, Next Map and Complete/Undo. Detection, chat, sharing, native hooks, window X behavior, settings and Core/UI 0.4.1 are unchanged. UI request guards suppress invalid boundary moves; no background work or polling is added.


## Treasure queue icons and drag ordering — Hub 0.8.1.1, 2026-10-28 America/Toronto

The shared owner/location renderer uses the existing icon font for a grip and icon-labeled More actions. Native ImGui owns drag capture and popup sizing/clipping/viewport placement. Links open the exact saved flag on click; a delivered drop emits one source/target identity request with before/after placement. Native payloads hold only a 16-byte entry identifier, not game pointers or borrowed data. Queue windows accept the same local payload for cross-window rearrangement.

MoveRelative removes/inserts once and rebuilds only after a real change. Self, already-adjacent and missing/stale identities retain the snapshot and schedule no save. Existing epoch/thread guards and coalesced persistence apply. No decipher hook, game/chat adapter, dependency or idle framework scheduling change accompanies this update; Core/UI remain 0.4.1. Complete/Undo, Next Map and floating close behavior are retained.


## Treasure queue card presentation — Hub 0.8.2.0, 2026-10-28 America/Toronto

The shared queue renderer draws dark rounded cards, teal accents, blue underlined locations and outlined icon buttons. Wide cards place metadata beside actions; narrow cards stack and wrap controls inside the card inset. Card backgrounds are ordinary draw-list geometry, not per-row child windows. More retains its independent intrinsic native popup and viewport placement. The floating native window uses the matching palette without replacing close/collapse or saved geometry.

Card presentation arrays reuse formatted IDs, labels, timestamps and measured geometry by queue snapshot, width, font/scale and relevant style metrics. Caption and glyph strings are cached. Work occurs only in visible UI; the controller, native/game/chat adapters, dependencies and background scheduling are unchanged. Existing link/drag actions, order persistence, Next, Complete/Undo and X/Show/Hide remain intact. Core/UI stay 0.4.1.


## Treasure queue Core shell — Hub 0.8.2.1, 2026-10-28 America/Toronto

The floating queue adopts the existing pinned Core/UI 0.4.1 Modern 2 AppShell, custom-header chrome and full-bleed style scope, matching Hub's main shell. Core owns the compact header, map rail, unified navy canvas, ambient background and scrollable content child. Retained delegates/state prevent per-frame callback creation; Hub and system reduced-motion preferences flow into Core. Classic remains an opt-in-preserving native-title renderer.

The existing dark card renderer and its teal accents, blue links, outlined controls, responsive geometry, caches and actions are unchanged. Core minimize/expand persists FloatingCollapsed and preserves expanded native-pixel geometry. Window dimensions/constraints are passed in logical units so Dalamud scales once. Transition frames cannot replace saved expanded height with header height. Idempotent close saves the shared Show/Hide preference. Closed/minimized views do not read/draw the queue; shell state is disposed on unload. No controller, native adapter, hook, dependency pin or background scheduling changes are introduced.

## Death Recaps delivery — 2026-11-01 America/Toronto

Hub 0.9.0.0 owns saved Death Recaps, privacy, PvE/PvP historical review and the compact popup. HUD 0.8.9.0 retains ownership of the live Targeting Me Counter, classification and its existing 125 ms scan. HUD seals a compressed 30-second history before its death clear and exposes only bounded immutable completed-death snapshots through SentinelHUD.Deaths.v1. Hub does not scan enemies for targeting history or read private HUD state. No PvPSentinel movement/combat/strategy integration is added.

Hub has bounded duty-only HP/shield/status observations, optional PvE party actors, cached metadata and coalesced atomic local persistence from immutable worker snapshots. Direct action effects are a separate experimental opt-in with binding/ownership guards; unknown fatal attribution remains Unknown. Observed targeters never become assumed damage sources. Core/UI pins stay Hub 0.4.1 and HUD 0.3.1. Existing Treasure Maps and performance behaviour are preserved. [Evidence/limits](https://github.com/MarshalTitan/SentinelHub/blob/v0.9.0.0/docs/DEATH_RECAPS.md).


## HUD selection persistence and Relay alert routing — 2026-11-16 America/Toronto

HUD stores the same JSON array of currency IDs, but the fixed-size property makes the typed reader replace defaults rather than append to the default Gil selection. Empty selections stay empty; missing data still defaults to Gil. The existing configuration coordinator saves each edit. Relay uses the existing incoming/outgoing distinction after per-character channel and pause checks. For incoming tells, the first webhook payload carries one alert and only the configured valid mention recipient. Other channels keep their keyword rules; there is no new route, credential or authorization requirement.

## Relay keyword admission - 2026-11-21 America/Toronto

Relay 0.5.0.10 uses one `InboundChatRelay` admission/batching path: an enabled normal chat filter or a matching rule watching that channel admits the message. Global pause and a configured protected webhook remain mandatory; Plugin retains validated endpoint and active-character checks before capture and queueing. Existing `KeywordMatcher` and formatter semantics are unchanged. One formatted payload sequence combines all relevant matches; it is not a second send route. Keyword-only rewards admit matching lines before the existing quiet-period/size batching, while normally enabled rewards retain all recognized lines.

Saved-rule arrows show only the rule's assigned channels through `ChannelPolicy.GetLabel()`. Expansion is transient window state, defaults collapsed and resets on character change. Keyword IDs, modes, pings, channel lists and configuration schema remain unchanged. Published source is the stable 0.5 line; the separate unreleased mobile foundation remains excluded.

