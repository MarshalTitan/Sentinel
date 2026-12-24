import { execFileSync } from 'node:child_process';
import { compareVersions, validateCatalog } from '../generator/catalog.mjs';
import { project, routes, stable } from './announcements.mjs';

function git(...args) {
  // Do not pass the webhook environment to subprocesses.
  return execFileSync('git', args, { encoding: 'utf8', env: { PATH: process.env.PATH,
    ...(process.env.SystemRoot ? { SystemRoot: process.env.SystemRoot } : {}) } }).trim();
}

export function checkedSHA(sha) {
  if (!/^[0-9a-f]{40}$/.test(sha)) throw Error('Invalid revision');
  return sha;
}

export function catalogAt(sha) {
  const snapshot = JSON.parse(git('show', checkedSHA(sha) + ':repo.json'));
  validateCatalog(snapshot);
  return snapshot;
}

export function history(cursor) {
  const head = checkedSHA(git('rev-parse', 'HEAD'));
  if (head === cursor) return [];
  const data = git('log', '--first-parent', '--reverse', '--format=%H%x09%P%x09%ct%x09%an%x09%s',
    checkedSHA(cursor) + '..' + head);
  const rows = data.split('\n').map(line => {
    const [sha, parents, time, author, subject] = line.split('\t');
    return { sha: checkedSHA(sha), parent: parents.split(' ')[0], time: Number(time) * 1000,
      reconciled: author === 'github-actions[bot]' && subject === 'Reconcile Sentinel plugin catalog',
      blob: git('rev-parse', sha + ':repo.json') };
  });
  if (rows[0].parent !== cursor) throw Error('Ledger is not on the first-parent history');
  return rows;
}

// A validated main push checks its own snapshot. The updater checks out its
// parent and may publish a child commit with GITHUB_TOKEN (no push event).
export function approvedBlobs(rows, runs) {
  const approved = new Set();
  const bySHA = new Map(rows.map(row => [row.sha, row]));
  for (const run of runs) {
    if (run.conclusion !== 'success' || run.head_branch !== 'main' ||
        run.head_repository?.full_name !== project || run.repository?.full_name !== project) continue;
    const source = bySHA.get(run.head_sha);
    if (run.path === '.github/workflows/validate.yml' && run.name === 'Validate Catalog' &&
        ['push', 'workflow_dispatch'].includes(run.event)) {
      if (source) approved.add(source.blob);
    }
    if (run.path === '.github/workflows/update-catalog.yml' && run.name === 'Update Sentinel Catalog' &&
        ['schedule', 'workflow_dispatch', 'repository_dispatch'].includes(run.event)) {
      const start = Date.parse(run.run_started_at || run.created_at);
      const end = Date.parse(run.updated_at);
      const writes = rows.filter(r => r.reconciled && r.parent === run.head_sha &&
        r.time >= Math.floor(start / 1000) * 1000 && r.time <= end);
      if (writes.length === 1) approved.add(writes[0].blob);
      else if (source && !rows.some(r => r.time >= start && r.time <= end && r.sha !== source.sha))
        approved.add(source.blob);
    }
  }
  return approved;
}

export function checkState(state) {
  checkedSHA(state.cursor);
  if (state.schema !== 1 || !state.records || typeof state.records !== 'object' || Array.isArray(state.records))
    throw Error('Invalid ledger');
  for (const route of routes) compareVersions(state.baseline[route.id], '0.0.0.0');
  for (const [key, item] of Object.entries(state.records)) {
    const [id, version] = key.split(':');
    if (key !== id + ':' + version || !routes.some(r => r.id === id) ||
        compareVersions(version, state.baseline[id]) <= 0 ||
        !['queued', 'pending', 'sent'].includes(item.status)) throw Error('Invalid record');
    checkedSHA(item.commit);
  }
}

export function enqueue(state, snapshot, commit, later = new Set()) {
  for (const route of routes) {
    const e = stable(snapshot, route);
    if (!e || compareVersions(e.AssemblyVersion, state.baseline[route.id]) <= 0) continue;
    const key = route.id + ':' + e.AssemblyVersion;
    if (Object.hasOwn(state.records, key)) continue;
    if (Object.keys(state.records).some(k => !later.has(state.records[k].commit) && k.startsWith(route.id + ':') &&
      compareVersions(k.split(':')[1], e.AssemblyVersion) > 0)) continue;
    state.records[key] = { commit: checkedSHA(commit), status: 'queued' };
  }
}

export async function scan(state, loadRuns) {
  const rows = history(state.cursor);
  if (!rows.length) return;
  const initial = git('rev-parse', state.cursor + ':repo.json');
  if (rows.every(row => row.blob === initial)) {
    state.cursor = rows.at(-1).sha;
    return;
  }
  const approved = approvedBlobs(rows, await loadRuns(rows[0].time));
  const seen = new Set([initial]);
  const later = new Set(rows.map(row => row.sha));
  let waiting = false;
  for (const row of rows) {
    later.delete(row.sha);
    if (!seen.has(row.blob)) {
      if (approved.has(row.blob)) {
        enqueue(state, catalogAt(row.sha), row.sha, later);
        seen.add(row.blob);
      } else if (row.time > Date.now() - 86400000) {
        // Give overlapping validation jobs time to finish, even if a newer
        // release already passed. Failed snapshots cannot qualify by age.
        waiting = true;
      }
    }
    if (!waiting && seen.has(row.blob)) state.cursor = row.sha;
  }
}
