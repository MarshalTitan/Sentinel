# Sentinel navigation with MappingTheRealm

## Update the client

1. Add [Puni.sh](https://love.puni.sh/ment.json) in Dalamud Settings under Experimental → Custom Plugin Repositories. Install **MappingTheRealm** by Puni.sh. Enable version 2.0.0.0 or a newer build supporting native IPC version 1.
2. Update Dalamud and refresh the [Sentinel catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json). Update every installed Sentinel plugin that uses movement. Each ZIP supplies its own copies of the shared libraries.
3. Run `/mtr` to complete setup. Open **Test connection** in `/shub navigation` or the plugin's requirements page. Wait for the current territory's first ground mesh. Flight requires its own volume, character access and a suitable location.
4. Keep existing provider settings until you have tried a short supervised route. No Sentinel update uninstalls, disables or reconfigures another plugin.

## Which dependencies to keep

| Workflow | Requirement |
| --- | --- |
| S Rank and Train | MTR for movement. Keep Lifestream for supported travel and check each plugin's alert and combat requirements. |
| Local and worldwide Leves | MTR for movement. Keep Lifestream for supported city transfers. The leve fare policy still applies. |
| Workshop and Exchange | Workshop's built-in movement uses MTR. Exchange can plan purchases independently and waits for movement to be released before handing off approved purchases. Keep Lifestream for established inn and travel shortcuts. |
| Azure | MTR for native field and stage movement. Keep Lifestream for approved travel. **AutoDuty 0.0.0.409 still checks for an installed vnavmesh plugin** during external dungeon traversal. Keep it enabled with AutoDuty. |
| Atlas | Optional MTR previews. Previewing a route never authorizes movement. |
| Scheduler, Profiles, Hub and Rewind | No navigation plugin required for scheduling, profiles, control or diagnostics. The selected workflow determines its own requirements. |

Sentinel's native routes use no compatibility IPC. [AutoDuty](https://github.com/erdelf/AutoDuty/blob/0.0.0.409/AutoDuty/IPC/IPCSubscriber.cs), [GatherBuddy Reborn automatic gathering](https://github.com/FFXIV-CombatReborn/GatherBuddyReborn/tree/7.5.8.31), older quest providers and [certain Lifestream shortcuts](https://github.com/NightmareXIV/Lifestream) can have separate requirements. Verify those before disabling vnavmesh. MTR can expose legacy channels when vnavmesh is absent or disabled. An IPC bridge does not satisfy checks for an installed plugin.

## Controls and recovery

Use **More → Navigation** in Hub or search for MTR. Add Navigation to Quick Launch or the dashboard as needed. Test and refresh after a provider reload. Hub shows the current client's participating owners and requests. It routes cancellation back to the plugin that initiated movement. An external provider may need to finish or be stopped in its own UI. Check that provider before resuming. Closing Hub does not disable standalone navigation.

Hub's travel defaults apply to shared MTR travel calls. Local routes use the initiating workflow's explicit mode, distance, landing policy and approved expenses. A maximum cost of -1 inherits defaults. A nonnegative maximum suppresses paid travel on shared travel calls because the current movement options expose a gil reserve but no exact fare ceiling. Use the destination plugin to set its own teleport limit. Applying a backup does not start a route.

| State | Action |
| --- | --- |
| Missing, disabled, incompatible or IPC unavailable | Verify the loaded Puni.sh build, finish setup and test again. An old provider with a similar name cannot supply the required channels. |
| Loading or generating | Wait for the territory and mesh to match. Avoid repeated requests or teleports. |
| Busy | Check the active owner, manual routes and any external providers. Finish the old trip before starting another. |
| Failed or stalled | Verify the destination's floor, flight access and current objective. Retry the point route or use the owning workflow to rebuild an approved path. Use **Copy navigation report** or request a sanitized capture from Rewind. |

## Blocked ground routes

In Hub, run `/shub movement` and expand **Routes and recovery**. Set **Character defaults** or choose a movement plugin and enable **Use independent settings**. **Fly over blocked routes** starts on. To keep recovery on foot, switch off obstacle flight. Under `/shub navigation` → **Travel preferences**, allow automatic recovery and at least one retry. Existing limits on mounts, flight and dismounting still apply.

On eligible ground trips the route owner checks alternative paths to either side when movement stalls or stops short. It checks both legs before moving and tries up to two ground detours within the retry limit. If those fail, eligible trips can mount outside combat, confirm takeoff, fly to a checked landing area, verify touchdown and dismount. The owner rechecks the original destination before interacting. Stop or pause the owning workflow to interrupt recovery.

| Route owner | Where recovery applies |
| --- | --- |
| Leves | Local and worldwide approaches use Leves’ existing objective-aware detours and flight. Both the Leves and Hub switches must permit flight. |
| Workshop | Gathering, vendors and field approaches. Appraiser and scrip desks use ground detours only. Exchange purchases handed to Workshop follow its settings. |
| Azure | Field hunts and solo leveling. The final Celestium approach stays on foot. |
| Train | Approved travel legs. Short access walks and mark approaches can detour on the ground. The train planner retains control of mark flight. |
| S Rank | Ground travel to a report before the mark is found. Eligible zones already use flight. Parking, proximity and tag paths retain their special checks. |

Exact landings, combat positioning, restricted waypoints, duty movement and other providers’ trips keep their own routing. An Atlas preview cannot start recovery. If no permitted route works, review the owning plugin’s status and move to clear ground before resuming.

## Developer and tester references

Use the [shared Core controller](https://github.com/MarshalTitan/SentinelCore/blob/v0.13.0.5/docs/NAVIGATION.md) for new movement. The [native API](https://github.com/PunishXIV/MappingTheRealm/blob/2.0.0.0/IPC/MappingTheRealmIpc.cs) distinguishes route requests, queries and caller-specific cancellation. The [options](https://github.com/PunishXIV/MappingTheRealm/blob/2.0.0.0/IPC/MovementOptions.cs) apply to supported travel calls. Keep work on the framework thread and validate the actual arrival before interaction.

### Supervised client checks

- Try a blocked ground approach in an unlocked flight zone. Check the detour or confirmed takeoff, landing and objective recheck. Repeat with flight disabled and in a ground-only area.
- Pause during planning, interrupt a detour manually and change zones. Confirm stale paths cannot restart or take over a second workflow.

- Use an idle client. Check missing, disabled, older and current MTR. Repeat with the compatibility bridge off, with vnavmesh absent and with both plugins loaded. Confirm that controls target the right owner and leave a manual MTR route alone.
- Confirm ground arrival in a no-mount area, a flight-enabled route and a cave with overlapping floors. Include a first mesh build, interrupted mount or takeoff, an unreachable point and a zone transition while calculating. Check that pending work cannot act on the old zone.
- Exercise a guarded S/SS approach, a late conductor link and a misleading map. Verify landing, instance changes, death and resurrection, World Visit recovery, and listening for the next valid mark.
- Try a paid leve above and below its limit, an object and Necrologos chain, gathering to HQ subcraft to delivery, and an Azure cast during an avoidance mechanic. Verify third-party duty control and the release of movement between owners.
- Preview a route in Atlas while idle. Check that it never moves. Check pause, retry, stop, disconnect and unload with two clients and confirm the other client is unaffected. Review Hub and Rewind reports for private data before sharing.
