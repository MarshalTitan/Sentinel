import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import { publicTag } from './public-git.mjs';
import { checkBuild, checkEditableSource, checkRegistry, checkVisibility, inventory } from './published-source.mjs';
import { generateCatalog } from './catalog.mjs';

const json = path => JSON.parse(readFileSync(new URL(path, import.meta.url)));
const registry = json('./plugins.json');
const catalog = json('../repo.json');
const name = 'SentinelHub', version = '4.3.2.1', commit = 'a'.repeat(40), sha = 'a'.repeat(64);
const prog = '<Project Sdk="Microsoft.NET.Sdk"><Version>' + version + '</Version></Project>';
const firstCore = Object.values(inventory.core)[0];
const corePins = { commit: firstCore.commit,
  packages: Object.entries(firstCore.packages).map(([file, { sha256 }]) => ({ file, sha256 })) };
function fixture(id = name) {
  const texts = new Map([
    [id + '.csproj', prog], ['Plugin.cs', 'public class Plugin {}'], ['README.md', 'Installation'],
    ['tests/Program.cs', 'Run();'], ['.github/workflows/build.yml', 'on: push'],
    ['sentinelcore-packages.json', JSON.stringify(corePins)],
  ]);
  return { commit, files: new Set(texts.keys()), texts, submodules: new Set() };
}
const stamp = file => file === 'SOURCE_COMMIT.txt' ? Buffer.from(commit + '\n') : null;

test('each catalog record has one reviewed public policy and a visible stable install', () => {
  checkRegistry(registry);
  for (const r of registry) checkVisibility(catalog.find(e => e.InternalName === r.internalName), r);
  assert.equal(inventory.plugins.SentinelTrain.repository, 'SentinelTrain-Releases');
  assert.equal(inventory.plugins.SentinelRelay.branch, 'release-0.5');
  assert.equal(inventory.plugins.SentinelScheduler.branch, 'scheduler-releases');
  assert.throws(() => checkRegistry([...registry, { owner: 'MarshalTitan', internalName: 'Extra', repository: 'Extra' }]));
});

test('hidden, credentials-bearing and wrong-repository releases fail', () => {
  const entry = catalog[0], record = registry.find(r => r.internalName === entry.InternalName);
  for (const changes of [
    { IsHide: true }, { IsTestingExclusive: true },
    { DownloadLinkTesting: entry.DownloadLinkTesting.replace('https://', 'https://example@') },
    { RepoUrl: 'https://github.com/MarshalTitan/Elsewhere' },
  ]) assert.throws(() => checkVisibility({ ...entry, ...changes }, record));
});

test('public Git queries accept no extra directives or foreign URL', async () => {
  for (const wrong of ['-c', 'file:///tmp', 'Owner/Repo', 'a.b'])
    await assert.rejects(publicTag(wrong, version), /Invalid public/);
  await assert.rejects(publicTag('Sentinel', 'main'), /Invalid public/);
});

test('a reviewed version rejects changed bytes and a moved tag independently', () => {
  const rule = inventory.plugins[name];
  assert.throws(() => checkBuild(name, rule.version, fixture(), rule.sha256, stamp), /tag moved/);
  assert.throws(() => checkBuild(name, rule.version, { commit: rule.commit }, sha, stamp), /ZIP changed/);
});

test('reject packaging-only tags, including the original Leves and Scheduler releases', () => {
  const old = [
    ['SentinelLeves', '0.2.0.0', '3c188bfeaed0353cdac055dd61f1a01e64feb438', '56cf63d15225bde7ed96f96c6721e6bdd96e640b3d97e1c691445717c1274990'],
    ['SentinelScheduler', '0.1.2.1', 'fde68d2bd35794821544fc0f012231d376690fb7', '3429f60099be767d3b51787a856d337cf1daf21c25f847f42ffe55ac8da49c2a'],
  ];
  for (const [id, v, original, zipHash] of old) {
    const tree = { commit: original, files: new Set(), texts: new Map() };
    assert.throws(() => checkBuild(id, v, tree, zipHash, () => null), /README/);
    assert.throws(() => checkBuild(id, version, tree, zipHash, stamp));
    assert.throws(() => checkBuild(id, v, tree, sha, stamp));
    assert.throws(() => checkBuild(id, v, { ...tree, commit }, zipHash, stamp));
  }
});

