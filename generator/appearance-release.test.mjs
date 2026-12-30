import assert from 'node:assert/strict';
import { test } from 'node:test';
import { readFileSync } from 'node:fs';
import { verifyAppearanceRelease } from './appearance-release.mjs';
const versions = JSON.parse(readFileSync(new URL('./appearance-release.json',import.meta.url)));
const registry = JSON.parse(readFileSync(new URL('./plugins.json',import.meta.url)));
const label = s => Buffer.from(s, 'utf16le');
const ui = Buffer.concat([Buffer.from('get_CompactNavigation get_BackgroundOpacity get_InterfaceScale get_AbsoluteText LookField Delivery MtrDependency'),
  Buffer.from('HudStudio HudDecision HudLook ReportHud ReportPrism'), label('.HudStudio.v1'),
  label('Copy Puni.sh repository'), label('https://love.puni.sh/ment.json')]);
const app = Buffer.concat([Buffer.from('SyncEditor HudStudio PlayerGaugeFallback FinishVitals ChatCell PanelLabels'), label('Text contrast risks'),label('work-vendors counter-sync prism-diagnostics'),
  label('Sentinel.ClassySentinel.SwapAppearance.v1 ReadableText StrongText contrast Automatic text contrast')]);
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

test('All four studio hosts must ship compatible Core and reference the editor contract', () => {
  for (const id of ['SentinelPrism','SentinelHUD','SentinelHub','SentinelProfiles']) {
    for (const [path, body] of [
      [id+'.dll', Buffer.from('unwired')],
      [id+'.dll', Buffer.concat([app,label('Reserved for Sentinel HUD')])],
      ['SentinelCore.UI.dll', Buffer.from(ui.toString('latin1').replace('HudDecision','old'), 'latin1')]
    ]) assert.throws(() => verifyAppearanceRelease(id,versions[id],p => p===path ? body : read(p)), /studio contract/);
  }
});

test('The published plugins share Class Swap and contrast contracts', () => {
  for (const [ids,token] of [
    [['ClassySentinel','SentinelHub'],'Sentinel.ClassySentinel.SwapAppearance.v1'],
    [['SentinelHub','SentinelProfiles'],'ReadableText'],
    [['SentinelHub','SentinelProfiles'],'StrongText'],
    [['SentinelPrism'],'Automatic text contrast']
  ]) {
    const missing = Buffer.from(app);
    const offset = missing.indexOf(label(token));
    assert.ok(offset >= 0);
    missing[offset] = 0;
    for (const id of ids)
      assert.throws(() => verifyAppearanceRelease(id,versions[id],p => p===id+'.dll' ? missing : read(p)), /Class Swap|contrast/);
  }
});

test('The player gauge fallback, chat artwork and contrast report ship in their owners', () => {
  for (const [id,token] of [
    ['SentinelHUD',Buffer.from('PlayerGaugeFallback')],
    ['SentinelHUD',Buffer.from('FinishVitals')],
    ['SentinelPrism',Buffer.from('ChatCell')],
    ['SentinelPrism',Buffer.from('PanelLabels')],
    ['SentinelHub',label('Text contrast risks')]
  ]) {
    const missing = Buffer.from(app);
    const offset = missing.indexOf(token);
    assert.ok(offset >= 0);
    missing[offset] = 0;
    assert.throws(() => verifyAppearanceRelease(id,versions[id],p => p===id+'.dll' ? missing : read(p)), /requires/);
  }
});
