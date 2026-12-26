// Only the reviewed six versions participate. Subsequent independent releases
// still undergo the normal package, manifest, source and Hub validation.
const live = "Sentinel.SentinelLeves.Live.v1";
const queue = "Sentinel.SentinelLeves.Queue.v1";
const preview = "Sentinel.SentinelLeves.Achievement.v1";
const progress = "Sentinel.SentinelGoals.LeveProgress.v1";
const batch = "Sentinel.SentinelWorkshop.LeveBatch.v1";
const production = "Sentinel.SentinelWorkshop.Production.v1";
export const rollout = new Map([
  ["SentinelLeves", ["0.3.0.0", [live, queue, preview, progress, batch, "Sentinel.SentinelLeves.DrawHub.v1",
    "Sentinel.SentinelWorkshop.Reserved.v1", "Sentinel.SentinelInventory.QualityStock.v1"]]],
  ["SentinelHub", ["0.21.0.0", [live, queue, production]]],
  ["SentinelScheduler", ["0.1.4.0", [live]]],
  ["SentinelRewind", ["0.6.0.0", [live, production]]],
  ["SentinelGoals", ["0.2.4.0", [progress, preview]]],
  ["SentinelWorkshop", ["0.3.0.1", [batch, "Sentinel.SentinelWorkshop.DrawHub.v1",
    "Sentinel.SentinelInventory.QualityStock.v1"]]],
]);

// Presence of .NET string literals verifies packaging, not IPC execution.
export function verifyLeveRelease(id, version, read) {
  const rule = rollout.get(id);
  if (!rule || version !== rule[0]) return false;
  const moduleName = id === "SentinelLeves" ? "SentinelLeves.World.dll" : id + ".dll";
  const dll = read(moduleName);
  for (const endpoint of rule[1]) {
    if (!Buffer.isBuffer(dll) || !dll.includes(Buffer.from(endpoint, "utf16le")))
      throw Error(moduleName + " missing reviewed IPC endpoint " + endpoint);
  }
  return true;
}