test('a tag with matching revision and sources passes, a mismatched stamp always fails', () => {
  assert.equal(checkBuild(name, version, fixture(), sha, stamp).evidence, 'source stamp');
  assert.equal(checkBuild(name, version, fixture(), sha,
    file => file.endsWith('.dll') ? Buffer.from('version+' + commit) : null).evidence, 'assembly revision');
  assert.throws(() => checkBuild(name, version, fixture(), sha, () => null), /full commit/);
  assert.throws(() => checkBuild(name, version, fixture(), sha, () => Buffer.from(commit + 'x')), /stamp/);
});

test('project version, editable implementation, tests, documentation and automation are required', () => {
  const tree = fixture();
  assert.throws(() => checkEditableSource(name, '7.0.0.0', tree), /version/);
  for (const path of tree.files) {
    const broken = fixture();
    broken.files.delete(path);
    broken.texts.delete(path);
    assert.throws(() => checkEditableSource(name, version, broken), undefined, path);
  }
});

test('a dangling project reference or stale Core package digest cannot pass', () => {
  const tree = fixture();
  tree.texts.set(name + '.csproj', prog.replace('</Project>', '<ProjectReference Include="missing.csproj" /></Project>'));
  assert.throws(() => checkEditableSource(name, version, tree), /reference/);
  tree.texts.set(name + '.csproj', prog);
  tree.texts.set('sentinelcore-packages.json', JSON.stringify(corePins).replace(corePins.packages[0].sha256, sha));
  assert.throws(() => checkEditableSource(name, version, tree), /pins/);
});

test('Scheduler can use a pinned NuGet lock, an untrusted lock fails', () => {
  const tree = fixture('SentinelScheduler');
  tree.texts.delete('sentinelcore-packages.json');
  const key = Object.keys(firstCore.packages).find(k => k.includes('.UI.'));
  const ui = { resolved: key.slice('MarshalTitan.SentinelCore.UI.'.length, -6), contentHash: firstCore.packages[key].sha512 };
  const update = () => tree.texts.set('packages.lock.json', JSON.stringify({ dependencies: { net10: { 'MarshalTitan.SentinelCore.UI': ui } } }));
  update();
  checkEditableSource('SentinelScheduler', version, tree);
  ui.contentHash = 'wrong';
  update();
  assert.throws(() => checkEditableSource('SentinelScheduler', version, tree), /lock/);
});

test('Leves requires the extension project, extension sources and bundled extension', () => {
  const tree = fixture('SentinelLeves');
  const review = read => checkBuild('SentinelLeves', version, tree, sha, read);
  assert.throws(() => review(stamp), /worldwide/);
  const add = (path, text) => { tree.files.add(path); tree.texts.set(path, text); };
  add('World/SentinelLeves.World.csproj', prog);
  assert.throws(() => review(stamp), /project sources/);
  add('World/World.cs', 'class World {}');
  assert.throws(() => review(stamp), /assembly/);
  assert.equal(review(file => stamp(file) ?? Buffer.from('World')).project, 'SentinelLeves.csproj');
});

test('failed source checks retain the last-known-good entry and produce a warning', async () => {
  const previous = catalog.find(entry => entry.InternalName === name);
  const candidate = JSON.parse(JSON.stringify(previous).replaceAll(previous.AssemblyVersion, version));
  const result = await generateCatalog({
    registry: registry.filter(r => r.internalName === name), currentCatalog: [previous],
    fetchManifest: async () => [candidate],
    validateRemoteEntry: next => checkBuild(name, next.AssemblyVersion, fixture(), sha, () => null),
  });
  assert.deepEqual(result.catalog, [previous]);
  assert.match(result.warnings[0], /full commit/);
});

test('reviewed builds requiring revision evidence cannot use digest alone', () => {
  const rules = structuredClone(inventory);
  Object.assign(rules.plugins[name], { version, commit, sha256: sha });
  assert.throws(() => checkBuild(name, version, fixture(), sha, () => null, rules), /full commit/);
  assert.equal(checkBuild(name, version, fixture(), sha, stamp, rules).evidence, 'source stamp');
});

test('Prism source keeps the reviewed original icon alongside the installer PNG', () => {
  const tree = fixture('SentinelPrism');
  tree.files.add('assets/icon.png');
  const check = () => checkEditableSource('SentinelPrism', version, tree);
  assert.throws(check, /editable shield/);
  tree.texts.set('assets/icon.svg', '<svg/>');
  assert.throws(check, /editable shield/);
});
