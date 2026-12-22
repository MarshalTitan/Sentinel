# Sentinel Scheduler

Install from the [Marshal Titan catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json) in Dalamud and open `/sscheduler`.

Sentinel Scheduler 0.1.1.4 updates the installer and bundled icon to the shared Obsidian shield. Existing preferences and gameplay behavior are unchanged.

Sentinel Scheduler 0.1.1.3 shares read-only Big Fish timing, preparation and activity status with Sentinel Goals. Sentinel Rewind can receive plan changes, provider readiness and request outcomes. No target names, character information or chat are sent. Provider confirmation remains mandatory.

Version 0.1.1.2 adds Modern 3 / Obsidian with an adjustable text size and sidebar. Open **Settings** to choose Modern 2 or Obsidian. Minimize to see the next activity and restore to return to the same page.

## Set up a supervised session

1. Under Fishing, leave the fish you need checked. The eight included forecasts run locally. Clear caught targets yourself. Mark Coral Manta caught separately. Keep the default 45-minute buffers or adjust either one.
2. In Auto PvP Series Grind select Frontline and set your Series goal. In WahTools configure your fishing gear, bait and Indigo route. Configure both providers to avoid independent repeat jobs that could overlap.
3. Start Scheduler. The Dashboard checks for clear duty and queue flags, an idle WahTools signal and a gap in the forecast. Confirm the provider is stopped and the chosen mode is correct before requesting Frontline.
4. At the cutoff, if an automated match is running and finish is **off**, use Finish after this match once. If finish is already on, leave it alone. Handle a pending queue in game. Wait for the duty to end and verify the PvP plugin has stopped with no requeue.
5. Confirm the target before sending a single catch request. For Coral Manta, verify the correct Indigo voyage in WahTools. A boat request becomes available only during the registration window. A provider can reject a request. Verify travel, boarding and catches in the game.
6. When fishing is done, mark the fish caught or let the window close. The next Frontline prompt requires clear conditions and five seconds of idle observations.

Start, Pause and Stop control Scheduler. They do not stop a task already running in another plugin. Every provider request needs your confirmation. No unattended switching is enabled. The command buttons target Auto PvP Series Grind 2.18.1.0 and WahTools 20.0.0.92.

Forecast conditions and weather logic use the [FFX|V Fish Tracker](https://github.com/icykoneko/ff14-fish-tracker-app/tree/f5a51e5d3eb0eccb9a5e25899397e0d9cb5a6f66) under the included MIT license. No network requests or account data are needed for forecasts.



## Calendar in 0.1.2.0

Open the weekly calendar from the dashboard. Drag an activity onto a day or a start time. Completed daily and weekly reminders advance to the next available date. The calendar uses local time, respects known fishing buffers and recalculates after delays. Use Start timer and Complete for historical estimates. Enable local reminders while monitoring if desired. Hub and Duo plans require your approval. Calendar entries never dispatch gameplay or abandon duties.

## Calendar update 0.1.2.1

Check both players’ readiness and plan approval before importing a private Duo reminder. Calendar history now shows the duration of timed activities.
