# Leves and Workshop release report

The worldwide queue can plan, prepare and deliver supported orders. **Supervise the first run.** Automated tests covered the compiled plugins and simulated game decisions. No signed-in FFXIV client was used. A 50-entry unattended run and leveling to the cap still need gameplay validation.

## Start here

1. Add [the public catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json) to Dalamud custom plugin repositories, refresh and update the plugins below. Enable MappingTheRealm 2.0 or later from [Puni.sh](https://love.puni.sh/ment.json) for navigation. Configure Lifestream for supported inn and city trips.
2. Open `/shub workshop` or `/sworkshop`. Under **Plugins**, enable **Allow Leves batches after local orders finish** on this character. Check gearsets, travel, inn, rotations, material sources, protected quantities and bag reserves. Enable Hub Readiness repairs if desired.
3. Open `/shub production` or `/sentinelleves`. In **Browser**, select a supported entry and set repetitions. Start with one. For 50 entries, choose 50 repetitions or combine different entries. The queue holds up to 250 rows. Choose extra hand-ins explicitly. Review **Allowances** and **Limits & presets** before authorizing acquisition.
4. In **Materials**, configure the allowed sources, HQ policy, saved sets, teleport and spending limits. **Recalculate Requirements** previews the plan. Consecutive grouping can request up to the selected batch size, subject to stock, bag space, stops and allowances. Zero session gil prevents paid Workshop actions. Separately enabled Leves teleports retain their fare limit. Set a positive session ceiling to bound combined costs.
5. In **Queue**, use **Start Full Automation** for the supported sequence, **Start Available Leves** for carried stock, or **Prepare Entire Queue** for a preparation-only pass. The last option reports a smaller window if the whole queue cannot be prepared together. The tracker shows progress. Pause between actions or use `/sentinelleves stop` to end the run.
6. For automatic leveling, use `/shub leveling` or **Job Leveling**. Choose **Select All Crafting Jobs** then **Level All to Maximum** to target the eight crafting jobs. Add Miner, Botanist and Fisher independently. Set zero to exclude a job. With no selection, the bulk maximum applies to all 11. Save a leveling profile, review permissions, then press **Start Leveling Queue**.

## Published package set

| Plugin | Previous | Release | Source | Checks | ZIP bytes |
| --- | --- | --- | --- | --- | ---: |
| SentinelGoals | 0.2.3.0 | [0.2.4.0](https://github.com/MarshalTitan/SentinelGoals/releases/tag/v0.2.4.0) | [SentinelGoals](https://github.com/MarshalTitan/SentinelGoals/tree/d68c2806c4611ff3a87727f5419ac14130fc8e14) | [Run 51902154609](https://github.com/MarshalTitan/SentinelGoals/actions/runs/51902154609) | 1,517,426 |
| SentinelHub | 0.20.0.1 | [0.21.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.21.0.0) | [SentinelHub](https://github.com/MarshalTitan/SentinelHub/tree/3061acfba7f71288ffbd4c9ab709532fc2e5649c) | [Run 51901079953](https://github.com/MarshalTitan/SentinelHub/actions/runs/51901079953) | 67,401,679 |
| SentinelLeves | 0.2.2.1 | [0.3.0.0](https://github.com/MarshalTitan/SentinelLeves/releases/tag/v0.3.0.0) | [SentinelLeves](https://github.com/MarshalTitan/SentinelLeves/tree/56386ebd38e02e6a6019da97a09a6f9b536beecb) | [Run 51903257993](https://github.com/MarshalTitan/SentinelLeves/actions/runs/51903257993) | 1,560,149 |
| SentinelRewind | 0.5.0.1 | [0.6.0.0](https://github.com/MarshalTitan/SentinelRewind/releases/tag/v0.6.0.0) | [SentinelRewind](https://github.com/MarshalTitan/SentinelRewind/tree/1fbd8eadffeb6406cbda09f030456117a2c2440e) | [Run 51901652215](https://github.com/MarshalTitan/SentinelRewind/actions/runs/51901652215) | 1,531,884 |
| SentinelScheduler | 0.1.3.0 | [0.1.4.0](https://github.com/MarshalTitan/Sentinel/releases/tag/v0.1.4.0) | [Sentinel](https://github.com/MarshalTitan/Sentinel/tree/752810cf4fdb6b3030677188fe6b7ba2d364cc8e) | [Run 51901738222](https://github.com/MarshalTitan/Sentinel/actions/runs/51901738222) | 1,914,358 |
| SentinelWorkshop | 0.2.1.1 | [0.3.0.1](https://github.com/MarshalTitan/SentinelWorkshop/releases/tag/v0.3.0.1) | [SentinelWorkshop](https://github.com/MarshalTitan/SentinelWorkshop/tree/4925cd9f395261c255f38f7065568bbf4560235c) | [Run 51902769324](https://github.com/MarshalTitan/SentinelWorkshop/actions/runs/51902769324) | 1,998,888 |

Scheduler ships from the `scheduler-releases` branch of MarshalTitan/Sentinel. That repository also owns the main catalog, source pins, verification rules and this report. Workshop 0.3.0.1 supersedes [0.3.0.0](https://github.com/MarshalTitan/SentinelWorkshop/releases/tag/v0.3.0.0) with order cancellation recovery, travel permission enforcement and spending reconciliation. Existing interfaces in SentinelCore, Inventory, Profiles, Atlas and Exchange were reused. No new package is required in those repositories.

The generator reconciled all 23 registered sources with zero fallbacks. The six releases use matching API 15 install, update and testing URLs. The [source registry](../generator/source-registry.json) records reviewed commits and SHA-256 digests. The [catalog checks](https://github.com/MarshalTitan/Sentinel/actions/workflows/validate.yml) inspect the public manifests, ZIP contents, embedded integration endpoints and raw feed. The [public source audit](https://github.com/MarshalTitan/Sentinel/actions/workflows/public-source.yml) checks tagged sources independently. Normal catalog validation continues to trigger the existing Discord changelog workflow.

## Planning and production

- Leves supports exact order, ready-first sorting, temporary deferral, regional grouping, time and yield comparisons, favorites, job and item search, presets and per-character recovery. The first accepted copy of a journal entry gets allowance credit once. For the Coffee Biscuit test, 20 acceptances × 3 hand-ins × 3 items require 180 units. With 72 eligible items carried, eight entries are ready and 108 items remain. There are 60 hand-ins and 20 allowances before journal credit.
- Workshop combines demand across eligible recipes and nested inputs, accounts for recipe yields and reservations, and checks levels and gearsets. Cached storage is a lead only. It credits verified bag changes, supports suitable whole-stack transfers, and can open the saddlebag when allowed. Configure HQ intermediates and final-product reservations under Rotations. The existing Raphael solver or a configured rotation uses current crafting stats and available actions. A prediction never counts as a delivered HQ product.
- Built-in gathering, supported fishing, local monster materials, approved vendor offers through Exchange, inn synthesis and Hub repair handoffs retain separate permissions. A linked batch cannot delegate to a provider whose travel costs escape the budget. The old one-order interface remains available.
- Workshop and Leves exchange a durable batch ID. A missing reply pauses automatic reordering. Check **Cancel this production order** after an interrupted submission. Workshop must verify the current character, stored order and pending exchanges before confirming cancellation. Leves verifies each requested product against bag stock after reservations. It records the intended HQ and NQ split before submitting a hand-in and checks deductions before counting it. An ambiguous prompt, item mismatch or unverified reward requires review.
- Reload recovery is opt-in. Manual pauses and pending proofs remain protected. The tracker and previous session show counts and net wallet change, which can include unrelated activity. Use **Report Issue** and Rewind’s **Capture → Copy automation report** to review diagnostics locally. The player controls whether to share the report.

## Leveling and integrations

The job planner compares estimated XP per minute, XP per allowance, cost, self-sufficiency, stock, profit, a balanced score or custom weights. Set a priority order, level evenly or prefer efficiency. It checks the current game cap, unlocked jobs, eligible routes and saved gearsets. It recalculates after confirmed rewards and checks for levels earned in production before spending another allowance. Supporting jobs require explicit permission. Route scores, HQ likelihood, timing and prices are estimates. Actual offers, recipe requirements and final quality are checked separately.

Automatic upgrades are limited to suitable owned Armoury Chest equipment on explicitly designated crafting sets. The plugin checks the native recommendation, equipped and saved items, and craftsmanship, control and CP before updating the set. It skips modified, linked or protected equipment. It does not buy, craft or withdraw gear, spend exchange currencies for upgrades, discard previous pieces or shop the Market Board.

Hub embeds the owning plugin controls, so changes use the same character state. **Customize → Leves and leveling** supplies optional dashboard shortcuts and individual targets. The planner can offer a configured route. Local presets support editing, renaming, duplication, deletion and clipboard transfer. Imports clear automation permissions. Shared preference snapshots contain display choices and idle leveling priorities, weights and targets. They omit orders, private history and spending permissions.

Use **Allowances** for reserve, replenishment, timed stops, daily and weekly limits and optional high/low thresholds. Use `/shub batches` for scheduled work. Enable coordination and calendar slots under Scheduler Priorities, then explicitly mark the current character’s queue. Existing reminders stay reminders. Avoid arming the same queue in both schedulers. At reserve, fixed deliveries can prepare a permitted future batch while waiting. Automatic progression through unrelated supply missions, Ishgardian Restoration or crafting-log bonuses is outside this release.

Goals recognizes 144 current achievement entries, comprising 101 unique objectives, 36 completion counters and seven gil thresholds. The IDs and thresholds match across English, German, French and Japanese. The 37 retired criteria remain excluded. **Review in Leves** previews a goal. Use **Read** in Goals for a fresh counter. Missing, conflicted or stale counts stay unknown. Route selection uses current assignment keys and completion evidence. The client must confirm achievement completion before it counts as achieved.

## Coverage and evidence

| Type | Named | Implemented, needs gameplay testing | Partial |
| --- | ---: | ---: | ---: |
| Battlecraft | 191 | 121 | 70 |
| Grand Company | 66 | 32 | 34 |
| Tradecraft | 1,120 | 1,000 | 120 |
| Fieldcraft, including 120 Fisher entries | 380 | 335 | 45 |
| **Total** | **1,757** | **1,488** | **269** |

The [per-leve matrix](https://github.com/MarshalTitan/SentinelLeves/blob/v0.3.0.0/coverage.csv) adds 11 cross-zone battle routes and 16 company defense routes. All 180 large-scale entries remain partial. Guarded steps are available for 176 with explicit permission. IDs 882, 887, 889 and 907 block automatic pickup. The remaining 89 partial entries need assistance with field mechanics such as escort, weakening or special interactions. The data includes 856 regular single deliveries, 249 regular triples, 90 large singles and 45 large six-part deliveries.

| Area | Automated evidence |
| --- | --- |
| Leves | 696 efficiency and history checks, 308 batch, leveling, profile, equipment and achievement checks, and separate repeated hand-in recovery cases. Compared 300 API contracts and 2,825 observations with the original baseline, including 239 simulated workflow ticks. |
| UI | Leves rendered 360 native control frames across 15 presets, two widths and idle or active states with an offline empty Materials queue. Hub exercised 690 embedded routing scenarios using mock providers and 810 dependency transitions. |
| Workshop | 4,246 numbered checks per build including 56 linked-order cases, 480 embedded sections and 3,402 native page and theme cases. The synthesis suite simulated 454 crafts and the rotation suite ran real Raphael solves. |
| Other integrations | Scheduler passed 166 deterministic checks and 120 native frames. Goals passed 153 checks and 1,872 native surfaces. Rewind passed 272 checks and 1,152 UI combinations. |
| Packaging | Leves, Workshop and Scheduler each produced matching independent builds. The Leves release workflow verified the anonymous download against both builds. The central suites passed 67 catalog and 12 source rebuild tests. |

Performance work includes a background recipe index, timed ranking and inventory refreshes, cached planning results and bounded status polling. No live FPS or latency measurements were taken.

### Supervised checks still required

- Test from an unrelated attuned territory and inside an inn, then repeat with an unavailable levemete, a blocked path, a loading mesh, manual movement and a death. Verify that each real NPC menu, selection and reward matches the intended row.
- Run a mixed-quality 50-entry queue with shared subcrafts, tight space, repair, spending limits and a mid-delivery reload. Verify a real single, triple and supervised large delivery before increasing batch size. Avoid manually editing selected items during a hand-in.
- Select the required retainer and open its inventory. Split oversized stacks manually. Crystal and equipment storage and travel to monster areas remain manual. Unavailable fishing routes, restricted recipes, unverified fares, special objectives and confirmation prompts can require intervention.
- Validate crafting-only level gains, support-job switching, saved-set upgrades, missing unlocks, capped jobs, reserve recovery, Scheduler interruptions and character isolation with two live clients. Verify real text layout, controller interaction and the update prompt inside Dalamud.

## Reference findings

The independent C# implementation uses no Minion runtime or bundled upstream Lua. [CORE utilities](https://gitlab.com/xivganon/CORE/-/blob/master/aa.lua) separate persisted settings from execution state. [LEDE](https://gitlab.com/xivganon/LEDE/-/blob/master/LEDE.lua) informed job and item filtering, stocked-first queues, HQ selection, NPC identity and journal checks. Its [builder](https://gitlab.com/xivganon/LEDE/-/blob/master/LeveListBuilder.js) represents the first item and a repeat flag. The [historical database](https://gitlab.com/xivganon/LEDE/-/blob/master/DB.lua) contained 1,105 regular delivery IDs including 249 triples. Aggregate checks agreed on products, quantities, recipients and triples. Issuer totals differed, so Sentinel retains installed game-sheet mappings and verifies the active NPC. It uses all required slots and the actual repeat count. The upstream [CORE](https://gitlab.com/xivganon/CORE/-/blob/master/LICENSE) and [LEDE](https://gitlab.com/xivganon/LEDE/-/blob/master/LICENSE) license records remain with their projects.
