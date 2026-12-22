import assert from 'node:assert/strict';
import test from 'node:test';
import { readFileSync } from 'node:fs';
import { directory, validateHub, verifyHubPackage } from './hub.mjs';

const registry = JSON.parse(readFileSync(new URL('./plugins.json', import.meta.url)));
test('Every registered release has a selectable Hub entry', () => {
  validateHub(registry);
  assert.throws(() => validateHub([...registry,{internalName:'Missing'}]), /Missing Hub/);
  assert.throws(() => validateHub(registry,[...directory,directory[0]]), /duplicate/);
});
test('Future plugins require a summary host and an unambiguous settings command', () => {
  const row = {...directory[0], Id:'FuturePlugin', Command:'/future', Adapter:'Summary'};
  validateHub(registry,[...directory,row]);
  for (const patch of [{Adapter:'Bridge'},{Command:'/future start'},{Command:directory[0].Command},
       {Description:''},{Icon:''},{ShortTitle:''},{Integrations:null}])
    assert.throws(() => validateHub(registry,[...directory,{...row,...patch}]));
});
test('Reject an outdated Hub or a companion missing its host, Core identity or Profiles support', () => {
  const item={InternalName:'SentinelRoster',SupportsProfiles:true};
  const host=Buffer.concat([Buffer.from('SentinelHost'),Buffer.from('/sroster','utf16le')]);
  const current=readFileSync(new URL('./hub-registrations.json', import.meta.url));
  const old=Buffer.from('old');
  verifyHubPackage(item,{},host,current);
  verifyHubPackage({InternalName:'SentinelHub'},{},host,current);
  assert.throws(()=>verifyHubPackage({InternalName:'SentinelHub'},{},host,old));
  assert.throws(()=>verifyHubPackage(item,{},old,current));
  assert.throws(()=>verifyHubPackage(item,{},host,old));
  assert.throws(()=>verifyHubPackage(item,{SupportsProfiles:false},host,current));
  assert.throws(()=>verifyHubPackage({...item,SupportsProfiles:false},{},host,current));
});

test('Prism integration is discoverable without activating native styling', () => {
  const prism = directory.find(row => row.Id === 'SentinelPrism');
  assert.equal(prism.Adapter, 'Summary');
  assert.equal(prism.Command, '/sprism');
  for (const peer of ['SentinelHub', 'SentinelHUD', 'SentinelProfiles'])
    assert.ok(prism.Integrations.includes(peer), peer);
  const entry = { InternalName: prism.Id, SupportsProfiles: true };
  const host = Buffer.concat([Buffer.from('SentinelHost'), Buffer.from(prism.Command, 'utf16le')]);
  const current = readFileSync(new URL('./hub-registrations.json', import.meta.url));
  verifyHubPackage(entry, {}, host, current);
  assert.throws(() => verifyHubPackage(entry, {}, host, Buffer.from('pre-Prism Core')), /identity/);
  assert.throws(() => verifyHubPackage(entry, {}, Buffer.from('SentinelHost'), current), /approved command/);
  assert.throws(() => verifyHubPackage(entry, { SupportsProfiles: false }, host, current), /Profiles/);
});
