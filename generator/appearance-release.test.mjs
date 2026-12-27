import assert from 'node:assert/strict';
import { test } from 'node:test';
import { readFileSync } from 'node:fs';
import { verifyAppearanceRelease } from './appearance-release.mjs';
const versions = JSON.parse(readFileSync(new URL('./appearance-release.json',import.meta.url)));
const registry = JSON.parse(readFileSync(new URL('./plugins.json',import.meta.url)));
const label = s => Buffer.from(s, 'utf16le');
const ui = Buffer.concat([Buffer.from('get_CompactNavigation get_BackgroundOpacity get_InterfaceScale get_AbsoluteText LookField Delivery MtrDependency'),
  label('Copy Puni.sh repository'), label('https://love.puni.sh/ment.json')]);
const app = Buffer.concat([Buffer.from('SyncEditor'),label('work-vendors counter-sync prism-diagnostics')]);
const read = path => path==='SentinelCore.UI.dll' ? ui : app;
test('Every reviewed appearance update needs the shared renderer and the current MTR actions', () => {
  for(const [id,version] of Object.entries(versions)) {
    assert.ok(registry.some(x=>x.internalName===id));
    assert.equal(verifyAppearanceRelease(id,version,read),true);
    assert.throws(()=>verifyAppearanceRelease(id,version,p=>p===id+'.dll'?label('Copy MTR source'):read(p)));
    assert.throws(()=>verifyAppearanceRelease(id,version,p=>p==='SentinelCore.UI.dll'?undefined:read(p)));
    assert.equal(verifyAppearanceRelease(id,'99.0.0.0',read),false);
  }
});
test('Hub and Leves require the reviewed views in the shipped DLLs', () => {
  assert.throws(()=>verifyAppearanceRelease('SentinelHub',versions.SentinelHub,p=>p==='SentinelHub.dll'?ui:read(p)));
  assert.throws(()=>verifyAppearanceRelease('SentinelLeves',versions.SentinelLeves,p=>p.endsWith('World.dll')?undefined:read(p)));
});
