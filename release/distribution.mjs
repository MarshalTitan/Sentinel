import { isDeepStrictEqual } from 'node:util';
export const owners = Object.freeze({
  SRankSentinel: 'MarshalTitan/SRankSentinel',
  SentinelHUD: 'MarshalTitan/SentinelHUD',
  ClassySentinel: 'MarshalTitan/ClassySentinel', SentinelProfiles: 'MarshalTitan/SentinelProfiles',
  SentinelRelay: 'MarshalTitan/SentinelRelay', SentinelHub: 'MarshalTitan/SentinelHub',
  SentinelTrain: 'MarshalTitan/SentinelTrain-Releases',
  SentinelRewind: 'MarshalTitan/SentinelRewind',
  SentinelDuo: 'MarshalTitan/SentinelDuo',
  SentinelGoals: 'MarshalTitan/SentinelGoals',
  SentinelInventory: 'MarshalTitan/SentinelInventory',
  SentinelSpoils: 'MarshalTitan/SentinelSpoils',
  SentinelFarms: 'MarshalTitan/SentinelFarms',
  SentinelReset: 'MarshalTitan/SentinelReset',
  SentinelRoster: 'MarshalTitan/SentinelRoster',
  SentinelWorkshop: 'MarshalTitan/SentinelWorkshop',
  SentinelAzure: 'MarshalTitan/SentinelAzure',
  SentinelPrism: 'MarshalTitan/SentinelPrism',
  SentinelExchange: 'MarshalTitan/SentinelExchange',
  SentinelGlamour: 'MarshalTitan/SentinelGlamour',
  SentinelAtlas: 'MarshalTitan/SentinelAtlas',
  SentinelLeves: 'MarshalTitan/SentinelLeves',
});
export function versionParts(version) {
  if (!/^\d+\.\d+\.\d+\.\d+$/.test(version)) throw new Error('Expected four-part numeric version');
  return version.split('.').map(BigInt);
}
export function compareVersions(a, b) {
  const aa = versionParts(a), bb = versionParts(b);
  for (let i = 0; i < 4; i++) if (aa[i] !== bb[i]) return aa[i] > bb[i] ? 1 : -1;
  return 0;
}
export function contract(repository, name, version, tag) {
  if (owners[name] !== repository) throw new Error('Unapproved repository/InternalName ownership');
  versionParts(version);
  const expectedTag = 'v' + version;
  if (tag !== expectedTag) throw new Error('Release tag does not match version/identity');
  return { repository, name, version, tag,
    asset: 'https://github.com/' + repository + '/releases/download/' + tag + '/' + name + '.zip' };
}
export function entry(catalog, name) {
  if (!Array.isArray(catalog)) throw new Error('Manifest must be an array');
  const matches = catalog.filter(x => x?.InternalName === name);
  if (matches.length !== 1) throw new Error('Expected exactly one ' + name + ' entry');
  return matches[0];
}
export function desiredEntry(source, c) {
  const result = structuredClone(entry(source, c.name));
  result.AssemblyVersion = c.version;
  result.TestingAssemblyVersion = c.version;
  for (const key of ['DownloadLinkInstall', 'DownloadLinkUpdate', 'DownloadLinkTesting']) result[key] = c.asset;
  return result;
}
function metadata(value) {
  const result = structuredClone(value);
  for (const key of ['AssemblyVersion', 'TestingAssemblyVersion', 'LastUpdate',
    'DownloadLinkInstall', 'DownloadLinkUpdate', 'DownloadLinkTesting']) delete result[key];
  return result;
}
export function promote(current, source, c, timestamp) {
  const existing = entry(current, c.name), desired = desiredEntry(source, c);
  if (compareVersions(existing.AssemblyVersion, c.version) > 0 ||
      (existing.TestingAssemblyVersion && compareVersions(existing.TestingAssemblyVersion, c.version) > 0))
    throw new Error('Refusing to downgrade a newer child release');
  if (!isDeepStrictEqual(metadata(existing), metadata(desired)))
    throw new Error('Child metadata changed since checkout; reconcile source before retrying');
  desired.LastUpdate = existing.LastUpdate;
  if (isDeepStrictEqual(existing, desired)) return { changed: false, catalog: current, expected: existing };
  desired.LastUpdate = timestamp;
  return { changed: true, catalog: current.map(x => x.InternalName === c.name ? desired : x), expected: desired };
}
export function verify(catalog, expected) {
  return isDeepStrictEqual(entry(catalog, expected.InternalName), expected);
}
export async function publishChild({ read, write, source, c, now = () => Math.floor(Date.now() / 1000) }) {
  for (let attempt = 0; attempt < 5; attempt++) {
    const snapshot = await read();
    const next = promote(snapshot.catalog, source, c, now());
    if (!next.changed) return next.expected;
    try { await write(snapshot.sha, next.catalog); return next.expected; }
    catch (error) { if (![409, 422].includes(error.status) || attempt === 4) throw error; }
  }
}
export async function notifyOptional(token, send, warn) {
  if (!token) { warn('Optional notification token absent; waiting for scheduled reconciliation.'); return; }
  try { await send(token); }
  catch { warn('Optional notification failed; waiting for scheduled reconciliation.'); }
}
export async function waitForCatalog({ read, expected, timeoutMs, intervalMs = 60000,
  now = Date.now, sleep = ms => new Promise(resolve => setTimeout(resolve, ms)), log = () => {} }) {
  if (!Number.isFinite(timeoutMs) || timeoutMs < 0) throw new Error('Invalid verification timeout');
  const deadline = now() + timeoutMs;
  let attempts = 0;
  do {
    attempts++;
    try { if (verify(await read(), expected)) return attempts; } catch { /* retry public propagation/network errors */ }
    if (now() >= deadline) break;
    log('Waiting for exact public catalog entry (attempt ' + attempts + ').');
    await sleep(Math.min(intervalMs, Math.max(0, deadline - now())));
  } while (now() <= deadline);
  throw new Error('Public catalog did not match the authoritative child entry before the deadline');
}

