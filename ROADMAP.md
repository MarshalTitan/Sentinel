# Roadmap

## Release policy and validation priorities

Every plugin goes through the [Hub compatibility gate](RELEASE_PROCESS.md). New releases must preserve independent installation, Profiles discovery and explicit automation permissions. Keep the registration and test evidence current when a capability changes.

The next validation priorities are [supervised game checks](TEST_MATRIX.md) for concurrent character sessions, verified inventory moves, inn and repair transitions, vendor and appraiser receipts, provider conflicts and completion data. Broader NPC navigation, automatic stack splitting, expert recipes and additional verified acquisition locations remain separate development work.

## Companion follow-up

The seven companions are individually installable. Run the [two-player checks](TEST_MATRIX.md) using the [current versions](RELEASE_PROCESS.md) and record the exact plugin versions with each finding. Keep the first in-game pass focused on these boundaries.

| Area | What to validate | Current limit |
| --- | --- | --- |
| Spoils | Compare queue hints, observed gil and loot against a full party session. | Confirm attribution, dungeon stages and prices manually. |
| Farms | Verify wipe and clear boundaries, timing, tokens and dry streaks. | A drop is distinct from a personal acquisition. Confirm uncertain winners. |
| Reset | Check daily and weekly boundaries, offline rollover and per-character history. | Raid and hunt rewards need manual confirmation. Some flags require opening the corresponding game window. |
| Rewind | Reproduce a known issue and compare the chronological export with what both testers observed. Check privacy and frame pacing. | Short transitions can escape sampling. Plugins provide selected events. Screenshot approval applies to a timeline image only. |
| Duo | Reconnect two friends across a restart, revoke one grant and verify isolation. Test the manual fallback. | Simultaneous connections are required. A disconnected peer can retain last-known data. |
| Goals | Compare the first counter, gains, completion and daily history with the native log. | Not every achievement supplies a numerical counter. Missing activity dates cannot be reconstructed. |
| Inventory | Revisit each observed store, move an item manually and compare totals and timestamps. Check protections on valuable gear. | Cached storage can be stale. Recommendations depend on available metadata. Selling, discarding, moving, desynthesizing and hand-ins stay outside Inventory. |
| Hub and HUD | Verify card layout persistence, advisory supply warnings and both HUD sharing switches. Repeat with each provider unloaded. | Both interfaces depend on optional, local provider data. Keep custom goal labels and Duo keys private. |

Sentinel Adventures remains postponed.

## Obsidian follow-up

All 13 plugins support Obsidian. Check the 350 Hub scenes across 1,126 mapped territories, including shared scenes. Test the 47 S and three SS illustrations against live names and portraits, especially across rapid changes. Prioritize feedback on glyphs, slider contrast, high DPI, overlays and movement frame pacing. Scheduler supplies the read-only fishing window to Goals and Hub’s **Up next** Big Fish row. Compare the displayed minutes, open and busy states in game and check the fallback with Scheduler disabled.

## Hub Readiness follow-up

Live testing confirmed that main-tank stance, meals and repairs worked on Hub 0.11.0.1. Extraction reached the slot selection step and timed out. [Hub 0.11.0.2](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.11.0.2) adds the missing action. Next, confirm consecutive spiritbond resets, materia gains, intact melds and optional saddlebag returns in game. See the [test matrix](TEST_MATRIX.md).

## Compact UI delivery

The supported plugins use compact headers and navigation, independent background opacity, and their bundled crests. Hub also has compact status and collection rows. The remaining acceptance step is the in-game visual and restart pass in the [test matrix](TEST_MATRIX.md).

> NAVIGATION DELIVERY - 27 November 2026: shared Modern presentation and the focused SRank panel polish are published in Core 0.4.1.3, SRank 0.7.79.0, HUD 0.8.9.7, Hub 0.9.0.5, Profiles 0.2.1.17, Classy 0.8.6.3 and Relay stable 0.5.0.12. Gameplay/services remain unchanged; native automated UI validation is distinct from in-game acceptance. See [versions, scope and validation](docs/NAVIGATION_POLISH.md).

> CURRENT SUPPORT OVERRIDE - 21 November 2026: PvPSentinel, SentinelHunts, SentinelRemote and MinionFrontline are retired and unsupported. Older dated versions, procedures and acceptance records below are historical evidence, not installation or future-publication instructions. See [retirement status](docs/RETIREMENTS.md). Existing supported plugin behavior and Relay remote capabilities are preserved.

Baseline: [verified inventory](SENTINEL_ECOSYSTEM.md). The user confirmed this execution order on 2026-10-06 America/Toronto:

1. Sentinel Modern 2 / Core 0.3: published; released consumers retain package 0.3.1.
2. Release/workflow cleanup: implemented and merged across all six children; next genuine release will exercise changed publication end-to-end.
3. Current-build acceptance baseline: initial live results recorded; partial acceptance is sufficient for Phase 3 design/tests, with specific UI/restart/facing and untested gameplay gates retained.
4. Shared navigation and diagnostics foundations: Core 0.4.1.0 published with passing isolated tests; supervised consumer proof pending.
5. SRankSentinel incremental reliability migration: PR #25 prepares session-only opt-in ordinary approach; do not merge/publish before live proof.
6. Sentinel Hub: explicitly reprioritized by the 2026-10-16 MVP brief; see current Hub section.
7. Sentinel Trains: consumes proven shared navigation.

