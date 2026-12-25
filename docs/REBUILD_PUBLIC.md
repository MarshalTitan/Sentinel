# Rebuild a public Sentinel source tag

The [manual Windows workflow](../.github/workflows/rebuild-public.yml) checks the 23 installable plugins and three Core libraries. It compares the public ZIP digests to the reviewed registry and checks the bytes of each rebuilt primary plugin DLL or full ZIP against its published counterpart. It also compares the three public Core libraries. A failure stops the affected comparison. Runs have read-only access and do not update the catalog.

The Python helper prepares the 20 public plugin tags and SentinelCore in [pinned-inputs.json](../release/pinned-inputs.json). It follows the recorded release tag, including Relay's stable 0.5 line. It never changes a published tag, catalog entry or installed plugin. The other three builds run directly from their project scripts. See [Train](https://github.com/MarshalTitan/SentinelTrain-Releases), [Scheduler](https://github.com/MarshalTitan/Sentinel/tree/scheduler-releases) and [Leves](https://github.com/MarshalTitan/SentinelLeves).

## Inspect or prepare

Use Python 3.12 and Git from the root of the public Sentinel catalog. The preview command prints the exact tag, revision, workflow URL and local validation steps without downloading anything. The command with `--into` creates a fresh source directory, verifies the tag target before checkout and unpacks the reference archive. Omit `--api` for source only.

```powershell
python release/rebuild-public.py --help
python release/rebuild-public.py SentinelGoals
python release/rebuild-public.py SentinelGoals --into goals-source --api
```

Use a **new** directory for each run. The SDK pin sits beside the clean repository checkout. HUD's Core checkout must match its tagged gitlink and the corresponding `coreCommit` in the build inputs. The shared library build uses its own current release pin. The helper verifies the archive SHA-256 before extraction. Core, S Rank, Workshop, Atlas, Azure, Exchange and Rewind use [Dalamud API 15.0.5.0](https://github.com/goatcorp/dalamud-distrib/commit/ab5a79e4759de309924415f2c11ebb7a3f870793) for these releases. Other tags retain [Dalamud API 15.0.4.3](https://github.com/goatcorp/dalamud-distrib/commit/def51a4c46309bc091803ca4b83df5154387699c).

## Build and test

Use a disposable Windows x64 environment with PowerShell 7.4+, SDK 11.0.101 and the .NET 10 targeting pack and runtime supplied by SDK 10.0.405. Make `python`, `git`, `pwsh` and `dotnet` available on PATH. Workshop also needs rustup, Cargo and the MSVC C++ build tools. It installs toolchain 1.94.0 in its isolated workspace.

```powershell
python release/rebuild-public.py SentinelGoals --into goals-build --build
```

Only `--build` runs the tagged project code. It includes reference preparation, checks the selected SDK and runs local build and validation commands. These need internet access for public dependencies. It gives child processes separate temporary, Git, application data, package and CLI directories and omits inherited token and credential variables. A disposable runner isolates other system tools and settings. The reference directory is inside the new workspace. No GitHub sign-in, game installation or publication step is required.

For most plugins the resulting ZIP is under `<repository>/bin/Release/<plugin>/latest.zip`. HUD uses `SentinelHUD/src/SentinelHUD/bin/Release/SentinelHUD/latest.zip`. Core builds libraries and runs tests. Hub loads its pinned font and Core packages separately to avoid fetching a moving API archive. Prism stamps its checked-out commit and normalizes installer timestamps with Python 3.12. Workshop also compiles the pinned solver. Duo runs its loopback test. These commands focus on local validation. See the printed workflow for the original audit and packaging checks.

## Reproduction limits

The [Windows runner image](https://github.com/actions/runner-images/blob/win25-vs2026/20261213.340/images/windows/Windows2025-VS2026-Readme.md) had 10.0.405 and 11.0.101 installed. Earlier tags lacked `global.json`. The replay selects 11.0.101 explicitly, based on the highest available SDK and the [Scheduler comparison](https://github.com/MarshalTitan/Sentinel/actions/runs/50947632512). The original logs do not identify the selected SDK for every compiler invocation. Toolchain selection, reference archive, Core packages and source commits are pinned here. Use GitHub's original HTTPS remote spelling and the recorded CI flags for path mapping. HUD needs the actual Core submodule checkout. The helper sets those values automatically. Workshop builds the Rust worker with reproducible linking and remapped paths and checks the digest in the managed plugin.

Remaining public downloads, machine paths, native toolchain changes, runtime behavior and ZIP timestamps can affect the output. The workflow compares the complete installer bytes for Leves, Prism, Scheduler and Workshop. For the other projects a primary DLL comparison does not verify every rebuilt helper, resource, PDB or ZIP metadata byte. Public ZIPs are independently verified against the recorded SHA-256 digests. Passing a rebuild does not establish in-game behavior.

When adopting a new release as the audited baseline, update the [source registry](../generator/source-registry.json) and the helper's inputs together. Check whether the project's commands or SDK have changed. New source tags are checked before catalog promotion independently of this manual rebuild.

To check the helper without network access, run `python -B -m unittest discover -s release -p test_rebuild_public.py`.
