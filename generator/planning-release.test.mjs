import assert from 'node:assert/strict';
import { test } from 'node:test';
import { createHash } from 'node:crypto';
import { directory } from './hub.mjs';
import { rollout, verifyPlanningRelease } from './planning-release.mjs';

test('all planning releases have a reviewed Hub identity and a digest',()=>{
  assert.equal(Object.keys(rollout).length,22);
  for (const [name, data] of Object.entries(rollout)) {
    assert.ok(directory.some(row=>row.Id===name));
    assert.equal(data.planning,name!=='SentinelLeves');
    assert.match(data.version,/^\d+\.\d+\.\d+\.\d+$/);
    assert.ok(Number.isSafeInteger(data.bytes) && data.bytes>3000);
    assert.match(data.sha256,/^[a-f0-9]{64}$/);
  }
});
test('same-version package changes and missing planning services are rejected',()=>{
  const zip=Buffer.from('fixture');
  const version='0.0.0.1';
  const read=()=>Buffer.from('PlanningPort ActivityOffer PreferencePart ItemInspector Accessibility');
  rollout.Fixture={version,bytes:zip.length,sha256:createHash('sha256').update(zip).digest('hex'),planning:true};
  try {
    assert.equal(verifyPlanningRelease('Fixture',version,zip,read),true);
    assert.throws(()=>verifyPlanningRelease('Fixture',version,Buffer.from('changed'),read),/differs/);
    assert.throws(()=>verifyPlanningRelease('Fixture',version,zip,()=>null),/missing/);
    assert.equal(verifyPlanningRelease('Fixture','0.0.0.2',zip,read),false);
  } finally { delete rollout.Fixture; }
});
