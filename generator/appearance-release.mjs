import { readFileSync } from 'node:fs';

const versions = JSON.parse(readFileSync(new URL('./appearance-release.json', import.meta.url)));
const text = value => Buffer.from(value, 'utf16le');

// Scope these additional checks to the coordinated release, so a future plugin
// can change the wire protocol without changing the historical evidence.
export function verifyAppearanceRelease(id, version, read) {
  if (!Object.hasOwn(versions,id) || version !== versions[id]) return false;
  const core = read('SentinelCore.dll');
  const ui = read('SentinelCore.UI.dll');
  const app = read(id + '.dll');
  const parts = [core, ui, app];
  if (id === 'SentinelLeves') parts.push(read('SentinelLeves.World.dll'));
  if (!parts.every(Buffer.isBuffer) ||
      !['get_CompactNavigation', 'get_BackgroundOpacity', 'get_InterfaceScale', 'get_AbsoluteText',
        'LookField','Delivery','MtrDependency'].every(symbol => ui.includes(symbol)) ||
      !ui.includes(text('Copy Puni.sh repository')) ||
      !ui.includes(text('https://love.puni.sh/ment.json')) ||
      parts.some(part => part.includes(text('Copy MTR source'))))
    throw Error(id + ' requires the shared appearance and dependency components');
  const hosts = ['SentinelPrism', 'SentinelHUD', 'SentinelHub', 'SentinelProfiles'];
  if (hosts.includes(id) && (!app.includes('HudStudio') || !ui.includes(text('.HudStudio.v1')) ||
      !['HudStudio', 'HudDecision', 'HudLook', 'ReportHud', 'ReportPrism'].every(key => ui.includes(key)) ||
      parts.some(part => part.includes(text('Reserved for Sentinel HUD')))))
    throw Error(id + ' requires the shared HUD studio contract and editable appearance controls');
  if (id === 'SentinelHub' && (!app.includes('SyncEditor') || !app.includes(text('work-vendors')) ||
        !app.includes(text('counter-sync')) || !app.includes(text('prism-diagnostics'))))
    throw Error('Missing Hub controls');
  if (['ClassySentinel','SentinelHub'].includes(id) && !app.includes(text('Sentinel.ClassySentinel.SwapAppearance.v1')))
    throw Error(id + ' requires the Class Swap editor contract');
  if (['SentinelHub','SentinelProfiles'].includes(id) && !['ReadableText','StrongText'].every(key => app.includes(text(key))))
    throw Error(id + ' requires contrast preference validation');
  if (id === 'SentinelPrism' && (!app.includes(text('contrast')) || !app.includes(text('Automatic text contrast'))))
    throw Error(id + ' requires the embedded contrast editor');
  if (id === 'SentinelHUD' && (!app.includes('PlayerGaugeFallback') || !app.includes('FinishVitals')))
    throw Error(id + ' requires player gauge fallback and visibility diagnostics');
  if (id === 'SentinelPrism' && (!app.includes('ChatCell') || !app.includes('PanelLabels')))
    throw Error(id + ' requires chat controls and panel contrast');
  if (id === 'SentinelHub' && !app.includes(text('Text contrast risks')))
    throw Error(id + ' requires the contrast report selector');
  return true;
}
