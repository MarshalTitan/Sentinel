# Sentinel Scheduler

Install from the [Marshal Titan catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json) in Dalamud and open `/sscheduler`.

The public `scheduler-releases` branch of [MarshalTitan/Sentinel](https://github.com/MarshalTitan/Sentinel/tree/scheduler-releases) is the development project for Scheduler. Use it for all future changes. The old development history stays separate to protect contributor contact details. Existing release URLs and settings are unchanged.

## Leves and Workshop · 0.1.4.0

Configure the batch, spending limits, materials, gathering, crafting and delivery in the owning plugin. Avoid arming the same queue in both its own recurring launcher and Scheduler. Review the character and queue before starting.

1. Open **Priorities**. Enable coordination, turn on **Require calendar slots for Leves and Workshop** and select the participating queues. Without this option, the existing once-per-monitoring-session behavior remains in effect.
2. Open **Calendar** or **/shub batches**. Choose the plugin, time, duration, repetition and priority. Schedule the entry, then mark **Start configured queue for this slot and repeats**. Imported plans start as reminders. Dragging a marked entry disarms it.
3. Start Scheduler. The slot is a launch window in local time. A protected fishing or train window, an active timer, another owner or unsafe conditions can postpone or prevent the start. A request uses the current provider queue and its own permission checks. It neither creates an order nor purchases items directly. A failed calendar save blocks the request. A decline or lost reply consumes the occurrence. Missed starts never accumulate.
4. To resume after fishing, enable both interruption and continuation in **Priorities**. Scheduler waits for Workshop to reach a safe pause boundary. A linked production and delivery queue pauses and resumes through Leves, which verifies its existing order. A manual pause never grants resume permission.
5. For allowance forecasts, add a Leves appointment or select Leves under **Priorities**. The calendar estimates time to cap from the current client's balance and next grant. Local chat reminders can warn when the cap is within one grant. A warning does not start a queue.

## Build from source

Use a clean Windows clone with Git, PowerShell 7.4+, Python 3.11+, .NET SDK 11.0.101 and the .NET 10 runtime and targeting pack from SDK 10.0.405. The build verifies a pinned Dalamud API 15 reference archive and two specific SentinelCore packages without using an installed game or user profile. The solution is `SentinelScheduler.slnx`.

```powershell
git clone --branch v0.1.4.0 --single-branch https://github.com/MarshalTitan/Sentinel.git Scheduler
cd Scheduler
./scripts/build.ps1
```

The build runs scheduling checks and simulated Dalamud startup and disposal checks. It creates `.scratch/SentinelScheduler.zip`, including `SOURCE_COMMIT.txt`. Check the build hash against the SHA-256 digest on the GitHub Release page. The original private contributor metadata stays out of this repository. Earlier public downloads are unchanged.

For future development, clone `scheduler-releases` instead of a version tag. Keep the package version in both the plugin project and plugin manifest. Update `RELEASE.md` and commit the approved release with subject `Publish Scheduler <version>`. This exact subject on the public Scheduler branch enables publication. The workflow first builds and tests twice and requires matching package hashes. It checks that both DLLs identify the release commit, publishes its tag, compares a fresh anonymous download, then promotes the scheduler manifest. Never edit old tags, manually replace release assets, or commit a binary package in place of source.

## Calendar update 0.1.2.2

The seven-day view includes projected daily and weekly entries. Projected entries account for reserved fishing windows, available time and priority. An overdue reminder retains a single outstanding occurrence. The preview assumes completion and skips elapsed repeats. Only the current occurrence can be moved, completed, sent to Hub or announced locally. If an activity crosses its requested date or a running timer exceeds its estimate, the calendar shows a warning. Active duties keep running.

## Source recovery

[Source for 0.1.2.1](https://github.com/MarshalTitan/Sentinel/tree/f0901d53ae3f51d43f4cf0307e1c8f037dc1323e) was verified against the historical download. The [comparison](https://github.com/MarshalTitan/Sentinel/actions/runs/50947632512) checked all 560 scheduling methods and 322 plugin methods, dependencies, manifests, notices and artwork. That historical build installed a 10.0 SDK but the hosted runner selected 11.0.101 to compile for .NET 10. New builds pin this compiler explicitly. The old tag and installer still point to the original package. To repeat the comparison, use the linked baseline checkout, set its `global.json` SDK version to `11.0.101` and run `./scripts/build.ps1 -CompareBaseline` with the .NET 10 targeting pack installed.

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

The revised times reserve known fishing preparation and recalculate when an activity takes longer. Unmarked entries remain advisory. Starting a queue never abandons a duty. The separate opt-in coordination rules under Priorities still apply to your selected workflows. Optional local reminders run only during monitoring. Use the Duo button for an accepted, ready plan with consent. Only the duration and a generic reminder are stored. Hub can submit an approved plan through Sentinel.SentinelScheduler.Plan.v1. No partner identifiers, activity notes or commands are accepted. Calendars are local to this character. Relogging cancels live timing and keeps the unfinished appointments.

## Navigation handoffs

Scheduler checks the current client's navigation owner before starting or resuming work. Confirmed fishing and Frontline handoffs reserve movement through acknowledgement and release it on idle, rejection, logout or unload. Pausing another Sentinel workflow is still available at its safe boundary.

Scheduler does not initiate routes or require MappingTheRealm. Keep the dependencies of your selected activity provider. Existing queues and preferences are preserved.

## 0.1.4.2 · Appearance

Scheduler now follows Hub’s theme and scale when embedded. Standalone appearance settings and saved schedules are preserved.

## 0.1.4.3 · Travel time

Use Priorities to opt into route estimates from the last eleven observed successful trips per plugin for this character. The median is an estimate across routes. Earlier reminders never authorize earlier starts. Navigation leases and manual motion reported by Hub defer starts and resumes.
