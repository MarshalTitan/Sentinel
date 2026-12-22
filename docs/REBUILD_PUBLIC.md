# Rebuild a public Sentinel source tag

This tool prepares the 19 public plugin tags and SentinelCore in [pinned-inputs.json](../release/pinned-inputs.json). It follows the recorded release tag, including Relay's stable 0.5 line. It never changes a published tag, catalog entry or installed plugin. Train, Scheduler and Leves have separate build instructions in their owning projects.

## Inspect or prepare

Use Python 3.12 and Git from the root of the public Sentinel catalog. The preview command prints the exact tag, revision, workflow URL and local validation steps without downloading anything. The command with `--into` creates a fresh source directory, verifies the tag target before checkout and unpacks the reference archive. Omit `--api` for source only.

```powershell
python release/rebuild-public.py --help
python release/rebuild-public.py SentinelGoals
python release/rebuild-public.py SentinelGoals --into goals-source --api
```

Use a **new** directory for each run. The SDK pin sits beside the clean repository checkout. HUD's Core checkout must match its gitlink. The helper checks the SHA-256 of [Dalamud API 15.0.4.3](https://github.com/goatcorp/dalamud-distrib/commit/def51a4c46309bc091803ca4b83df5154387699c) before extraction.

## Build and test

Use a disposable Windows x64 environment with PowerShell 7.4+, SDK 11.0.101 and the .NET 10 targeting pack and runtime supplied by SDK 10.0.405. Make `python`, `git`, `pwsh` and `dotnet` available on PATH. Workshop also needs rustup, Cargo and the MSVC C++ build tools. It installs toolchain 1.94.0 in its isolated workspace.

```powershell
python release/rebuild-public.py SentinelGoals --into goals-build --build
```

Only `--build` runs the tagged project code. It includes reference preparation, checks the selected SDK and runs local build and validation commands. These need internet access for public dependencies. It gives child processes separate temporary, Git, application data, package and CLI directories and omits inherited token and credential variables. A disposable runner isolates other system tools and settings. The reference directory is inside the new workspace. No GitHub sign-in, game installation or publication step is required.

For most plugins the resulting ZIP is under `<repository>/bin/Release/<plugin>/latest.zip`. HUD uses `SentinelHUD/src/SentinelHUD/bin/Release/SentinelHUD/latest.zip`. Core builds libraries and runs tests. Hub loads its pinned font and Core packages separately to avoid fetching a moving API archive. Workshop also compiles the pinned solver. Duo runs its loopback test. These commands focus on local validation. See the printed workflow for the original audit and packaging checks.

## Reproduction limits

The [Windows runner image](https://github.com/actions/runner-images/blob/win25-vs2026/20261213.340/images/windows/Windows2025-VS2026-Readme.md) had 10.0.405 and 11.0.101 installed. These tagged projects have no `global.json`. The replay selects 11.0.101 explicitly, based on the highest available SDK and the [Scheduler comparison](https://github.com/MarshalTitan/Sentinel/actions/runs/50947632512). The original logs do not identify the selected SDK for every compiler invocation. Toolchain selection, reference archive, Core packages and source commits are pinned here. Remaining public downloads, machine paths, runtime behavior and ZIP timestamps can affect the output. Rebuilding does not establish historical byte identity or in-game behavior.

To check the helper without network access, run `python -B -m unittest discover -s release -p test_rebuild_public.py`.
