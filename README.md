# Sentinel Scheduler

Install from the [Marshal Titan catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json) in Dalamud and open `/sscheduler`.

The public `scheduler-releases` branch of [MarshalTitan/Sentinel](https://github.com/MarshalTitan/Sentinel/tree/scheduler-releases) is the development project for Scheduler. Use it for all future changes. The old development history stays separate to protect contributor contact details. Existing release URLs and settings are unchanged.

## Build from source

Use a clean Windows clone with Git, PowerShell 7.4+, Python 3.11+ and .NET SDK 10.0.403. The build verifies a pinned Dalamud API 15 reference archive and two specific SentinelCore packages without using an installed game or user profile. The solution is `SentinelScheduler.slnx`.

```powershell
git clone --branch scheduler-releases --single-branch https://github.com/MarshalTitan/Sentinel.git Scheduler
cd Scheduler
./scripts/build.ps1 -CompareBaseline
```

The 0.1.2.1 source baseline runs scheduling checks and an in-memory Dalamud startup and disposal test. It compares the packaged method signatures and executable bodies, manifests, dependencies, artwork and notices against the original pinned release. Compiler revision metadata changes with the public commit. Keep the original ZIP and release tag unchanged. The generated package is `.scratch/SentinelScheduler.zip`. No private inputs are required.

## Third-party components

The build carries the existing MIT notices for the Fish Tracker and SentinelCore, and the font license for Lato. The API reference archive stays out of the plugin ZIP. Auto PvP Series Grind and WahTools are optional external integrations. Neither one's source nor binary is bundled.

## Set up a supervised session

1. Under Fishing, leave the fish you need checked. The eight included forecasts run locally. Clear caught targets yourself. Mark Coral Manta caught separately. Keep the default 45-minute buffers or adjust either one.
2. In Auto PvP Series Grind select Frontline and set your Series goal. In WahTools configure your fishing gear, bait and Indigo route. Configure both providers to avoid independent repeat jobs that could overlap.
3. Start Scheduler. The Dashboard checks for clear duty and queue flags, an idle WahTools signal and a gap in the forecast. Confirm the provider is stopped and the chosen mode is correct before requesting Frontline.
4. At the cutoff, if an automated match is running and finish is **off**, use Finish after this match once. If finish is already on, leave it alone. Handle a pending queue in game. Wait for the duty to end and verify the PvP plugin has stopped with no requeue.
5. Confirm the target before sending a single catch request. For Coral Manta, verify the correct Indigo voyage in WahTools. A boat request becomes available only during the registration window. A provider can reject a request. Verify travel, boarding and catches in the game.
6. When fishing is done, mark the fish caught or let the window close. The next Frontline prompt requires clear conditions and five seconds of idle observations.

Start, Pause and Stop control Scheduler. They do not stop a task already running in another plugin. Every provider request needs your confirmation. No unattended switching is enabled. The command buttons target Auto PvP Series Grind 2.18.1.0 and WahTools 20.0.0.92.

Forecast conditions and weather logic use the [FFX|V Fish Tracker](https://github.com/icykoneko/ff14-fish-tracker-app/tree/f5a51e5d3eb0eccb9a5e25899397e0d9cb5a6f66) under the included MIT license. No network requests or account data are needed for forecasts.



## Activity calendar · 0.1.2.0

Use **Dashboard → Open weekly calendar**. Schedule a one-time, daily or weekly reminder in local time. Lower priority numbers resolve equal requested starts. Drag an activity onto a day or onto another start time to swap them. Each template keeps one outstanding occurrence. Completing it schedules the next occurrence and skips expired repeats. The calendar keeps up to 128 entries per character. Start a timer manually and choose Complete for a measured duration. Estimates use the last ten measurements of that activity and row from a rolling history of 512 samples.

The revised times reserve known fishing preparation and recalculate when an activity takes longer. Calendar entries are advisory and never dispatch gameplay actions or abandon a duty. The separate opt-in coordination rules under Priorities still apply to your selected workflows. Optional local reminders run only during monitoring. Use the Duo button for an accepted, ready plan with consent. Only the duration and a generic reminder are stored. Hub can submit an approved plan through Sentinel.SentinelScheduler.Plan.v1. No partner identifiers, activity notes or commands are accepted. Calendars are local to this character. Relogging cancels live timing and keeps the unfinished appointments.
