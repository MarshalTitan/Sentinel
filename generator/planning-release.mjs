import { createHash } from 'node:crypto';
import { readFileSync } from 'node:fs';

// Bind each verified planning build to its published bytes. Later independent
// versions still go through the standard manifest, icon and Hub checks.
export const rollout = JSON.parse(readFileSync(new URL('./planning-release.json',import.meta.url)));
export function verifyPlanningRelease(name, version, zip, read) {
  const expected=rollout[name];
  if (!expected || expected.version!==version) return false;
  const digest=createHash('sha256').update(zip).digest('hex');
  if (zip.length!==expected.bytes || digest!==expected.sha256)
    throw new Error(name+' release ZIP differs from the recorded '+version+' package');
  if (expected.planning) {
    const app=read(name+'.dll');
    const core=read('SentinelCore.dll');
    const ui=read('SentinelCore.UI.dll');
    const has=(dll,symbol)=>Buffer.isBuffer(dll) && dll.includes(symbol);
    if (!has(app,'PlanningPort') || !has(core,'ActivityOffer') || !has(core,'PreferencePart')
      || !has(ui,'PlanningPort') || !has(ui,'ItemInspector') || !has(ui,'Accessibility'))
      throw new Error(name+' is missing a planning integration or shared UI assembly');
  }
  return true;
}
