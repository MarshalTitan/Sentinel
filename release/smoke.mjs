import { readPublic } from './public-read.mjs';
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { entry, verificationTargets, requireCandidateChild, waitForCatalog } from './distribution.mjs';
import { decodeContentsResponse, validateEntry, verifyEntryAssets } from '../generator/catalog.mjs';
const registry = JSON.parse(readFileSync('generator/plugins.json', 'utf8'));
const candidate = JSON.parse(readFileSync('repo.json', 'utf8'));
const json = readPublic;
const readPublished = () => json('https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json');
const published = await readPublished();
const targets = verificationTargets(registry, candidate, published, process.env.GITHUB_EVENT_NAME === 'pull_request');
for (const { name, repository, deferred } of targets) {
  if (deferred || repository === 'MarshalTitan/Sentinel') {
    // A PR cannot publish its catalog before merge. Validate its exact public child and assets instead.
    const record = registry.find(value => value.internalName === name);
    const expected = entry(candidate, name);
    if (repository === 'MarshalTitan/Sentinel') {
      // Verify the public branch directly, just as the child repositories verify their main feeds.
      const feed = 'https://raw.githubusercontent.com/' + repository + '/' + encodeURIComponent(record.branch) + '/repo.json';
      await waitForCatalog({ read: () => json(feed), expected,
        timeoutMs: 300000, intervalMs: 10000, log: console.log });
    } else {
      const payload = await json('https://api.github.com/repos/' + repository + '/contents/repo.json?ref=' +
        encodeURIComponent(record.branch));
      requireCandidateChild(decodeContentsResponse(payload, name), expected);
    }
    validateEntry(expected, record);
    await verifyEntryAssets(expected);
    if (!deferred) {
      // The first response can still predate a newly merged release.
      await waitForCatalog({ read: readPublished, expected, timeoutMs: 300000, intervalMs: 10000, log: console.log });
      console.log('Verified public release branch, assets and central catalog for ' + name);
      continue;
    }
    console.log('Verified authoritative child and public assets for candidate ' + name +
      ' ' + expected.AssemblyVersion + '; exact central equality is required after merge.');
    continue;
  }
  // Every identity is mandatory after merge; existing unchanged identities remain mandatory in PRs.
  execFileSync(process.execPath, ['release/distribute.mjs'], { stdio: 'inherit',
    env: { ...process.env, SENTINEL_REPOSITORY: repository, SENTINEL_INTERNAL_NAME: name,
      SENTINEL_PUBLISH_CHILD: 'false', SENTINEL_TIMEOUT_SECONDS: '300',
      SENTINEL_SOURCE_TOKEN: '', SENTINEL_NOTIFICATION_TOKEN: '' } });
}

// Only exercise published upgrades after the public catalog matches each child.
if (process.env.GITHUB_EVENT_NAME !== 'pull_request')
  execFileSync('python', ['-B', 'release/upgrade-smoke.py'], { stdio: 'inherit' });
