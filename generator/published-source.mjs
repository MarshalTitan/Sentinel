import { readFileSync } from 'node:fs';
import { createHash } from 'node:crypto';
import { posix } from 'node:path';
import { isDeepStrictEqual } from 'node:util';
import { publicTag } from './public-git.mjs';
import { validateEntry, verifyEntryAssets } from './catalog.mjs';

export const inventory = JSON.parse(readFileSync(new URL('./source-registry.json', import.meta.url)));
const digest = b => createHash('sha256').update(b).digest('hex');
const validCommit = /^[0-9a-f]{40}$/;
const validHash = /^[0-9a-f]{64}$/;
const versionPattern = /^\d+\.\d+\.\d+\.\d+$/;
const testPath = /(?:tests?|checks?)(?:\.|\/)/i;
const clean = xml => xml.replace(/<!--[\s\S]*?-->/g, '');
const assert = (value, error) => { if (!value) throw Error(error); };

export function checkRegistry(records, rules = inventory) {
  assert(rules.schema === 1 && Object.keys(rules.core).length > 0, 'Missing Core source policy');
  const names = new Set(records.map(r => r.internalName));
  assert(Object.keys(rules.plugins).every(key => names.has(key)), 'Unregistered source policy');
  for (const { internalName: id, owner, repository, branch } of records) {
    const rule = rules.plugins[id];
    assert(owner === 'MarshalTitan' && rule?.repository === repository &&
      rule.branch === (id === 'SentinelRelay' ? 'release-0.5' : branch), 'Missing or mismatched source policy for ' + id);
    assert(validCommit.test(rule.commit) && validHash.test(rule.sha256) &&
      versionPattern.test(rule.version), 'Invalid reviewed release for ' + id);
  }
  for (const [tag, core] of Object.entries(rules.core)) {
    assert(/^v\d+\.\d+\.\d+\.\d+$/.test(tag) && validCommit.test(core.commit), 'Invalid Core source commit');
    assert(Object.keys(core.packages).length >= 2 &&
      Object.entries(core.packages).every(([name, pins]) =>
        /^MarshalTitan\.SentinelCore(?:\.UI|\.Dalamud)?\.[0-9.]+\.nupkg$/.test(name) &&
        validHash.test(pins.sha256) && Buffer.from(pins.sha512, 'base64').length === 64), 'Invalid Core package pins');
  }
}

export function checkVisibility(entry, record) {
  validateEntry(entry, record);
  const name = record.internalName;
  const rule = inventory.plugins[name];
  assert(record.owner === 'MarshalTitan' && rule?.repository === record.repository, 'Unregistered public release owner');
  assert(!entry.IsHide && !entry.IsTestingExclusive && !entry.IsDisabled, 'Plugin is not normally visible');
  const base = 'https://github.com/MarshalTitan/' + rule.repository;
  const url = v => base + '/releases/download/v' + v + '/' + name + '.zip';
  assert(entry.RepoUrl.replace(/\/$/, '') === base && entry.DownloadLinkInstall === url(entry.AssemblyVersion)
    && entry.DownloadLinkTesting === url(entry.TestingAssemblyVersion), 'Use the public v<version> release ZIP');
}

function checkTree({ files, texts }) {
  const names = [...files];
  assert(texts.get('README.md')?.trim(), 'Missing README.md');
  assert(names.some(p => /^\.github\/workflows\/[^/]+\.ya?ml$/.test(p)), 'Missing build workflow');
  assert(names.some(p => testPath.test(p) && /\.(?:cs|py|mjs|ps1)$/.test(p)), 'Missing test source');
  assert(names.some(p => /\.cs$/.test(p) && !testPath.test(p)), 'Missing implementation source');
}

function checkCorePins(tree, project, coreRules) {
  const locks = tree.texts.get(posix.join(posix.dirname(project), 'packages.lock.json'));
  const pins = tree.texts.get('sentinelcore-packages.json');
  if (pins) {
    const { commit, packages } = JSON.parse(pins);
    const core = Object.values(coreRules).find(p => p.commit === commit);
    assert(core && packages.some(p => /^MarshalTitan\.SentinelCore\.UI\./.test(p.file)) &&
      packages.every(p => validHash.test(p.sha256) && core.packages[p.file]?.sha256 === p.sha256),
    'Unknown or mismatched SentinelCore release pins');
  } else {
    // Scheduler restores the reviewed Core UI package through its NuGet lock.
    const dependencies = Object.values(JSON.parse(locks || '{}').dependencies || {});
    assert(dependencies.length > 0 && dependencies.every(tfm => {
      const ui = tfm['MarshalTitan.SentinelCore.UI'];
      return ui && Object.values(coreRules).some(r =>
        r.packages['MarshalTitan.SentinelCore.UI.' + ui.resolved + '.nupkg']?.sha512 === ui.contentHash);
    }), 'Missing matching SentinelCore lock');
  }
}

function editableProject(tree, project) {
  const xml = clean(tree.texts.get(project) ?? '');
  const dir = posix.dirname(project);
  assert(/<Project\b[^>]*\bSdk\s*=/.test(xml), 'Missing SDK project ' + project);
  assert([...tree.files].some(path => !posix.relative(dir, path).startsWith('../') && /\.cs$/.test(path) && !testPath.test(path)),
    'Missing project sources for ' + project);
  for (const [, reference] of xml.matchAll(/<ProjectReference\s+[^>]*?Include=["']([^"']+)["']/g)) {
    const path = posix.join(dir, reference.replaceAll('\\', '/'));
    const linked = [...tree.submodules].some(module => path.startsWith(module + '/') && tree.files.has('.gitmodules'));
    assert(tree.files.has(path) || linked, 'Missing project reference in ' + project);
  }
  return xml;
}

