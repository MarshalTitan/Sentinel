# Shared HUD appearance

Embedded controls use the theme of the window showing them. Update HUD, Prism and Hub together for the shared styling in SentinelCore 0.12.0.2. Profiles continues to manage saved layouts independently. Update the ones you use in Dalamud. No new plugin or repository is required.

| Plugin | Version | Where to start |
| --- | --- | --- |
| [Prism](https://github.com/MarshalTitan/SentinelPrism/releases/tag/v0.2.3.2) | 0.2.3.2 | `/sprism hud` or **HUD Elements** |
| [HUD](https://github.com/MarshalTitan/SentinelHUD/releases/tag/v0.8.15.2) | 0.8.15.2 | `/shud` → **Appearance** → **Shared HUD studio** |
| [Hub](https://github.com/MarshalTitan/SentinelHub/releases/tag/v0.23.1.2) | 0.23.1.2 | `/shub hud` or **Appearance** → **HUD elements** |
| [Profiles](https://github.com/MarshalTitan/SentinelProfiles/releases/tag/v0.2.5.1) | 0.2.5.1 | **Associated layouts** → **HUD elements and rendering** |

## Settings inside another window

With Modern 3 / Obsidian selected in Prism, the HUD inspector uses Obsidian rows, switches and headings immediately, even when HUD has never been opened. Selecting Modern 2 in Prism restores that style there. A separate HUD window keeps its own choice. Opening Prism inside Hub uses Hub’s settings for the entire nested panel.

Choose **Hub → Appearance → Synchronize** to share a theme, accents, text size, background opacity or navigation style across plugins. Select the host when assigning individual overrides. Class Swap previews and native game colours keep their own values. The shared draw operation saves nothing. Editing a setting still goes through the plugin that owns it.

## A first edit

1. Search for **Cast** and expand **Cast bar borders**. The status shows the effective renderer. Choose **Preview edits** to try a look in the sample before publishing it.
2. Pick a theme such as **Prism / Liquid Crystal**, copy the appearance from another bar, or change one field. **Follow Prism theme** starts from Prism’s live palette. Subsequent individual changes take precedence over the palette.
3. Choose **Apply preview**. Ordinary edits outside preview publish automatically. A continuous slider edit commits on release. A second connected window reflects the committed value.
4. If HUD is loaded, open **HUD module, style and position** to edit its original controls directly. These layout and visibility changes are live and have their own HUD layout history. They are separate from previews of shared cosmetics.

**Themes, presets and backups** saves up to 24 named snapshots of shared appearance and ownership per character. Restores, resets, and applying the global palette across components open a preview. To undo a committed appearance edit, use **Restore previous** and apply the preview. **Disable Prism styling on all** leaves game visibility and HUD modules intact. To suspend a HUD replacement too, choose **Native FFXIV** for that component.

In Hub, **Appearance** also holds the plugin theme, native FFXIV appearance, Synchronize settings, and Profiles and backups. To attach the active appearance, select a profile and capture **HUD elements and rendering**. Review the profile before applying it. A profile with no attachment leaves the appearance unchanged.

## Rendering choices

| Mode | Result |
| --- | --- |
| Automatic | An enabled HUD module takes priority. Other components use approved Prism styling where selected, or retain their game appearance. |
| Native FFXIV | Both Sentinel renderers stand down for that component. |
| Prism | Selects native styling and suspends the corresponding replacement. Prism must be enabled and approved for the game build. |
| Sentinel HUD | Permits the configured HUD module. Enable its module to draw it. |
| Combined | The HUD module draws once with compatible Prism colours and effects. It keeps working on local settings if the palette becomes unavailable. |

The last two choices apply to resource, XP, cast, target and focus groups. When a replacement is unavailable the selected Prism styling can take over, subject to native approval. Otherwise the game retains control. Use **Needs attention** and **Check renderers** to diagnose an unavailable owner. Choose Automatic or Native FFXIV to resolve an unsupported preference. If another character session has edited the same file, the newer revision wins. Review the values before retrying.

## What each plugin can draw

- Prism covers 14 groups. These include HP, MP, CP and GP, experience, cast, target and focus borders, party backgrounds, alliance frames, quest and duty plates, Limit Break, hotbars, cross hotbars, chat, minimap trim and notifications. Available colour and opacity controls depend on the native surface. Build approval, exclusions, pack-only mode and native visibility still apply.
- HUD supports its existing replacement bars, including standard and curved styles where available. The shared editor exposes bar colours, border width, opacity, text scale, rounding and surface effects. The embedded inspector uses the original module settings for position, size, style, lock and visibility. Availability depends on the module. A Prism palette does not turn on a disabled module.
- Native-only elements retain FFXIV’s position, orientation, icon size and visibility rules. CP and GP share a resource group with HP and MP. This update adds no new HUD replacements for gathering, crafting, party or alliance data.
- The owner rule prevents both Sentinel renderers from styling the same group. HUD does not hide game widgets that may also carry other information. Original gauges can remain visible alongside HUD readouts. With native-window priority enabled, locked panels use visible gauge bounds to avoid collisions where space allows. Check tight layouts and unlocked positions in game.
- Standalone plugins work without Hub. Use the updated versions together for live handoff. Older clients do not participate in the new contract.

## Verification and live follow-up

Automated checks use isolated assemblies, simulated Dalamud services, synthetic native layouts, real Windows ImGui frames and installable archives. The matrix covers Prism alone, HUD alone, both together, Hub joining the pair and Profiles joining all three. It exercises delayed registration, unload, profile restore, character changes, stale writes, recovery and idle reads. Hub checks all 15 themes, including Liquid Crystal. [Core contract and recovery](https://github.com/MarshalTitan/SentinelCore/blob/v0.12.0.1/docs/HUD_STUDIO.md).

Live verification still requires a running FFXIV client. Check all five combinations after login. Change one cast colour in HUD, party opacity in Hub and the resource border in Prism. Check each open panel, change ownership, disable each renderer in turn, then relog on the same character and a different one. Include crafting and gathering resources, visible and manually hidden native gauges, small screens, curved bars, overlapping windows, party and alliance duties and existing Profiles associations. Inspect frame time during combat and confirm no repeated saves while idle.

## Consolidation recommendations

1. Keep the [shared contract](https://github.com/MarshalTitan/SentinelCore/releases/tag/v0.12.0.1) in Core. Keep one editor and one store, with thin entry points in each host. Move remaining duplicated colour and preset widgets into this editor first.
2. Keep Hub as an optional control surface. Reuse its navigation, diagnostics, backups and profile review from the other windows. Avoid moving per-frame drawing into Hub.
3. Consider a single appearance installation with two independently switchable modules after live compatibility testing. Keep Prism’s native hooks isolated from HUD’s replacement renderer. Retain separate safety checks, feature toggles and failure recovery.
4. Keep profile orchestration independent of rendering. Profiles also manages unrelated plugins. Its reviewed attachments should continue referencing a versioned snapshot rather than duplicating the active configuration.
5. Before retiring any installation, export the old files, map character keys and profile associations, preserve module layouts and user opt-ins, retain old commands and IPC aliases, and test a reversible import. Verify that only one copy of each renderer registers during the transition. No plugins were merged or removed in this release.