export function registeredOwners(registry) {
  return registry.map(record => {
    const repository = record.owner + '/' + record.repository;
    // Scheduler's public manifest is read-only for the child publisher.
    if (record.internalName === 'SentinelScheduler' && repository === 'MarshalTitan/Sentinel' &&
        record.branch === 'scheduler-releases') return [record.internalName, repository];
    if (owners[record.internalName] !== repository) throw new Error('Unapproved registered ownership');
    return [record.internalName, repository];
  });
}

export function publishedOwners(registry, published) {
  const registered = registeredOwners(registry);
  if (!Array.isArray(published) || !published.length) throw new Error('Public catalog must be nonempty');
  const ids = published.map(p => p.InternalName);
  if (new Set(ids).size !== ids.length) throw new Error('Duplicate public identity');
  for (const id of ids) if (!registered.some(([name]) => name === id)) throw new Error('Unregistered public identity');
  return registered.filter(([name]) => ids.includes(name));
}

export function verificationTargets(registry, candidate, published, isPullRequest = false) {
  const registered = registeredOwners(registry);
  if (new Set(registered.map(([name]) => name)).size !== registered.length)
    throw new Error('Duplicate registered identity');
  const candidateOwners = publishedOwners(registry, candidate);
  if (candidateOwners.length !== registered.length)
    throw new Error('Candidate must contain every registered identity');
  publishedOwners(registry, published);
  return registered.map(([name, repository]) => ({
    name, repository,
    deferred: isPullRequest === true && !isDeepStrictEqual(
      entry(candidate, name), published.find(value => value.InternalName === name)),
  }));
}
export function requireCandidateChild(child, expected) {
  if (!verify(child, expected)) throw new Error('Candidate does not match authoritative child');
  return expected;
}