export function checkEditableSource(name, version, tree, rules = inventory) {
  checkTree(tree);
  const projects = [...tree.files].filter(path => posix.basename(path) === name + '.csproj');
  assert(projects.length === 1, 'Expected one editable project for ' + name);
  const project = projects[0];
  const xml = editableProject(tree, project);
  let definitions = xml;
  for (let dir = posix.dirname(project); ; dir = posix.dirname(dir)) {
    const props = tree.texts.get(posix.join(dir, 'Directory.Build.props'));
    if (props) { definitions += clean(props); break; }
    if (dir === '.') break;
  }
  const versions = [...definitions.matchAll(/<Version>\s*([^<]*?)\s*<\/Version>/g)];
  assert(versions.length > 0 && versions.every(m => m[1] === version), 'Tag and project version disagree');
  checkCorePins(tree, project, rules.core);
  if (name === 'SentinelLeves') {
    const extension = [...tree.files].find(path => posix.basename(path) === 'SentinelLeves.World.csproj');
    assert(extension, 'Missing worldwide Leves project');
    editableProject(tree, extension);
  }
  return project;
}

// The two original packaging tags predate public source retention. Exceptions
// depend on the exact old tag, source SHA and release bytes, never the latest tag.
const historical = new Set([
  'SentinelLeves@0.2.0.0:3c188bfeaed0353cdac055dd61f1a01e64feb438:56cf63d15225bde7ed96f96c6721e6bdd96e640b3d97e1c691445717c1274990',
  'SentinelScheduler@0.1.2.1:fde68d2bd35794821544fc0f012231d376690fb7:3429f60099be767d3b51787a856d337cf1daf21c25f847f42ffe55ac8da49c2a',
]);

export function checkBuild(name, version, tree, sha256, read, rules = inventory) {
  const rule = rules.plugins[name];
  assert(rule && validCommit.test(tree.commit) && validHash.test(sha256), 'Missing release identity');
  const pinned = version === rule.version;
  if (pinned) {
    assert(tree.commit === rule.commit, 'Reviewed release tag moved');
    assert(sha256 === rule.sha256, 'Reviewed release ZIP changed');
  }
  const row = { name, version, repository: rule.repository, tag: 'v' + version, commit: tree.commit, sha256 };
  if (historical.has(name + '@' + version + ':' + tree.commit + ':' + sha256))
    return { ...row, evidence: 'legacy packaging only' };
  const project = checkEditableSource(name, version, tree, rules);
  const stamp = read('SOURCE_COMMIT.txt');
  if (stamp) assert(stamp.toString('utf8').replace(/^\uFEFF/, '').trim() === tree.commit, 'Source stamp and release tag disagree');
  if (!stamp && !pinned)
    assert(read(name + '.dll')?.includes(tree.commit), 'Release needs SOURCE_COMMIT.txt or the full commit in the plugin DLL');
  if (name === 'SentinelLeves')
    assert(read('SentinelLeves.World.dll')?.length, 'Missing worldwide Leves assembly');
  return { ...row, project, evidence: stamp ? 'source stamp' : pinned ? 'reviewed digest' : 'assembly revision' };
}

export async function checkCandidate(entry, record, current = [], audit = () => {}) {
  checkVisibility(entry, record);
  const unchanged = current.some(previous => isDeepStrictEqual(previous, entry));
  // Revalidate ZIPs on each hourly reconciliation. A new or changed candidate
  // must also pass source review before it can replace the last known release.
  await verifyEntryAssets(entry, globalThis.fetch, unchanged ? undefined : async ({ version }, zip, read) => {
    const tree = await publicTag(record.repository, version);
    const row = checkBuild(entry.InternalName, version, tree, digest(zip), read);
    if (!row.project) console.warn('::warning::Historical packaging-only tag for ' + row.name + ' ' + version);
    audit(row);
  });
}

export async function verifyCore(tag, { commit, packages }) {
  const tree = await publicTag('SentinelCore', tag.slice(1));
  assert(tree.commit === commit, 'Core release tag moved');
  checkTree(tree);
  const props = clean(tree.texts.get('Directory.Build.props') ?? '');
  assert(props.includes('<SentinelCoreVersion>' + tag.slice(1) + '</SentinelCoreVersion>'), 'Wrong Core version');
  for (const id of ['SentinelCore', 'SentinelCore.UI', 'SentinelCore.Dalamud'])
    editableProject(tree, 'src/' + id + '/' + id + '.csproj');
  for (const [file, pins] of Object.entries(packages)) {
    const url = 'https://github.com/MarshalTitan/SentinelCore/releases/download/' + tag + '/' + file;
    const response = await fetch(url, { signal: AbortSignal.timeout(60000) });
    assert(response.ok, 'Missing public Core asset ' + file);
    const bytes = Buffer.from(await response.arrayBuffer());
    assert(digest(bytes) === pins.sha256 && createHash('sha512').update(bytes).digest('base64') === pins.sha512,
      'Core package hash mismatch for ' + file);
  }
  return { name: 'SentinelCore', tag, commit, packages: Object.keys(packages) };
}
