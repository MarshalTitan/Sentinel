import assert from 'node:assert/strict';
import test from 'node:test';
import { directory } from './hub.mjs';
import { dependencyCards, migration, verifyNavigationRelease } from './navigation-release.mjs';

test('Hub lists native consumers, external AutoDuty and no direct legacy movement requirements', () => {
  const integrations = id => directory.find(r=>r.Id===id).Integrations;
  for (const row of directory) assert.ok(!row.Integrations.includes('vnavmesh'));
  for (const id of ['SRankSentinel','SentinelTrain','SentinelLeves','SentinelWorkshop','SentinelAzure','SentinelAtlas'])
    assert.ok(integrations(id).includes('MappingTheRealm'),id);
  for (const id of ['SentinelScheduler','SentinelProfiles','SentinelExchange','SentinelRewind'])
    assert.ok(!integrations(id).includes('MappingTheRealm'),id);
  assert.ok(integrations('SentinelAzure').includes('AutoDuty'));
});

test('Check the migration assembly set, caller-scoped stop and reviewed plugin references', () => {
  const ui = Buffer.concat([Buffer.from('MtrNavigation'),Buffer.from(
    'MappingTheRealm.CalculatePath MappingTheRealm.IsPathingForCaller MappingTheRealm.StopAsync','utf16le')]);
  for (const [id,[version,marker]] of Object.entries(migration)) {
    const files = new Map([['SentinelCore.UI.dll',ui],['SentinelCore.dll',Buffer.from('MtrLease MtrStatus')],
      [id+'.dll',Buffer.from(marker)]]);
    const verify = () => verifyNavigationRelease(id,version,name=>files.get(name));
    assert.equal(verify(),true);
    for (const name of files.keys()) {
      const saved=files.get(name);
      files.set(name,Buffer.from('unrelated'));
      assert.throws(verify,/missing/);
      files.set(name,saved);
    }
    files.set('SentinelCore.UI.dll',Buffer.concat([ui,Buffer.from('vnavmesh.Path.Stop','utf16le')]));
    assert.throws(verify,/missing/);
    assert.equal(verifyNavigationRelease(id,'99.0.0.0',()=>undefined),false);
  }
});

test('Shipped dependency cards use Core settings and the reviewed repository without a source action', () => {
  assert.equal(Object.keys(dependencyCards).length,9);
  const labels = Buffer.from('MappingTheRealm.CalculatePath MappingTheRealm.IsPathingForCaller MappingTheRealm.StopAsync Copy Puni.sh repository Open Settings https://love.puni.sh/ment.json','utf16le');
  for (const [id,version] of Object.entries(dependencyCards)) {
    const view = id === 'SentinelLeves' ? 'SentinelLeves.World.dll' : id+'.dll';
    const files = {
      [id+'.dll']:Buffer.from(migration[id][1]),
      'SentinelCore.dll':Buffer.from('MtrLease MtrStatus'),
      'SentinelCore.UI.dll':Buffer.concat([Buffer.from('MtrNavigation MtrDependency'),labels]),
    };
    const check = () => verifyNavigationRelease(id,version,name=>files[name]);
    assert.throws(check,/dependency UI/);
    files[view] = Buffer.from(migration[id][1]+' MtrDependency');
    assert.equal(check(),true);
    for (const name of Object.keys(files)) {
      const clean = files[name];
      files[name] = Buffer.concat([clean,Buffer.from('Copy MTR source','utf16le')]);
      assert.throws(check,/retired action/);
      files[name] = clean;
    }
  }
});