Hub was explicitly reprioritized by the 2026-10-16 MVP brief. Trains remains deferred until its shared-navigation prerequisites are proven.

## P0 — Preserve live behavior and obtain current evidence

| Track | Evidence/status | Next deliverable and exit gate |
|---|---|---|
| HUD cutscene safety | User's submarine skipping retest PASS on 2026-10-06; other choice/reward behavior not tested. | Preserve the working skip path; check unrelated choice isolation at the next normal opportunity. No blanket all-cutscene acceptance. |
| Configuration/UI | HUD/Classy/Profiles minimize/restore and Classy controller PASS by user report; Profiles actions clipping and full-game-restart limitation remain. | Isolated UI work: narrower responsive widths, Profiles action layout and SRank history height; preserve saved layouts and input behavior. Distinguish selected profile from active plugin states after full restart. |
| Catalog health | Six supported child/central entries; retired feeds and publishers withdrawn. | Continue checking release-to-catalog completion and warnings; preserve supported entries; do not restore retired identities. |

## P1 — Close verified gaps

- **Release enforcement — completed:** shared action, optional notification/unconditional exact verification, PR-safe Classy publication, immutable assets, all seven child promotion paths, legacy cleanup and policy CI are merged. Tests/smoke and remaining next-release evidence are in the [audit](docs/RELEASE_INFRASTRUCTURE_AUDIT.md). No new plugin release was needed.
- **Profiles restart semantics — still open:** user reports profiles remain proper until a full game restart, while last-applied is displayed. This does not identify whether selection, active plugin states or both change. Compare these separately before changing startup behavior; saved profiles must not be declared lost. No silent continuous enforcement/native collection migration.
- **Responsive UI — Profiles 0.2.1.3 shipped independently; visual/controller proof pending, other consumers still backlog:** fix Profiles PROFILE ACTIONS clipping; allow smaller supported widths across consumers with wrapping/reflow and reachable controls; preserve stored sizes/positions, Classic and controller/keyboard behavior. Audit Core shell and consumer limits before lowering minima. In SRank, bottom-anchor Clear History controls and allocate remaining panel height to scrollable SPAWN REPORTS so taller windows expose more than two rows. Keep UI fixes separate from navigation.
- **SRank facing — current reported defect:** ordinary travel, fluid flight, configured-% Tomahawk and reward-wait/return passed, but arrival still faces away or sideways. Investigate the bounded parking/facing policy independently; preserve the accepted tag and movement-after-tag behavior.
- **SRank history/credit:** enabled-expansion recording, reward matching, one report list, clear control and tagged activity presentation are in source. Verify positive receipt correlation in-game; capped currency, missing reward lines and localization can leave a valid tag credit-unconfirmed. Do not equate a kill report with personal credit.

## Sentinel Hub and Sentinel Trains — confirmed future scope

**Hub** is an ecosystem control center, not a replacement for individual plugins. Show installed Sentinel plugins, versions, dependency health, readiness/connection status, quick-open actions, Profiles status and shared diagnostics. Eventually reduce duplicated ecosystem/dependency pages where appropriate. Hub 0.1 consumes ecosystem state and performs no gameplay actions. Future opt-in nonvisual utilities follow separate migration gates.

**Trains** is an A-rank hunt-train automation plugin. Intended flow: train/conductor report → world/instance travel → nearest usable aetheryte → conductor/map flag → continuous flight → safe arrival → single tag → next flag. Consume shared Sentinel navigation; do not create another independent movement stack. Preserve SRankSentinel. The retired experiment must not be republished.

## Current execution gate

