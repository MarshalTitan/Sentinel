import { readFileSync } from 'node:fs';

// Exact reviewed resource from SentinelCore. The release check compares the
// contents to Hub's actual distributed assembly, including on Windows.
const source = readFileSync(new URL('./hub-registrations.json', import.meta.url), 'utf8').replaceAll('\r\n', '\n');
export const directory = JSON.parse(source);
const bridges = new Set(['SRankSentinel','SentinelHUD','ClassySentinel','SentinelProfiles',
  'SentinelRelay','SentinelTrain','SentinelLeves','SentinelScheduler']);
const earlyHosts = new Set(['SentinelRewind','SentinelSpoils','SentinelReset','SentinelFarms']);

export function validateHub(registry, rows = directory) {
  const names = new Set(), commands = new Set();
  for (const r of rows) {
    const id = r.Id;
    if (!/^[A-Za-z][A-Za-z0-9]+$/.test(id) || names.has(id.toLowerCase()) ||
        !/^\/[a-z0-9]+( config)?$/.test(r.Command) || commands.has(r.Command))
      throw new Error('Invalid or duplicate Hub identity or command for ' + id);
    if (![r.Name,r.Icon,r.Description,r.ShortTitle].every(v => typeof v === 'string' && v.trim().length) ||
        !Array.isArray(r.Integrations) || !r.Integrations.every(x=>typeof x === 'string' && x.trim().length))
      throw new Error('Incomplete Hub card metadata for ' + id);
    if (id === 'SentinelHub' ? r.Adapter !== 'Hub' :
        r.Adapter !== 'Summary' && !(bridges.has(id) && r.Adapter === 'Bridge'))
      throw new Error('New plugins require the shared Hub host for ' + id);
    names.add(id.toLowerCase());
    commands.add(r.Command);
  }
  for (const r of registry)
    if (!rows.some(x=>x.Id===r.internalName))
      throw new Error('Missing Hub registration for ' + r.internalName);
}

export function verifyHubPackage(entry, manifest, dll, core) {
  const id = entry.InternalName;
  const row = directory.find(x => x.Id === id);
  if (!row || !Buffer.isBuffer(core) || !Buffer.isBuffer(dll))
    throw new Error(id + ' requires a reviewed registration and bundled Core');
  if (entry.SupportsProfiles === false || manifest.SupportsProfiles === false)
    throw new Error(id + ' has disabled Profiles');
  if (id === 'SentinelHub') {
    if (!core.includes(source) && !core.includes(source.replaceAll('\n','\r\n')))
      throw new Error('Hub package has a different SentinelCore directory');
  } else if (row.Adapter === 'Summary') {
    // These assembly markers supplement the native dispatch and child host tests.
    if (!dll.includes('SentinelHost') || !dll.includes(Buffer.from(row.Command,'utf16le')))
      throw new Error(id + ' lacks the shared Hub host or its approved command');
    if (!earlyHosts.has(id) && (entry.SupportsProfiles !== true ||
        !core.includes(JSON.stringify(id)) || !core.includes(JSON.stringify(row.Command))))
      throw new Error(id + ' requires Profiles and a Core build containing its Hub identity');
  }
}
