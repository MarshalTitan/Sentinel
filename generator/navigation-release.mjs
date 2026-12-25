// Verify the package contents for the native navigation rollout. Subsequent
// independent releases still pass the general source, digest and Hub checks.
export const migration = {
  SRankSentinel:['0.8.4.0','MtrNavigation'],
  SentinelTrain:['0.1.1.0','MtrNavigation'],
  SentinelLeves:['0.2.2.0','MtrNavigation'],
  SentinelWorkshop:['0.2.1.0','MtrNavigation'],
  SentinelAzure:['0.2.1.0','MtrNavigation'],
  SentinelAtlas:['0.1.2.0','MtrNavigation'],
  SentinelExchange:['0.2.0.2','MtrLease'],
  SentinelScheduler:['0.1.3.0','MtrLease'],
  SentinelHub:['0.20.0.0','MtrNavigation'],
  SentinelRewind:['0.5.0.0','MtrEvent'],
};

export function verifyNavigationRelease(id, version, read) {
  if (!Object.hasOwn(migration,id) || version !== migration[id][0]) return false;
  const app = read(id + '.dll'), core = read('SentinelCore.dll'), ui = read('SentinelCore.UI.dll');
  const has = (bytes,symbol) => Buffer.isBuffer(bytes) && bytes.includes(symbol);
  const native = field => has(ui,Buffer.from('MappingTheRealm.' + field,'utf16le'));
  if (!has(app,migration[id][1]) || !has(core,'MtrLease') || !has(core,'MtrStatus') ||
      !has(ui,'MtrNavigation') || !native('CalculatePath') || !native('IsPathingForCaller') ||
      !native('StopAsync') || has(ui,Buffer.from('vnavmesh.','utf16le')))
    throw Error(id+' is missing its reviewed native navigation integration');
  return true;
}
