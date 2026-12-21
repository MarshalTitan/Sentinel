# Sentinel ecosystem expansion · 21 December 2026

Check for updates in the **Dalamud Plugin Installer** with the [existing Sentinel feed](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json). Update both friends' Duo installations before enabling new fields. No separate Core install, new repository or re-pairing is required.

This release covers activity sharing, gameplay review, levequests, goals and workflow coordination. Automated checks cover the release packages, code and local game data. **Live FFXIV gameplay has not been verified for this rollout.** The coverage table below distinguishes implemented routes from partial ones.

## Packages

The previous column uses the [catalog following the appearance rollout](https://github.com/MarshalTitan/Sentinel/blob/1466a6d1aec5def81bbcce0de32128c321ceeb44/repo.json). Versions link to the public releases. The last column identifies the ZIP by the first 12 hexadecimal characters of its SHA-256 digest.

| Plugin | Previous | Published | Changes | ZIP SHA-256 prefix |
| --- | --- | --- | --- | --- |
| SentinelDuo | 0.2.0.3 | [0.3.0.1](https://github.com/MarshalTitan/SentinelDuo/releases/tag/v0.3.0.1) | PvP and instance updates, consent by friend, local invitation controls and optional alerts | `e46eac1bd29e` |
| SentinelHub | 0.17.0.3 | [0.18.0.1](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.18.0.1) | Death Recaps, Rewind focus, dashboard layouts, local PvP session card and workflow controls | `7bbf534c6793` |
| SentinelRewind | 0.2.0.1 | [0.3.0.2](https://github.com/MarshalTitan/SentinelRewind/releases/tag/v0.3.0.2) | Visual timeline, icons, graphs, incident bookmarks and local diagnostics | `f43353758b39` |
| SentinelLeves | 0.1.1.8 | [0.2.0.0](https://github.com/MarshalTitan/SentinelLeves/releases/tag/v0.2.0.0) | Worldwide browser, character queues, travel, objective handling and Workshop orders | `56cf63d15225` |
| SentinelGoals | 0.2.0.3 | [0.2.1.1](https://github.com/MarshalTitan/SentinelGoals/releases/tag/v0.2.1.1) | Achievement sync, evidence, availability filters, suggested activities and plugin links | `68114d5c2cc6` |
| SentinelWorkshop | 0.1.0.8 | [0.1.0.10](https://github.com/MarshalTitan/SentinelWorkshop/releases/tag/v0.1.0.10) | Leve production requests, item icons, material and quality details, progress and controls | `b49b543bf6ed` |
| SentinelAzure | 0.1.0.6 | [0.1.0.7](https://github.com/MarshalTitan/SentinelAzure/releases/tag/v0.1.0.7) | Queue controls, attempt and progress reporting, spell icons and diagnostic events | `e304b0eec03b` |
| SRankSentinel | 0.8.2.3 | [0.8.2.4](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.8.2.4) | Hunt status, activity ownership and workflow controls | `157295b12fa7` |
| SentinelTrain | 0.1.0.22 | [0.1.0.23](https://github.com/MarshalTitan/SentinelTrain-Releases/releases/tag/v0.1.0.23) | Train status, reservation timing, workflow controls and diagnostics | `26a896311bed` |
| SentinelScheduler | 0.1.1.6 | [0.1.1.7](https://github.com/MarshalTitan/Sentinel/releases/tag/v0.1.1.7) | Queue priorities, safe interruption and resume rules, reservations and monitoring controls | `e73cc8e904ee` |
| SentinelSpoils | 0.1.0.1 | [0.1.0.2](https://github.com/MarshalTitan/SentinelSpoils/releases/tag/v0.1.0.2) | Map, portal, loot and earnings summary and events | `49a738cd48e5` |
| SentinelFarms | 0.1.0.2 | [0.1.0.3](https://github.com/MarshalTitan/SentinelFarms/releases/tag/v0.1.0.3) | Duty clears, drops, mounts, totems and events | `7f9109ed590e` |
| SentinelReset | 0.2.0.2 | [0.2.0.3](https://github.com/MarshalTitan/SentinelReset/releases/tag/v0.2.0.3) | Daily and weekly summaries and events | `7093cd5b2ddf` |
| SentinelGlamour | 0.1.0.3 | [0.1.0.4](https://github.com/MarshalTitan/SentinelGlamour/releases/tag/v0.1.0.4) | Collection totals and unique missing items in Hub | `4b29f489f890` |
| SentinelExchange | 0.1.0.2 | [0.1.0.3](https://github.com/MarshalTitan/SentinelExchange/releases/tag/v0.1.0.3) | Currency balances and shopping list status in Hub | `0c560d40e179` |

[SentinelCore 0.8.1.1](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.8.1.1) follows 0.8.0.1. It supplies bounded game icon lookup with fallback artwork, workflow reporting and controls, and additional diagnostic events. The game icon API uses local game sheets and Dalamud textures. Core ships inside plugins. Hub and S Rank use their existing GitHub pre-release convention. The stable Dalamud feed points directly at the published packages.

## How to use the changes

### 1. Duo

- Open **Friends → Party & live** or use `/sduo party`. Review permissions separately for each friend. Zone, content, resources, combat, queue and workflow details can reveal context about one another. Both friends must allow Hub availability and activity before Hub can show that summary. Goals and Reset have separate controls for sharing progress.
- Loading, reconnecting and last-known states distinguish stale reports from current activity. Duty and queue times start at the first observation when the actual start was missed. No enemy or opponent data is shared. Enable desired alerts separately.
- For invitations, associate the in-game friend locally with the correct home world. The mapping stays protected on that Windows account. **Together → Invite to Party** asks the game to send the invitation. Party size, leadership, combat, queue and world restrictions still apply. An invite request never accepts an invitation automatically. The Hub shortcut opens Duo for that decision. [Duo setup](https://github.com/MarshalTitan/SentinelDuo#readme)

### 2. Hub Death Recaps

Open a death in **Death Recaps**. The HP graph, icons and chronological table distinguish sampled resources, recorded action effects and observed statuses. Hover for source and action details. The analysis includes distinct observed attackers, time since healing and damage over the last 5, 10, 15, 30 and 60 seconds. Targeting history stays separate from confirmed hits.

HP samples can cover several simultaneous hits. Missing fatal attribution, overkill or exact barrier amounts stay unknown when evidence is insufficient. **View in Sentinel Rewind** passes a timestamp locally. It needs a matching event in an available recording. [Evidence and capture limits](https://github.com/MarshalTitan/SentinelHub/blob/main/docs/DEATH_RECAPS.md)

### 3. Rewind

Select **Visual Timeline**, zoom or scroll, filter by category and select an event. Use **Detailed Events** for the sequence and **Raw Data** for the fields. HP, MP, frame time, FPS and instant action response graphs use separate scales. The response graph measures observed action delay, which includes client and server work. Early cast endings are possible interruptions. Nearby cast sampling is limited to 32 hostile NPCs within 45 yalms during combat outside PvP.

Configure bookmarks for deaths, wipes, frame drops, response spikes and workflow incidents. Freeze important events before the bounded recording rolls over. Diagnostic events use structured fields. Export is explicit. Review any optional screenshot before including it. [Rewind recording and export](https://github.com/MarshalTitan/SentinelRewind#readme)

### 4. Leves

Open `/sentinelleves` to browse or queue levequests. **Local battle batches** keeps the existing Northern Thanalan workflow available. The worldwide module extends the 0.1.1.8 host. It reads the installed game sheets, groups by zone and issuer when enabled, and keeps separate queues and presets per character. Configure spending, reserve, repeat, level, achievement and turn-in limits before starting. An unfinished queue loads paused for journal review.

| Game data | Named entries | Implemented, awaiting playtests | Partial | New in-game verifications |
| --- | ---: | ---: | ---: | ---: |
| Battlecraft | 191 | 110 | 81 | 0 |
| Grand Company | 66 | 16 | 50 | 0 |
| Tradecraft | 1,120 | 1,000 | 120 | 0 |
| Fieldcraft including Fisher | 380 | 335 | 45 | 0 |
| **Total** | **1,757** | **1,461** | **296** | **0** |

The [per-leve coverage matrix](https://github.com/MarshalTitan/SentinelLeves/blob/main/coverage.csv) lists the issuer, destination, cost and supported steps. The count includes 180 large-scale leves, all marked partial. A partial route can still spend allowances, including 10 for a large-scale pickup. No new route is classified as verified in game.

- Some escort, defense, reveal, weakening, multi-step and cross-zone objectives still require manual play. Check the selected row. Revive manually after defeat. Resolve unfamiliar prompts and unavailable rotations in the game. Eligibility checks use locally available data and the game has final authority.
- Automatic paid travel requires opt-in, a known affordable route and attunement. Local movement needs the configured navigation provider. Some city district transfers require Lifestream. The queue can wait for manual travel. Review combat provider and job settings before starting. Stay present for all new routes.
- Delivery orders check backpack counts. Inventory can show last-seen storage. A cached storage count gives no credit for a delivery. Move inaccessible items into the backpack. Fisher deliveries need the correct fish. Gathering nodes, item slots, repeat prompts and reward receipt need supervised checks.
- For automatic production, enable **Order missing crafts from Workshop** in Leves and **Allow Leves to start production on an empty queue** in Workshop → Plugins. This can spend materials. Existing orders and drafts are protected. Leves waits for inventory evidence. Stop an already accepted order in Workshop if cancelling Leves separately.

### 5. Goals

Use **Achievements → Sync All Achievements**. When prompted, open the game's Achievements window, let it load and close it. The scan can continue while the plugin window is closed. Previously confirmed completion evidence takes priority over an unavailable or stale counter. Numerical reads are throttled and tracked goals get priority. Select an achievement for the latest reading or diagnostic reason.

Use **All achievements → All eras** to include historical entries. Legacy rows 16, 17, 18 and 120 are retained. Current availability uses categories and known exceptions and cannot establish every event's live schedule. Recommendations are estimates. Check the suggested plugin and confirm setup before starting a workflow. [Goals sync and filters](https://github.com/MarshalTitan/SentinelGoals#readme)

### 6. Hub control and compatibility

The [22 catalog identities](../generator/hub-registrations.json) match Core's directory. The 21 companions use their registered cards, Quick Launch and configuration routes. Profiles, Classy, HUD, Relay, Inventory, Roster and Atlas keep their existing packages. The earlier [appearance rollout](../RELEASE_PROCESS.md) remains in place. Edit the dashboard to change card details, order, size, named presets and shortcuts. Optional activity layouts switch temporarily and preserve the saved default.

- Use `/shub workflows` to inspect activity, dependencies, available progress, time, estimates and reported errors. Commands appear according to provider capabilities. Compatible providers recheck current status and hold exclusive control before gameplay actions. Missing, unloaded or older providers may expose only a summary or require local control.
- **Stop All Sentinel Automations** requests cancellation of running compatible workflows, with Scheduler first. Paused queues remain saved. Review any reported failures. An action already submitted to the game may complete. External plugins and manual input remain outside this control.
- [PvPSentinel is retired](RETIREMENTS.md). The optional local PvP session card shows observed activity, deaths and duty completions for this login. It does not infer match results. No retired package or unavailable PvP launch command was added.

### 7. Coordination and diagnostics

**Scheduler → Priorities** offers opt-in coordination of Leves, Workshop, Azure and S Rank during gaps. Select the permitted workflows, minimum gap, train lead time, interruption rules and priorities. A reservation can defer a start. Scheduler tracks which queues it paused and can resume those. Changing characters requires restarting monitoring. External fishing and PvP handoffs still require confirmation.

Workflow commands use versioned local IPC. Providers own their checks and local settings. A shared activity lease is scoped to one game process. Rewind can receive typed diagnostic signals without Hub. A third-party plugin that bypasses this protocol cannot be coordinated automatically.

### 8. Verification and follow-up

Automated evidence for this rollout includes the following checks.

- [Core](https://github.com/MarshalTitan/SentinelCore/actions/runs/50874336752) passed 12 policy and 25 UI groups. [Hub](https://github.com/MarshalTitan/SentinelHub/actions/runs/50877322270) passed 176 policy groups, workflow fault isolation, layout migration, Obsidian layout and native UI checks. Recap tests exercised missing evidence, time boundaries and optional Rewind.
- [Duo](https://github.com/MarshalTitan/SentinelDuo/actions/runs/50876150165) exercised permissions, reconnects, encrypted loopback and 450 UI combinations. [Goals](https://github.com/MarshalTitan/SentinelGoals/actions/runs/50875341042) passed 106 checks and 648 UI combinations. [Rewind](https://github.com/MarshalTitan/SentinelRewind/actions/runs/50876891816) passed 84 checks and 432 UI combinations.
- [Leves packaging](https://github.com/MarshalTitan/SentinelLeves/actions/runs/50878919676) checked the host baseline, nine integration points, 158 cross-assembly references and 757 method bodies. Local tests included 252 simulated combat runs, all 191 Battlecraft entries, 260 gathering routes with 2,087 candidate point mappings, and 11,165 delivery assertions over 1,240 game orders. These data sets overlap the table above.
- [Workshop](https://github.com/MarshalTitan/SentinelWorkshop/actions/runs/50876285423) exercised solver replays, native gathering and equipment. [Azure](https://github.com/MarshalTitan/SentinelAzure/actions/runs/50874804581) exercised combat, routes, casts, dodging and duty handling. Train and Scheduler ran 325 and 120 checks respectively.
- [Exchange](https://github.com/MarshalTitan/SentinelExchange/actions/runs/50876556560), [Glamour](https://github.com/MarshalTitan/SentinelGlamour/actions/runs/50876640691), [Spoils](https://github.com/MarshalTitan/SentinelSpoils/actions/runs/50876447726), [Farms](https://github.com/MarshalTitan/SentinelFarms/actions/runs/50876459219) and [Reset](https://github.com/MarshalTitan/SentinelReset/actions/runs/50876467135) passed their release and UI checks.
- [Catalog validation](https://github.com/MarshalTitan/Sentinel/actions/workflows/validate.yml) checks the public manifests, package identities, artwork, bundled registrations and distribution on Windows and Linux. The install, update and testing URLs must agree for each entry.

**Recommended in-game checks, in order**

1. On two clients, test a zone change, PvP entry and exit, a relay reconnect and revocation while minimized. Confirm invitations remain user-initiated and obey native restrictions.
2. Compare earned achievements and unavailable counters with the native log. Capture a death, review HP and status evidence and check Rewind focus with and without a matching recording.
3. Start with a single low-cost leve of each supported kind. Verify allowance changes, travel, object selection, repeat deliveries and reward receipt. Test interruption, relog and a missing Workshop item before increasing the budget. Record the exact leve ID and step for any mismatch.
4. Test a scheduling conflict, a repair pause, emergency stop and character change. Repeat with Hub disabled. Check saved layouts, Profiles, standalone launch and multiple window sizes after reload. Promote individual leve rows only after observed end-to-end completion.
