# Production, achievement sync and appearance

Update the Sentinel plugins you use together in `/xlplugins`. Each package contains the shared libraries. Your repository URL, plugin IDs and profiles stay the same.

## Start an order from Hub

1. Open **Acquisition and budgets** in Hub or **Material vendors** in Workshop. New orders use Automatic sourcing. Purchasing starts off. For each character, set the shopping, order, session, unit and travel limits and the minimum wallet balance. Explicitly enable approved materials and automatic NPC purchases if desired. Enable travel separately. Manual reviews and stricter limits still apply.
2. Use **Find vendors** for an item ID, name or NPC. A search cannot spend currency or move your character. The optional [Item Vendor Location integration and coverage](https://github.com/MarshalTitan/SentinelExchange/blob/v0.3.0.0/VENDORS.md) use the local Exchange catalog as a fallback. Some game menus and item links provide no usable item ID. Use the search field in those cases.
3. Open **Workshop**, set the product, quantity and quality, then review the plan and press **Start**. Configure gather, combat, storage, inn, maintenance, delivery and queue preferences first. Use **Leves and leveling** for a target job and level. Linked batches keep their limits across pauses, handoffs and replanning. The standalone and embedded views operate on the same order. Search, recommendations and appearance presets do not grant shopping permission.
4. If a payment was submitted before a stop or interruption, inspect the order and Exchange history. Reconcile the original ticket against bag and wallet changes. Never place a second order to resolve an uncertain receipt.

### Where human input is still needed

- Automatic ingredient purchases cover fixed gil retailers with an identified direct or TopicSelect path, no known gate, a verified row and a single stackable normal-quality material per unit. Other currencies, barter, bundles, HQ or unique items, conditional stock, scripted or ambiguous branches, housing and unknown or moving NPCs require manual sourcing. Scrip rewards have separate approvals. Market Board samples are for comparison only.
- Workshop owns supported travel and checks arrival. Exchange's standalone teleport still leaves the last leg to the player. Select a retainer at a bell. Built-in gathering covers supported ordinary mining and botany sites. Hunting requires a configured nearby target, job and actions on the current map. An unavailable source can pause the order. See the [Workshop guide](https://github.com/MarshalTitan/SentinelWorkshop/blob/v0.4.0.1/README.md).
- Review recommendations and scheduler entries before starting. The scheduler only automates approved actions. A reminder or shortcut cannot authorize a payment.

## Shared appearance and native windows

[Embedded settings](HUD_STUDIO.md#settings-inside-another-window) follow the active host. This includes the HUD inspector in Prism and Hub, Prism contrast settings, Class Swap, Workshop, Exchange, Leves, Scheduler and Goals controls in Hub. Update both the host and the plugin that provides each panel in Dalamud. Existing local overrides remain available in the standalone windows.

In **Hub → Appearance → Synchronize settings**, select **Preview 85% / compact / 80%**. Review the affected overrides and choose **Apply fields to all**. This changes body text, Compact Navigation and background opacity. Compact spacing and the theme are independent. Use the delivery list to check loaded plugins and the selected-plugin controls for exceptions. A disabled plugin takes synchronized settings when it loads.

Prism's native styling requires separate approval. Use **Prism controls** and **Prism diagnostics** in Hub. Check the activity and progress groups for Recommendations and achievement notices. Chat remains opt-in under **HUD Elements → Chat**. Turn off **Match native colours to this window** to configure the native palette independently. Unrecognized artwork and controls retain their native appearance.

## Achievement counters

**Achievement sync** in Hub and **Goals → Achievements → Sync options** share one queue. Visible rows have priority. The first visit can show pending rows while the game replies. Saved readings are scoped to the character. The unlock count is separate from measured progress. A missing response is never treated as zero.

The regression cases include #2564 and #2755 with a target of one and #2833 with a target of 45. For the compound #2834, inspect prerequisites #2245 and #2833. A parent counter may be unavailable even when prerequisites can be verified. No server reading is inferred from these targets.

## Verification scope

- Automated builds and tests cover 23 appearance settings stores, reload, overrides, later activation and profile changes. Hub exercised 1,080 appearance preview frames and 1,170 embedded panel checks across 15 built-in themes. Goals exercised 172 checks and 2,016 synthetic interface cases. Prism exercised 1,323 interface cases and 23 new notice and toolbar checks.
- In simulation the 100-item production case used two shops, 200 purchased ingredients, 400 gathered materials, 50 drops and 100 intermediate crafts, with existing stock and shared ingredients. Recovery tests use simulated balances, inventory and interrupted transactions. Workshop 0.4.0.1 supersedes 0.4.0.0 to retain spending limits across resumed Leves work.
- Package checks exercise downloads, archive extraction, upgrade fixtures and shared component checks. They cannot validate a running Dalamud client. Live NPC menus, actual purchases, native counter replies, controller and mouse behavior, visual comparisons, alt-tab restoration, in-game resource use and a full low-cost order still need a game session.

## Release index

Each version links to its release. The final column links to a build or validation job for that package. The [catalog](../repo.json) supplies the installation and upgrade URLs.

| Component | Version | Automated checks |
| --- | --- | --- |
| SentinelCore (bundled) | [0.11.0.1](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.11.0.1) | [Build](https://github.com/MarshalTitan/SentinelCore/actions/runs/52050836135/job/160941267746) |
| SRankSentinel | [0.8.4.2](https://github.com/MarshalTitan/SRankSentinel/releases/tag/v0.8.4.2) | [Build](https://github.com/MarshalTitan/SRankSentinel/actions/runs/52051253002/job/160942588975) |
| ClassySentinel | [0.8.9.2](https://github.com/MarshalTitan/ClassySentinel/releases/tag/v0.8.9.2) | [Build](https://github.com/MarshalTitan/ClassySentinel/actions/runs/52051250514/job/160942580955) |
| SentinelProfiles | [0.2.4.1](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.4.1) | [Build](https://github.com/MarshalTitan/SentinelProfiles/actions/runs/52051248637/job/160942574518) |
| SentinelRelay | [0.5.0.23](https://github.com/MarshalTitan/SentinelRelay/releases/tag/v0.5.0.23) | [Build](https://github.com/MarshalTitan/SentinelRelay/actions/runs/52051264855/job/160942627578) |
| SentinelHUD | [0.8.14.2](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.14.2) | [Build](https://github.com/MarshalTitan/SentinelHUD/actions/runs/52051432204/job/160943165319) |
| SentinelHub | [0.22.0.0](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.22.0.0) | [Build](https://github.com/MarshalTitan/SentinelHub/actions/runs/52051589629/job/160943674520) |
| SentinelTrain | [0.1.1.2](https://github.com/MarshalTitan/SentinelTrain-Releases/releases/tag/v0.1.1.2) | [Build](https://github.com/MarshalTitan/SentinelTrain-Releases/actions/runs/52051266904/job/160942634170) |
| SentinelLeves | [0.3.1.0](https://github.com/MarshalTitan/SentinelLeves/releases/tag/v0.3.1.0) | [Build](https://github.com/MarshalTitan/SentinelLeves/actions/runs/52051443062/job/160943199667) |
| SentinelScheduler | [0.1.4.1](https://github.com/MarshalTitan/Sentinel/releases/tag/v0.1.4.1) | [Build](https://github.com/MarshalTitan/Sentinel/actions/runs/52051285080/job/160942693116) |
| SentinelRewind | [0.6.0.1](https://github.com/MarshalTitan/SentinelRewind/releases/tag/v0.6.0.1) | [Build](https://github.com/MarshalTitan/SentinelRewind/actions/runs/52051279464/job/160942675323) |
| SentinelDuo | [0.4.0.3](https://github.com/MarshalTitan/SentinelDuo/releases/tag/v0.4.0.3) | [Build](https://github.com/MarshalTitan/SentinelDuo/actions/runs/52051282602/job/160942685403) |
| SentinelGoals | [0.3.0.0](https://github.com/MarshalTitan/SentinelGoals/releases/tag/v0.3.0.0) | [Build](https://github.com/MarshalTitan/SentinelGoals/actions/runs/52051142911/job/160942225034) |
| SentinelInventory | [0.2.0.2](https://github.com/MarshalTitan/SentinelInventory/releases/tag/v0.2.0.2) | [Build](https://github.com/MarshalTitan/SentinelInventory/actions/runs/52051302259/job/160942745814) |
| SentinelSpoils | [0.2.0.3](https://github.com/MarshalTitan/SentinelSpoils/releases/tag/v0.2.0.3) | [Build](https://github.com/MarshalTitan/SentinelSpoils/actions/runs/52051297838/job/160942732088) |
| SentinelFarms | [0.2.0.3](https://github.com/MarshalTitan/SentinelFarms/releases/tag/v0.2.0.3) | [Build](https://github.com/MarshalTitan/SentinelFarms/actions/runs/52051300909/job/160942741622) |
| SentinelReset | [0.2.1.3](https://github.com/MarshalTitan/SentinelReset/releases/tag/v0.2.1.3) | [Build](https://github.com/MarshalTitan/SentinelReset/actions/runs/52051318892/job/160942800248) |
| SentinelRoster | [0.2.0.3](https://github.com/MarshalTitan/SentinelRoster/releases/tag/v0.2.0.3) | [Build](https://github.com/MarshalTitan/SentinelRoster/actions/runs/52051316587/job/160942792273) |
| SentinelGlamour | [0.2.0.2](https://github.com/MarshalTitan/SentinelGlamour/releases/tag/v0.2.0.2) | [Build](https://github.com/MarshalTitan/SentinelGlamour/actions/runs/52051314332/job/160942785627) |
| SentinelAtlas | [0.1.2.2](https://github.com/MarshalTitan/SentinelAtlas/releases/tag/v0.1.2.2) | [Build](https://github.com/MarshalTitan/SentinelAtlas/actions/runs/52051327959/job/160942831694) |
| SentinelExchange | [0.3.0.0](https://github.com/MarshalTitan/SentinelExchange/releases/tag/v0.3.0.0) | [Build](https://github.com/MarshalTitan/SentinelExchange/actions/runs/52051583729/job/160943655765) |
| SentinelWorkshop | [0.4.0.1](https://github.com/MarshalTitan/SentinelWorkshop/releases/tag/v0.4.0.1) | [Build](https://github.com/MarshalTitan/SentinelWorkshop/actions/runs/52051840695/job/160944491458) |
| SentinelAzure | [0.2.1.2](https://github.com/MarshalTitan/SentinelAzure/releases/tag/v0.2.1.2) | [Build](https://github.com/MarshalTitan/SentinelAzure/actions/runs/52051330097/job/160942839111) |
| SentinelPrism | [0.2.1.0](https://github.com/MarshalTitan/SentinelPrism/releases/tag/v0.2.1.0) | [Build](https://github.com/MarshalTitan/SentinelPrism/actions/runs/52051842123/job/160944496526) |
