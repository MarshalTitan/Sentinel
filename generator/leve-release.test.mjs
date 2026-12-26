import test from "node:test";
import assert from "node:assert/strict";
import { rollout, verifyLeveRelease } from "./leve-release.mjs";

test("The six reviewed packages carry their own Leves integration endpoints", () => {
  assert.equal(rollout.size, 6);
  for (const [id, [version, endpoints]] of rollout) {
    const expected = id === "SentinelLeves" ? "SentinelLeves.World.dll" : id + ".dll";
    const verify = strings => verifyLeveRelease(id, version, file =>
      file === expected ? Buffer.from(strings.join("\0"), "utf16le") : undefined);
    assert.equal(verify(endpoints), true);
    for (const missing of endpoints)
      assert.throws(() => verify(endpoints.filter(x => x !== missing)), /missing reviewed IPC/);
    assert.throws(() => verifyLeveRelease(id,version,()=>undefined), /missing reviewed IPC/);
    assert.equal(verifyLeveRelease(id,"99.0.0.0",()=>undefined),false);
  }
});