The [2026-10-06 live acceptance record](TEST_MATRIX.md#current-build-supervised-acceptance) justified Phase 3. Core 0.4 is now published and tested; [SRank PR #25](https://github.com/MarshalTitan/SRankSentinel/pull/25) awaits a **supervised opt-in proving run** before merge or catalog release. This does not close all Phase 2 gates. UI fixes, Profiles full-restart diagnosis and HUD unrelated choices remain separate work. No blanket migration/release readiness is implied.

Preserve the working SRank travel flow as the reference and rollback path. A new supervised SRank test of the prepared shared implementation is required before broader rollout; an old-implementation pass cannot satisfy that gate. The historical Hub deferral is superseded by the 2026-10-16 MVP brief; Trains remains deferred. PvPSentinel migration, map acceptance and native combat expansion are withdrawn from the active roadmap.

## P2 — Shared foundations after evidence

Implemented in Core 0.4: operation ownership/cancellation, stale-result rejection, zone/build readiness, distinct query/follow phases, waypoint-progress stalls, bounded retries, mount/takeoff/flight changes, landing projection and sanitized correlated diagnostics. Existing Core APIs and UI source remain compatible. Core PR #2 is merged/released; SRank PR #25 is the controlled proving candidate. See [foundation evidence and gate](docs/NAVIGATION_FOUNDATION.md). Retain plugin-owned strategy and independent consumption.

SRank migration must preserve hunt parking, S/SS staging, one tag per real pull, positive reset/death evidence and recovery. Prove zone-mesh readiness, mount/takeoff, continuous flight and usable-aetheryte selection before broad rollout.

Former Frontline Brain plans and map/combat acceptance records below are historical engineering context only. They do not authorize development or publication of the retired project.

Close roadmap items only with a source/release link plus automated evidence and, where required, the user's in-game result. Record outstanding testing even when code is already published. The separate MINION project is not a dependency or proof of Dalamud readiness.

### Proving coverage correction — 2026-10-07

Two 0.7.56.0 hunts exercised the legacy visible-mark/parking branch with zero shared operations; the session exporter retained both. Stop requesting repeated natural spawns as the next test. First prepare repeatable controlled coverage of shared movement without weakening mark detection, protected parking or landing policy. A mechanics-only probe cannot close the end-to-end hunt gate. No further user test is requested until that procedure is ready; PR #25 stays unmerged and PvP migration remains blocked. See [the evidence record](TEST_MATRIX.md#repeated-bypass--2026-10-07-0159-americatoronto).

### Deterministic proving candidate — 2026-10-07

SRank PR #25 now prepares 0.7.59.0 with a session-only anchor-and-return probe. CI, release-infrastructure checks and the sibling SentinelHunts build pass. The next supervised gate no longer depends on an S-rank spawn: prove zoning readiness, required flight, arrival, cancellation and immediate replacement in a safe outdoor zone. This mechanics probe does not close the later end-to-end hunt gate. Keep PR #25 unreleased and PvP migration blocked until the required evidence passes.

### Shared flight evidence — 2026-10-07 10:56 America/Toronto

The first genuine Core operation on SRank 0.7.59.0 completed readiness, mount, takeoff, pathfinding and following with zero retries; the user reports successful travel. Final InFlight=true means landing remains open. Next prove cancellation and immediate replacement on the same build, then address the controlled hunt landing/handoff gate. No release or PvP migration is authorized by this partial pass. See TEST_MATRIX.md for the exact evidence.

### Cancellation evidence and landing gate — 2026-10-07 11:03 America/Toronto

The user reports successful flight-path cancellation and replacement on 0.7.59.0; pasted chat confirms stop, replacement arrival and OFF with three shared operations. Record this scoped live pass without claiming independent review of the inaccessible new attachments or a pending-query race. Landing remains open. Stop repeating this probe; prepare an explicit bounded landing handoff with ground confirmation and cancellation tests before the next supervised request. Preserve SRank's crowd-aware parking policy and the outstanding end-to-end hunt gate. No PR #25 release or PvP migration yet.

## Active work queue — 2026-10-07

| Priority / track | State | Next action / gate |
|---|---|---|
| Shared landing mechanics | Scoped 0.7.60.0 live PASS; Core 0.4.1 remains published | Closed isolated landing/cancellation/resume gate. Do not repeat the probe. |
| Controlled ordinary-hunt adoption | 0.7.61.0 approved protected parking candidate; final build/Hunts/policy CI passed | Supervise one actual shared ordinary pre-tag route and unchanged safe landing/tag/kill/return. Keep PR #25 unpublished; returned evidence automatically resumes engineering. |
| PvP baseline / shared adoption | Live baseline untouched; migration blocked | Obtain current map-specific baseline and passed supervised SRank adoption before movement migration. |
| Responsive UI / Profiles clipping / SRank history | Profiles 0.2.1.3 published separately; visual proof pending; other consumers backlog | Audit/repair in separate changes; never include in navigation proving build. |
| Profiles full-restart semantics / HUD unrelated choices / SRank facing | Narrow live diagnosis outstanding | Use naturally available evidence; preserve existing working behavior. |
| Catalog/release maintenance | Seven entries preserved | Carry token-free verification and routine reconciliation forward without gameplay changes. |
| Hub / Trains | Hub 0.1.0.0 published by explicit reprioritization; Trains deferred | Hub dashboard acceptance; Trains still depends on proven navigation. |

Live evidence automatically resumes engineering under the operating agreement. Pending human validation does not require pausing independent low-risk work; isolate it so the proving build stays reproducible. This landing candidate supersedes the dated earlier requests above. Successful probe mechanics will not alone close the ordinary-hunt or PvP gates.

## Landing PASS and ordinary-hunt gate — 2026-10-07 11:43 America/Toronto

The user reports physical unmount/landing and confirms cancellation stopped movement and resume landed. Inspected 0.7.60.0 excerpts: ProbeCancelled for `2d7c66c4-9243-41ed-b792-a6ed043477d0` at **15:37:23.812 UTC**; distinct replacement `75ac0f50-ebca-443c-aad4-9c4cfe4c6fc5` recorded **Landing → Arrived / GroundConfirmed** at **15:37:29.918 UTC**, ready/current-zone mesh and Following=false. Classify **PASS — scoped physical landing/cancellation/replacement**, based on the human report plus inspected transition/session excerpts. PhysicalContext/Result fields and the full attachments were not readable/contained in the excerpts; do not claim independent inspection of Grounded/InFlight fields or every cancellation race. No repeat 0.7.60.0 test is required. This closes the isolated mechanics landing gate, not actual shared hunt policy integration.

Candidate **0.7.61.0**, commit `5e23d52bd750ecbef74d9b0f9ba80c879aee135e`, in [SRank PR #25](https://github.com/MarshalTitan/SRankSentinel/pull/25), extends session opt-in to ordinary **pre-tag protected flight parking** only after the existing path AND landing-ground-connectivity validation. Core receives a one-use immutable approved route; its query phase here accepts prevalidated consumer data rather than issuing a new unprotected query. Fresh entity/zone/path/clearance checks precede following; zero parking retries forbid requery outside approval. Original point selection, crowd safety, preference bookkeeping, alignment/landing revalidation and kill/reset/tag/return semantics remain consumer-owned. Planned landing handoff cancels the Core lease before legacy landing and records the correlated ParkingLandingHandoff event/last Core state. SS, unprotected fallback and post-tag retreat remain legacy. Failure stops proving/Sentinel, retains the hunt and exports; off during shared parking returns to LocateMark for safe legacy resampling.

Next real-game gate: one ordinary report on the new candidate, shared protected parking **Following** and same-ID safe landing handoff, physical landing, one configured-threshold tag, normal retreat, positive kill/reward wait and Ul'dah return. No new probe or duplicate UI acceptance is requested. Use NAVIGATION_FOUNDATION.md for the verified artifact, shortest procedure and rollback. PvP remains blocked until this supervised integration and its own current-build baseline pass. Other low-risk backlog work must stay in separate PRs/builds.

## Sentinel Hub MVP — 2026-10-16 UTC

**Explicit reprioritization:** the user's Hub build brief supersedes the earlier Hub-only deferral. Trains and shared-navigation acceptance remain gated separately. No SRank/PvP gameplay or HUD utility migration is included.

| Track | Current state | Next gate |
|---|---|---|
| Hub 0.1.0.0 | Published/cataloged optional MVP; automated validation clean | [Supervised acceptance](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/ACCEPTANCE.md): inventory, quick-open, narrow UI/minimize/reload, diagnostics, consumers with Hub disabled |
| Hub status contracts | Installation/load/version and verified dependency responses implemented; Profiles selection/drift, Relay connection and consumer fault aggregation unavailable | Add documented, versioned, read-only contracts in owning consumers before displaying richer state |
| Anti-AFK | Planned/inactive; HUD remains owner | After MVP acceptance, default-OFF Hub engine, explicit duplicate-owner prevention and practical preference migration; supervised validation before separate HUD cleanup |
| Quest Convenience | Planned/inactive; HUD remains owner | Isolated module preserving accepted submarine handling, explicit choices, unrelated prompts and bounded failures; supervised dialogue/cutscene/reward evidence before cleanup |
| Latency/Weaving | Future; no engine, hooks or compensation in MVP | Independent design, measurements, bounded opt-in compensation and conflict detection for NoClippy/XivAlexander where reliable; default OFF |
| Shared appearance | Hub-local theme/reduced motion implemented | Optional Core-owned shared contract only if consumers keep independent local fallback |
| Trains/navigation proving | Unchanged by Hub | Existing separate acceptance gates remain authoritative |

Recommended next implementation after the human Hub acceptance gate: **Anti-AFK single-owner migration**. Hub publication is not evidence that existing hunt or Frontline migration gates have passed.

## Current migration gate — 2026-10-16 UTC

| Track | Current state | Next action |
|---|---|---|
| Hub inventory | Live SRank 0.7.56.0 version display has a scoped user PASS at 2026-10-16 22:32 America/Toronto; selection fix retained in Hub 0.4.0.0 | Reported version-display issue closed; other inventory permutations/state paths remain distinct |
| Anti-AFK | Scoped four-step user PASS, 2026-10-16 00:46 America/Toronto; source/settings unchanged | Preserve accepted behavior; unreported scenarios remain distinct; fallback cleanup is a separate change |
| HUD utility cleanup | Scoped four-step user PASS at 01:38 America/Toronto for instructed Hub 0.3.1.0 / HUD 0.8.5.1; preferences/schema/IPC retained | Closed cleanup gate; preserve accepted utilities, no repeat full test |
| Quest Convenience | Scoped latest-checklist user PASS at 01:08 America/Toronto; reward mode unspecified, submarine not separately confirmed | Preserve accepted Hub native code/settings; no repeat full replacement test for structural cleanup |
| Latency/Weaving | Hub 0.4.0.0; scoped normal-play and re-enable/Hub reload PASS; prior screenshot showed Compensate Active and 28/28 samples/adjustments | Preserve current implementation; conflict, Measure-only, Off, zoning and comparative improvement remain unconfirmed |
| Mount Collection | Hub 0.6.0.0 retains the working catalog and shares player identification; previously 0.5.1.0 published; passive database, six tracks, attributed 356-mount acquisition/patch snapshot, local gil shops and 45 official store product links | Verify Chrysomallos vendor/price, trial/store source and category distinctions; finish native count/token/context/reload checklist. Maintain dated metadata with provenance; current availability remains unverified |
| Hunt/PvP/Core navigation | Unchanged | Existing separate proving gates |

The Anti-AFK and Quest PASS reports automatically authorized separate HUD cleanup. The subsequent scoped cleanup PASS closes that runtime gate; the separate live/dev inventory correction below is current. No repeat full Anti-AFK idle/cutscene/reward checklist is requested for unchanged Hub algorithms. After cleanup acceptance, prepare Latency/Weaving's separate source/measurement/conflict design; do not silently enable compensation or add hooks without that proving stage.

## Anti-AFK acceptance scope — 2026-10-16 UTC

The user replied PASS at **2026-10-16 00:46 America/Toronto** to the latest four-step Anti-AFK checklist: Hub Active/HUD Managed, module OFF returns the retained HUD setting, Hub reload restores ownership, and idle beyond the configured automatic-away interval. The instruction referenced Hub **0.2.0.0** / HUD **0.8.4.6**; versions were not independently restated or inspected in the PASS reply. This closes that scoped supervised gate. It does not certify unreported original checklist cases, independent native instrumentation, all logout/dual-plugin reload races or all future builds. Anti-AFK source/settings are unchanged by Quest migration.

Quest policy/source/native-UI/package checks passed; publication is proving availability, not native acceptance. No other consumer/navigation gate is advanced.

## Quest acceptance and separate cleanup gate — 2026-10-16 UTC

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

## Remote recovery active queue — 2026-10-17 UTC

| Track | Current state | Required next gate |
|---|---|---|
| Remote SRank recovery | SRank #28 0.7.62.0 + Relay #11 0.5.0.6; experimental pair only | Primary Tester supervised status, queue-preserving skip, confirmed reset, isolation and permission OFF |
| Remote release | Blocked solely on the above FFXIV acceptance | Resume automatically on evidence; merge/release only reviewed compatible pair, verify each child and public central catalog |
| Secondary Tester | New permission remains OFF | Separate character/profile acceptance after Primary Tester, no hard-coded identity mapping |
| Navigation PR #25 / PvP | Existing independent gates retained; branch unchanged | Do not interpret remote recovery acceptance as shared movement acceptance |

The remote brief explicitly prioritizes this access-layer feature. It does not authorize
replacing live builds before Primary Tester's gate, change hunt semantics, or mix the navigation
candidate into the remote pair. Current rollback is published SRank 0.7.56.0 and Relay
0.5.0.5. Follow the exact paired artifact/procedure in TEST_MATRIX.md. No repeat UI,
latency or movement probe is requested for this feature.

## Remote live-delivery continuation — 2026-10-17 UTC

The user selected normal live updating, superseding the preceding dev-only publication
hold for remote controls. SRank 0.7.62.0 / Relay 0.5.0.6 publication uses the ordinary
release pipeline and immutable assets; the independent per-character permission stays
OFF. The earlier dev-artifact installation steps are historical.

| Track | State | Next gate |
|---|---|---|
| Remote distribution | Normal live pair, user-authorized before game proof | Verify released ZIPs, child/central equality and routine updater versions |
| Remote native acceptance | OPEN, Primary Tester first | Status/UI agreement, safe skip/queue, 30s confirmed reset, isolation and permission OFF; return evidence resumes engineering |
| Secondary Tester | Controls OFF | Separate character acceptance later |
| Navigation/PvP | Existing independent gates unchanged | Preserve published main and new contract in any later controlled migration |

Immediate feature rollback is permission OFF/save; normal hunting and Relay remain.
Prior SRank 0.7.56.0 / Relay 0.5.0.5 releases remain binary rollback points without config deletion.

## Active remote-control queue — 2026-10-17 UTC

- Live SRank 0.7.62.0 / Relay 0.5.0.6: user reports working; screenshot confirms status
  and reset request/confirmation. Earlier silence is no longer reported; cause unproven.
  Separate active-hunt skip/queue and negative authorization scenarios remain individually
  unconfirmed; retain automated coverage and check only at an appropriate supervised opportunity.
- Relay 0.5.0.7: requested localized map-name + numeric-ID presentation, numeric fallback,
  and normal-updater delivery. Next human check is one new Discord `/srank status`;
  report failures only with ID/language/version. No new reset or hunt run is needed.
- Preserve independent navigation PR #25's actual-hunt proving gate, blocked PvP migration,
  UI/restart/facing queues and unrelated ecosystem gates.

## Utility handoff UI closed; optional Profiles bar shipped — 2026-10-17 UTC

The user confirmed the second tester copied settings into Hub. Temporary HUD/Hub transfer
UI can now retire: HUD 0.8.5.2 removes Convenience navigation; Hub 0.4.0.1 removes imports
and transfer explanations. Preserve historical data/protocol compatibility and native behavior.

Profiles 0.2.1.7 independently adds an optional last-applied/drift server-info display.
Do not infer activation from editor selection or re-apply on startup. Focused native
visibility/selection/Off/reload observation is pending; existing restart diagnosis and
unrelated responsive-UI, navigation and Frontline gates remain unchanged.

## Mount Collection first delivery — 2026-10-17 UTC

Hub **0.5.0.0** implements the user-authorized independent passive module; [source/audit](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/MOUNT_COLLECTION_METADATA.md). Own-character browsing and optional player mount identification do not enable other utilities. No target-info hook/tooltip modification is implemented.

Current proving: [short supervised checklist](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/MOUNT_COLLECTION.md) for owned/missing/counts, narrow layout/details/tracks, a carried token if available, opt-in player lookup/Off/reload. Unreported steps remain unverified; publication and automated checks do not close them. Rollback is context option OFF or immutable Hub 0.4.0.1 without config deletion.

Metadata follow-up is separate from native correctness: expansion completion is mapped-only (47 authored keys before runtime resolution); direct quest/achievement/shop sources are incomplete; global current obtainability is Unknown. Do not guess expansions from IDs or availability from sheet presence. Any third-party dataset requires source/version/license/attribution/distribution review and a report before import. No such dataset was imported here. Other ecosystem queues and existing acceptance scopes remain unchanged.

## Mount acquisition gap addressed — Hub 0.5.1.0, 2026-10-17 UTC

Chrysomallos's missing vendor source is addressed through local gil-shop traversal and a separately authored official Edelina record. The user-requested deeper online audit yielded a permitted, attributed FFXIV Collect acquisition/patch snapshot for 356 mounts, including 46 Online Store sources, supplemented by 45 official product links. The source proposal preceded import; application MIT licensing was not assumed to be a blanket database license.

Delivered source/search/category coverage is broader, with snapshot date/identity rejection visible. **Not complete verified current availability:** seasonal histories, store access, vendor unlocks and unsupported currencies require explicit verification, and unknowns remain unknown. Maintain/review snapshot and official links through normal releases; no live downloader or AGPL dataset import.

Next: supervised Chrysomallos/Edelina price/location comparison; one trial source and one official store page; category/event distinctions. The original count/token/context/reload checks remain open where not specifically observed. Do not infer PASS from the earlier utility passes or the new CI. [Hub #13](https://github.com/MarshalTitan/SentinelHub/pull/13), tested head `7851d24e282b3338d1a278871fcc55a457900c61`, [PR validation 39006872306](https://github.com/MarshalTitan/SentinelHub/actions/runs/39006872306) PASS: **75 policy groups, 1364 native UI cases and installable ZIP validation**. Release source `34ca50bebeed0c2367b2c79929505f33f8ec3a27` has the exact tested tree `eaa07764eb834c25a94784a16676d7c5467adfba`. [Hub v0.5.1.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.5.1.0), [normal release workflow 39006972086](https://github.com/MarshalTitan/SentinelHub/actions/runs/39006972086).

## Fashion Accessories delivered; native gate open — 2026-10-18 UTC

Hub 0.6.0.0 implements the requested passive module after current API/data/source/license research. Local rows and public unlocks are combined with a permitted, attributed 52-identity/51-known-source snapshot and independently authored official corrections. No uncertain wiki/non-permissive dataset is imported. Four spectacle ornaments converted to Facewear are excluded. Unknown acquisition/availability and unverified individual store links stay explicit. Current availability is not inferred from a shop row or a historical/premium label.

Shared identification is delivered with one context subscription, independent opt-ins, fresh framework-thread actor validation and current typed ornament fields, without hooks. The user described the Mount module as successful at the start of this task; that is baseline feedback, not evidence that the new combined flow passed. **Next gate:** identify parasol and wings/pack on another player, compare correct name/icon/own unlock/source, check no accessory/unavailable actor, and verify Mount lookup plus reload/no duplicate menu. Other utilities and unrelated queues are unchanged.

[Hub #14](https://github.com/MarshalTitan/SentinelHub/pull/14), tested head `a5a26e86ec278c8d89c9d07e2fe7beb631dc7213`, [PR CI 39140216877](https://github.com/MarshalTitan/SentinelHub/actions/runs/39140216877) PASS: **87 policy groups, 1648 native UI cases, typed reader fixtures against FFXIVClientStructs 7.57.0.9386 and installable package validation**. Exact-tree release source `6dd61dc9926edd5e1205426ba94d67715085d87e` / tree `72610af673a9f126b0f2cbd70f545d8b1b95ce27`. [Hub v0.6.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.6.0.0), [normal release workflow 39140412825](https://github.com/MarshalTitan/SentinelHub/actions/runs/39140412825). Source/metadata corrections remain independently maintainable in the committed JSON and require provenance review plus a normal tested release; no runtime downloader or automatic dataset replacement.


### Scoped in-game Fashion acceptance — 2026-10-18 11:58 America/Toronto

The user reported: "It works for a player I inspected" and "PASS" after Hub 0.6.0.0 delivery. Record **PASS for live accessory identification on that inspected player**. This is the first reported live recognition result for the new module. Accessory type/ID and separate name/icon, own unlock/source, no-accessory/stale actor, Mount regression, reload and narrow-layout checks were not individually reported; keep those items unconfirmed. No broader acceptance or failure is inferred, and no code/release/catalog change is required by this report.


## Hub 0.7.0.0 — release and scoped acceptance (2026-10-18)

[Hub release](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.7.0.0), source `8e449cd4e75001a277ffdce2ca45e725801f1293`, [release PR #15](https://github.com/MarshalTitan/SentinelHub/pull/15). The final focused gate passed at **16:13 America/Toronto**: the user confirmed compact Anti-AFK with extra text gone, Activity working after reload, and better card spacing at wide/narrow sizes. Earlier responsive-button/pause-removal, Health feedback, Anti-AFK active-check/Off and Inspector menu/accessory/emote results retain their exact scope. Unreported scenarios are not retroactively marked PASS.

Deliver Health/Dependency Doctor, sanitized optional Diagnostics, reviewed Compatibility, passive Mount/Fashion/supported-loop-emote Inspector, and bounded session-only Activity. Candidate barding, global pause and settings backup/restore are omitted. Core/UI remain exactly **0.4.1**; Mount/Fashion data/layout/track/token code and accepted native utility engines are unchanged. No consumer release or new metadata import is included.

Live faults and Activity stay in RAM (64 faults / 200 grouped events); they clear with Hub reload/game close. Startup retires only the earlier exact recent-activity.json. Explicit Export atomically replaces one diagnostics/sentinel-diagnostics.zip; saved preferences and older user exports remain intact. Tight cards preserve canonical padding, both themes, resizing, responsive actions and input behavior. Current engine-free HUD needs no obsolete handoff; older engine-bearing builds retain safeguards.

[Main validation/publication run 39162571980](https://github.com/MarshalTitan/SentinelHub/actions/runs/39162571980) passed 107 policy groups / **1990 native UI cases**, typed ornament/emote fixtures (FFXIVClientStructs 7.57.0.9386), input/collapse/stack and package/exact Core checks, with zero compiler warnings/errors. The publish script validates the downloaded public ZIP and requires its hash to equal the tested main CI artifact. Public asset metadata: SentinelHub.zip, 429065 bytes, SHA256 `7a7ded95f95e5d7fc581f7d64ca4736518c88c6e22fd7f6dfe26e0edc6e8367b` (metadata read; byte equality is pipeline-verified).

Authoritative child promotion commit: `d7549f53fe7b2c0e4104d7c07ad36bd2d4851208`. This reconciliation copies its **exact 0.7.0.0 Hub object** into the central catalog and preserves all seven other entries (eight total). Package publication and child promotion precede central reconciliation; optional notification did not start an immediate central updater, so the normal distribution verifier waits for this catalog update. Strict central validation and Windows/Linux distribution checks are required before merge; the publisher must then observe exact public equality.

The focused 0.7 release gate is complete; do not ask the user to repeat already reported gameplay checks. Remaining unreported scenarios remain explicit follow-ups: every emote/accessory name/icon/own-unlock/source and stale-target variant, optional provider recovery/compatibility and refreshed Quest behavior beyond the recorded preference persistence. None is represented as observed evidence. Short one-shot/pose inference, unsupported provider contracts and unverified current obtainability remain outside the supported claims.

Barding, global pause and backup/restore are removed from this release's roadmap. Subsequent Hub work can proceed independently after final catalog/documentation verification; existing Mount/Fashion modules remain their own owners.

## Hub/Profiles delivery — 2026-10-26

Hub 0.7.1.0 performance scheduling and Profiles 0.2.1.8 overview integration are published through their normal immutable release pipelines. Software review, automated suites and public-package verification are complete; authoritative child objects are reconciled into the central catalog in this change. Original feature work is preserved. No SRank or unrelated plugin release is included.

The remaining item is post-update observation of movement/camera, dialogue/cutscene/reward behavior, inspection/collections, saved settings and Profiles status/open/reload behavior. These remain pending rather than PASS. Record actual build-specific findings and address any reported regression in a higher-version release. See [focused observations](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/PERFORMANCE_PROFILES.md#acceptance-and-release).

## Hub Treasure Maps delivery — 2026-10-27

Hub 0.8.0.0 delivers the integrated Treasure Maps page, decipher/view observer, structured Party/optional Alliance capture, owner-aware queue, Open/Next, manual clickable-flag preparation, Complete/Undo/Delete/reorder, independent floating window and local character-scoped persistence. It follows the normal live plugin update channel with the module Off until enabled. No separate development installation is required. Previous Hub performance fixes and existing settings are preserved; no other plugin is released by this work.

Automated policy, native UI, lifecycle/thread, event-order, package and dormant-allocation checks pass. Actual native-hook compatibility, decipher coordinates, clickable party sharing and movement/camera behavior remain unverified in game; publication is not recorded as an in-game PASS. Future reported regressions belong in a higher-version release without replacing immutable assets. [Technical limitations and optional verification procedure](https://github.com/MarshalTitan/SentinelHub/blob/v0.8.0.0/docs/TREASURE_MAPS.md).

## Treasure Maps detection hotfix — 2026-10-27

Hub 0.8.0.1 corrects the missed decipher/reopen event: the former signature selected an unrelated UI helper. The new caller/callee binding is checked offline against game 2026.10.16.0000.0000 and has regression coverage for wrong calls and incompatible argument layouts. It is delivered through normal live plugin updates; already-deciphered maps can be viewed again to trigger detection without discarding them.

Queues, settings, manual Share, other Hub features and previous performance fixes remain unchanged. No additional polling, peer plugin or external service is added. Map opening, actual location accuracy and movement remain subject to real in-game observation; no in-game PASS is inferred from this engineering fix.

## Floating Treasure Queue controls — 2026-10-27

Hub 0.8.0.2 completes X close and Hub Show/Hide synchronization through normal live updates. X persists the closed state and returns Hub to Show Floating Queue; Show reopens the same window. Native UI flows cover both themes and three scales, including the delayed callback and repeated reopen/hide. The 0.8.0.1 decipher correction, unfinished queue and prior performance behavior are retained.

## Treasure queue interface delivery — 2026-10-28 America/Toronto

Hub 0.8.1.0 delivers identical queue controls in Hub and the floating window, readable native More menus, visible Up/Down arrows and the complete scrollable floating queue. Existing per-character order persistence and Next Map behavior are reused. Complete/Undo, map detection, sharing, remembered geometry and X/Show/Hide remain intact. Normal live updates deliver this UI-only change.


## Treasure queue visual controls — 2026-10-28 America/Toronto

Hub 0.8.1.1 adds icon-labeled More options and draggable owner/location links to both queue windows. Drop above/below another link, including across the two views, to change the persisted route. Up/Down remains available; Next Map follows the first entry. Complete/Undo, saved locations/settings, X/Show/Hide and previous event-driven performance fixes are retained. Normal live updates deliver the change.


## Treasure queue card design delivery — 2026-10-28 America/Toronto

Hub 0.8.2.0 delivers matching dark card queues, teal accents, blue location links and outlined icon buttons in Hub and the floating window. Wide cards align details/actions horizontally; narrow cards stack and wrap within the inset. Presentation caches avoid rebuilding unchanged card metadata/layout. Existing queue actions, drag ordering, persistence, X/Show/Hide, detection and event-driven scheduling are preserved. Delivery uses normal live plugin updates.


## Treasure queue ecosystem shell — 2026-10-28 America/Toronto

Hub 0.8.2.1 aligns the floating queue with Hub's existing Core Modern 2 window layout/background, while retaining the dark rounded map cards, teal accents, blue links, outlined icon buttons and responsive layouts. Core header minimize/expand and X preserve queue visibility and expanded geometry, including reload and UI scaling. Classic choice and Core/UI 0.4.1 pins remain unchanged. Queue/controller behavior and dormant processing are preserved; normal live updates deliver the change.

## Death Recaps delivery — 2026-11-01 America/Toronto

Delivered through normal live updates: Hub 0.9.0.0 Death Recaps with bounded local history, privacy, contextual timelines, optional popup/synthetic previews and HUD 0.8.9.0 Frontline targeter-job history. Preserve existing Treasure Maps and dormant performance behaviour. Targeter evidence is separate from damage contributors; no live combat advice or automation is added.

Remaining evidence: actual PvE/PvP observation, optional native action details, restart/privacy and gameplay performance as documented in Hub's acceptance procedure. Exact fatal-source correlation/EffectResult support and periodic damage/healing attribution are not implemented or presented as certain. Keep experimental direct capture off by default until supported by game evidence; future native changes require a new version. No development-build download is required for this delivery.


## Focused HUD and Relay follow-up — 2026-11-16 America/Toronto

HUD 0.8.9.3 currency persistence and Relay 0.5.0.8 incoming tell alerts delivered separately. Obtain a full game restart observation for HUD and one benign unkeyworded incoming tell for Relay when convenient. Do not treat the scoped checks as evidence for native window occlusion or Sentinel Remote. The tell fix has a separate [main forward-port PR](https://github.com/MarshalTitan/SentinelRelay/pull/21).

## Relay keyword follow-up - 2026-11-21 America/Toronto

Relay 0.5.0.10 delivers independent keyword-only monitoring and saved-channel inspection. Remaining scoped live checks: disable normal Free Company forwarding, retain a saved keyword watching FC with its configured-user ping, confirm ordinary FC text stays local and matching text arrives once with an alert/ping; enable normal FC and confirm the same matching text still arrives only once. Expand/collapse a saved rule and confirm only its saved friendly channel names appear. Pause must block keyword-only messages. This pending user test does not block the requested normal-update delivery or establish acceptance for unrelated Sentinel Remote work.

