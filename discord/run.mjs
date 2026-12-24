import { createHash } from 'node:crypto';
import { inspectPluginZip, validateCatalog } from '../generator/catalog.mjs';
import { deliver, destinations, message, project, routes, sameBuild, stable, validateRelease,
  verifyDestination } from './announcements.mjs';
import { catalogAt, checkState, checkedSHA, scan } from './history.mjs';

const stateBranch = 'discord-announcement-state';
const statePath = 'contents/discord-ledger.json';
const mode = process.env.MODE;
const token = process.env.GITHUB_TOKEN;
const headers = { Accept: 'application/vnd.github+json', 'X-GitHub-Api-Version': '2022-11-28' };
const raw = 'https://raw.githubusercontent.com/MarshalTitan/';

async function get(url, init = {}) {
  const r = await fetch(url, { redirect: 'error', signal: AbortSignal.timeout(30000), ...init });
  if (!r.ok) throw Error('HTTP failure');
  return r;
}

async function github(path, repo = 'Sentinel', options = {}) {
  const url = 'https://api.github.com/repos/MarshalTitan/' + repo + '/' + path;
  const auth = { ...headers, Authorization: 'Bearer ' + token, 'Content-Type': 'application/json' };
  const r = await get(url, { headers: auth, ...options });
  return r.json();
}

async function successfulRuns(from) {
  const result = [];
  const since = new Date(from - 86400000).toISOString().slice(0, 10);
  for (const workflow of ['validate.yml', 'update-catalog.yml']) {
    for (let page = 1; ; page++) {
      const path = 'actions/workflows/' + workflow + '/runs?branch=main&status=success&created=%3E%3D' +
        since + '&per_page=100&page=' + page;
      const { workflow_runs: runs, total_count: count } = await github(path);
      if (count > 1000) throw Error('Too many runs. Review ledger cursor.');
      result.push(...runs);
      if (runs.length < 100 || page * 100 >= count) break;
    }
  }
  return result;
}

async function ledger() {
  const file = await github(statePath + '?ref=' + stateBranch);
  const state = JSON.parse(Buffer.from(file.content, 'base64'));
  checkState(state);
  let sha = checkedSHA(file.sha);
  let last = JSON.stringify(state);
  let failed = false;
  async function save() {
    if (mode !== 'deliver' || failed) throw Error('Ledger locked');
    if (last === JSON.stringify(state)) return;
    failed = true;
    checkState(state);
    const content = Buffer.from(JSON.stringify(state, null, 2) + '\n').toString('base64');
    const result = await github(statePath, 'Sentinel', { method: 'PUT', body: JSON.stringify({
      message: 'Record Discord announcement progress', branch: stateBranch, sha, content,
    }) });
    sha = checkedSHA(result.content.sha);
    last = JSON.stringify(state);
    failed = false;
  }
  return { state, save, locked: () => failed };
}

async function publicCatalog() {
  const r = await get(raw + 'Sentinel/main/repo.json?discord=' + Date.now());
  const snapshot = await r.json();
  validateCatalog(snapshot);
  return snapshot;
}

async function confirmChild(route, e) {
  const base = raw + route.repository + '/';
  const latest = await (await get(base + route.branch + '/repo.json?discord=' + Date.now())).json();
  const current = stable(latest, route);
  if (sameBuild(current, e)) return;
  // When releases arrive in quick succession, compare with the historical
  // child manifest instead of substituting the newest version or notes.
  for (let page = 1; page <= 5; page++) {
    const history = await github('commits?path=repo.json&sha=' + route.branch +
      '&per_page=20&page=' + page, route.repository);
    for (const revision of history) {
      const data = await (await get(base + checkedSHA(revision.sha) + '/repo.json')).json();
      if (sameBuild(stable(data, route), e)) return;
    }
    if (history.length < 20) break;
  }
  throw Error('Child mismatch');
}

async function prepare(route, e) {
  await confirmChild(route, e);
  const release = await github('releases/tags/v' + e.AssemblyVersion, route.repository);
  const asset = validateRelease(route, e, release);
  const r = await get(e.DownloadLinkInstall, { redirect: 'follow', signal: AbortSignal.timeout(60000) });
  const bytes = Buffer.from(await r.arrayBuffer());
  if (bytes.length !== asset.size ||
      (asset.digest && asset.digest !== 'sha256:' + createHash('sha256').update(bytes).digest('hex')))
    throw Error('Asset mismatch');
  inspectPluginZip(bytes, e, { label: 'stable', version: e.AssemblyVersion, apiLevel: e.DalamudApiLevel });
  const live = stable(await publicCatalog(), route);
  return message(route, e, release, live);
}

async function run() {
  if (process.env.GITHUB_REPOSITORY !== project || process.env.GITHUB_REF !== 'refs/heads/main' ||
      !['audit', 'routes', 'deliver'].includes(mode) || !token) throw Error('Invalid context');
  if (mode === 'deliver' && process.env.DISCORD_LIVE !== 'true') {
    console.log('Delivery paused. No Discord requests made.');
    return;
  }
  const { state, save, locked } = await ledger();
  await scan(state, successfulRuns);
  if (mode === 'deliver') await save();
  const destination = mode === 'audit' ? null : destinations(process.env);
  let failures = 0;
  if (mode !== 'deliver') {
    const current = await publicCatalog();
    for (const route of routes) {
      // Never print request errors, credentials, release bodies or Discord responses.
      try {
        if (mode === 'routes') await verifyDestination(destination(route));
        else await prepare(route, stable(current, route));
        console.log(route.id + ' ' + mode + ' OK');
      } catch {
        console.log('::error::' + route.id + ' failed ' + mode + ' verification.');
        failures++;
      }
    }
    console.log((routes.length - failures) + '/' + routes.length + ' verified. No posts or state changes.');
    console.log('Non-final records: ' + Object.values(state.records).filter(r => r.status !== 'sent').length);
  } else {
    let sent = 0;
    for (const [key, record] of Object.entries(state.records)) {
      if (record.status === 'sent') continue;
      if (record.status === 'pending') {
        console.log('::error::Check Discord before resolving pending ' + key);
        failures++;
        continue;
      }
      if (record.retryAfter > Date.now()) continue;
      const [id, version] = key.split(':');
      const route = routes.find(r => r.id === id);
      let phase = 'publication and public notes';
      try {
        const e = stable(catalogAt(record.commit), route);
        if (e.AssemblyVersion !== version) throw Error('Ledger mismatch');
        const payload = await prepare(route, e);
        phase = 'destination or receipt';
        await deliver(record, destination(route), payload, save);
        if (record.status === 'sent') {
          console.log('Confirmed ' + key);
          sent++;
        }
      } catch {
        if (locked()) throw Error('Ledger write failed');
        console.log('::error::Check ' + key + ' (' + phase + ', ' + record.status + ')');
        failures++;
      }
    }
    console.log('Confirmed new Discord messages: ' + sent);
  }
  if (failures) process.exitCode = 1;
}

run().catch(() => {
  console.log('::error::Announcement process stopped. Check the dispatch mode, channel configuration, main history and ledger.');
  process.exitCode = 1;
});
