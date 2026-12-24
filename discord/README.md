# Sentinel Discord changelogs

[Run the workflow](https://github.com/MarshalTitan/Sentinel/actions/workflows/discord-changelogs.yml) on `main`. The existing release workflows do not depend on this one.

| Mode | What it does |
| --- | --- |
| `audit` | Checks all supported public manifests, releases, notes and ZIPs. No Discord requests or ledger writes. |
| `routes` | Checks all webhook destinations against the expected server and channels. No posts or ledger writes. |
| `deliver` | Processes new releases only when the environment variable `DISCORD_LIVE` equals `true`. |

## Initial setup and rotation

Use the `sentinel-discord-live` Actions environment restricted to the `main` branch of MarshalTitan/Sentinel. Create an incoming webhook in each plugin's own changelog. Enter its URL directly as the matching environment secret named in the workflow. The names use the display name in uppercase with underscores, with `SRANK_SENTINEL` for S Rank Sentinel. Keep the server and channel IDs in the separate environment secret `DISCORD_ROUTES`, a JSON object with string `guild` and an object `channels` mapping each exact InternalName to a distinct string channel ID. Keep all credentials out of Git, logs, artifacts and chat.

Run `audit` and `routes` before enabling delivery. The baseline in `discord-announcement-state/discord-ledger.json` represents the 23 already-live versions. Preserve it during rotation. To pause, set the environment variable `DISCORD_LIVE` to `false` and wait for any running delivery to finish. Replace only the affected secret, run `routes`, and re-enable delivery. Run `deliver` to reconcile immediately.

## Publication and recovery

Successful Update Sentinel Catalog and Validate Catalog runs trigger reconciliation. A half-hourly schedule and manual dispatch recover delayed or missed triggers. The worker reads trusted first-parent main snapshots and requires a successful run covering the catalog content. It checks the public child manifest, published release, installable ZIP, embedded identity and current live feed. The stable feed determines eligibility even when GitHub labels a tag as a prerelease. Train uses its public release repository. Scheduler uses the central repository's scheduler-releases branch.

Each internal name and version has one record. A conditional contents write reserves it before Discord receives the request. A successful receipt must match the expected webhook, channel and footer. Only the publication key, commit, delivery state and timing are stored. A definitive rejection stays queued. A rate limit delays the next attempt. A held release with suspect notes requires correcting the public notes and running delivery again.

If a record stays `pending`, pause delivery and check that plugin's changelog for the footer `sentinel:InternalName:version`. On the state branch only, mark the record `sent` if found. Change it to `queued` only after confirming Discord did not accept it. Leave uncertain cases pending. Never reset the ledger to recover an individual message.

Run `node --test discord/*.test.mjs` to exercise routing, approval, formatting, receipt and duplicate protections with simulated requests. No webhook credentials are needed.
