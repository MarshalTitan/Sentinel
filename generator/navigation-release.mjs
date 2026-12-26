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

// Pin the dependency card review to the specific UI refresh. Leves separates
// its world panel from the main plugin. Scheduler has no provider card.
export const dependencyCards = {
  SRankSentinel:'0.8.4.1', SentinelHub:'0.20.0.1', SentinelTrain:'0.1.1.1',
  SentinelLeves:'0.2.2.1', SentinelRewind:'0.5.0.1', SentinelAtlas:'0.1.2.1',
  SentinelExchange:'0.2.0.3', SentinelWorkshop:'0.2.1.1', SentinelAzure:'0.2.1.1',
};

export function verifyNavigationRelease(id, version, read) {
  const review = Object.hasOwn(dependencyCards,id) && version === dependencyCards[id];
  if (!Object.hasOwn(migration,id) || (!review && version !== migration[id][0])) return false;
  const app = read(id + '.dll'), core = read('SentinelCore.dll'), ui = read('SentinelCore.UI.dll');
  const has = (bytes,symbol) => Buffer.isBuffer(bytes) && bytes.includes(symbol);
  const native = field => has(ui,Buffer.from('MappingTheRealm.' + field,'utf16le'));
  if (!has(app,migration[id][1]) || !has(core,'MtrLease') || !has(core,'MtrStatus') ||
      !has(ui,'MtrNavigation') || !native('CalculatePath') || !native('IsPathingForCaller') ||
      !native('StopAsync') || has(ui,Buffer.from('vnavmesh.','utf16le')))
    throw Error(id+' is missing its reviewed native navigation integration');
  if (review) {
    const view = id === 'SentinelLeves' ? read('SentinelLeves.World.dll') : app;
    const label = text => Buffer.from(text,'utf16le');
    if (!has(view,'MtrDependency') || !has(ui,'MtrDependency') ||
        !has(ui,label('Copy Puni.sh repository')) || !has(ui,label('Open Settings')) ||
        !has(ui,label('https://love.puni.sh/ment.json')) ||
        [app,view,core,ui].some(bytes => has(bytes,label('Copy MTR source'))))
      throw Error(id+' is missing the reviewed MappingTheRealm dependency UI or contains a retired action');
  }
  return true;
}
