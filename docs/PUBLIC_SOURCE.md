# Public source and release policy

Install and update every Sentinel plugin using the [single Sentinel catalog](https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json) under Dalamud Settings → Experimental → Custom Plugin Repositories. Users do not need GitHub credentials, contributor access or additional repositories. SentinelCore ships inside each package.

## Finding a build

The catalog's [plugin registry](../generator/plugins.json) records the public owner, repository, manifest branch and internal name. The [source registry](../generator/source-registry.json) identifies the public development branch and a reviewed baseline for each plugin. Use the specific release tag from the install URL to rebuild a version. A default branch can change after release.

| Plugin | Public development location | Child manifest |
| --- | --- | --- |
| Train | [SentinelTrain-Releases](https://github.com/MarshalTitan/SentinelTrain-Releases) | main |
| Scheduler | [Sentinel, scheduler-releases](https://github.com/MarshalTitan/Sentinel/tree/scheduler-releases) | scheduler-releases |
| Relay | [SentinelRelay, release-0.5](https://github.com/MarshalTitan/SentinelRelay/tree/release-0.5) | main |
| Leves | [SentinelLeves](https://github.com/MarshalTitan/SentinelLeves) | main |
| Shared libraries | [SentinelCore](https://github.com/MarshalTitan/SentinelCore) | Separate tagged NuGet releases |

Other plugins use the matching public repository under MarshalTitan. Source and distribution can share a repository without sharing a branch. Scheduler jobs may update only their own release branch. A contributor should never repoint the catalog's main branch to a plugin project.

## Before a release

1. Work in the public development location. Audit the complete history and confirm asset and dependency redistribution rights before opening any previously private repository. If exposure is unsafe, keep the old history private and publish the audited, licensed implementation with intact attribution in a clean public history. Do not commit tokens, personal identifiers, raw configurations or private build logs.
2. Commit editable source, SDK projects, required solution files, license notices, dependency pins, tests, installation and build instructions and a build workflow. Every required project reference must be available from a clean checkout. Pin submodules by commit and document their public URLs. Keep private services optional.
3. Register new identities in Core and Hub, the catalog, installer artwork, distribution ownership and source policy. Verify standalone operation and controls. Keep InternalName, saved configuration and the official feed stable.
4. Publish required Core dependencies first. Add their version, source commit, public NuGet filenames and hashes under `core` in the source registry. Retain pins for releases still in use. For each project include `sentinelcore-packages.json` or a matching NuGet lock file.
5. Build and test a clean checkout. Record the SDK, Dalamud dependency and all external inputs required for a repeat build. Use a literal four-part Version property in the primary project or nearest Directory.Build.props. Keep tests and the build workflow in the same source revision. Leves must retain its host and World projects.
6. Set the tag to `v` followed by the four-part release version and target the exact build commit. Include its full 40-character Git revision as UTF-8 text in `SOURCE_COMMIT.txt` at the ZIP root or preserve the full revision in the compiled DLL. A stamp that disagrees with the tag is rejected. Never reuse a version or move a release tag.
7. Publish the versioned release ZIP, check its digest, update only that plugin's child manifest and reconcile the catalog. A normal subsequent release uses the tag and embedded revision automatically. The reviewed source baseline remains unchanged until explicitly reviewed again. For a new identity, add its reviewed baseline after building and before promotion.
8. Run the public checks against the candidate and verify the actual install in a supervised client. Preserve the successful package, run URL, tag, dependency checks and any game-only test limitations.

## Checks

Run `npm test` with Node.js 22 for offline policy tests. Run `node generator/audit-public-source.mjs public-source.json` with Git and public internet access for the independent full audit. The [public source workflow](../.github/workflows/public-source.yml) uploads the report on pushes to main, pull requests, manual runs and weekly checks.

The catalog generator and publisher check new or changed candidates before replacement. They keep the last working entry when a source or package check fails and reject new entries with no safe fallback. The full audit checks all committed versions, including entries unchanged in the last reconciliation. It fetches tags anonymously into disposable bare repositories and does not check out or run plugin code. It verifies project versions, project references, source and test presence, dependency records, public downloads, package structure, Hub registration, icon and source evidence.

The first review pins existing release ZIP hashes to reviewed source commits. The original Leves 0.2.0.0 and Scheduler 0.1.2.1 packaging tags predate public retention of their complete editable sources. Only the two original version, tag commit and ZIP digest combinations can produce a historical exception. Reports flag these as packaging only. Any newer version must meet the source requirements.

These checks verify traceability. A source stamp records the revision declared by the build. Each plugin still needs clean builds and tests in its own workflow. Exact binary reproducibility also depends on the original SDK and external inputs. Live gameplay, licensing and review of personal data require separate verification.
