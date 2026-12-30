# Player gauges, native readability and Class Swap

## HUD 0.8.15.1, Prism 0.2.3.1 and Hub 0.23.1.1

Use **HUD → Player → Player bar diagnostics** to check HP, MP, cast and XP separately. The same information is in the HUD module inspector in **Hub → Appearance → HUD elements** and **Prism → HUD Elements**. The selected renderer identifies which plugin manages the component. Live diagnostics report whether a bar drew, is covered by native windows, is waiting for data or follows a visibility rule.

- In **Curved / Arc**, enable the separate player cast bar. Unlock the layout for placement previews. During normal play the cast bar needs an active cast and XP needs an eligible job with a valid total.
- **Respect Native Windows** clips only covered artwork and input. Player gauge replacements leave the game’s own visibility settings untouched. Disabling a replacement leaves its native gauge available if enabled in the game.
- For the Mogpendium, enable native styling, **Vendors and exchanges**, **Inner backgrounds** and **Automatic text contrast** in Prism. The parchment header retains dark text. Themed chat controls use inset artwork in the original buttons.
- Run `/sprism contrast` or select **Hub → Appearance → UI Coverage → Text contrast risks**. Scan the game layouts, then generate the report. The report estimates potential issues with the current finish. Dynamic text and transparency still need visual inspection.

## Prism 0.2.3.0 and Hub 0.23.1.0

Open **Prism → Typography** or **Hub → Appearance → Native FFXIV Appearance → Text contrast**. Start with automatic contrast. Turn on stronger lettering for brighter text on dark controls. Glass contrast changes the material separately. Prism keeps coloured item names, requirements and alerts in their native colours.

Prism honours your existing switches. If a window is unchanged, check native styling and its group in **Prism → Native Windows**. Configuration covers Keybind and Support Desk. The tooltip group covers short equipment slot names. Progress covers the achievement log. In the log the dark track shows the unfilled portion. The coloured fill follows the game's progress value, including when a row is recycled as you scroll. Numeric buttons use smaller artwork inside their existing click targets.

## Classy Sentinel 0.8.10.0

Open **Classy Sentinel → Settings → Appearance** or enter `/shub swap` with Classy running. Drag **Class Swap Background Opacity**, or Ctrl-click and enter a percentage. At 0% the panel surface, edge and shadow disappear. The job tiles, settings button and selection remain usable. **Reset** restores the current theme's background. Expand **Class Swap style and spacing** for additional styling, including a background that appears only on hover.

Hub runs the owning plugin's editor directly. Both plugins work with Hub closed or absent. Updating Sentinel Profiles to 0.2.5.1 adds validation for Prism's two new contrast preferences. Older backups that omit them leave your current values in place.

## In-game checks

- Switch Keybind categories. Compare both key columns, modifier combinations and unassigned keys before and after hovering or selecting them.
- In Support Desk, expand topics, scroll, search and open a result. Check a contact form without submitting it.
- In Adjust Price, check both sets of arrows, the entry caret and mouse targets. Cancel the edit.
- Compare the shortest and longest slot names and check both Classes/Jobs tabs. Confirm the item detail tooltip keeps its original rarity and requirement colours.
- Compare empty, partial and complete achievement gauges on multiple tabs. Disable styling and check the original windows return.
- Test Class Swap at 0%, 25%, 50%, 75% and 100% with mouse and controller. Confirm the chosen value survives a restart and Reset resumes following the theme.
