import assert from "node:assert/strict";
import test from "node:test";
import { readFileSync } from "node:fs";
import { createHash } from "node:crypto";
import { verifyShield } from "./catalog.mjs";

const json = path => JSON.parse(readFileSync(new URL(path, import.meta.url), "utf8"));
const rules = json("./obsidian-icons.json");
test("Each published child uses its own registered installer icon", () => {
  const entries = json("../repo.json");
  const registered = json("./plugins.json");
  for (const child of registered) {
    const name = child.internalName;
    const rule = rules[name];
    assert.ok(rule, name);
    assert.equal(rule.url, entries.find(e => e.InternalName === name)?.IconUrl);
    assert.ok(rule.url.startsWith(`https://raw.githubusercontent.com/${child.owner}/${child.repository}/${child.branch}/`));
    assert.match(rule.archivePath, /^[\w/-]+\.png$/);
    assert.match(rule.sha256, /^[a-f0-9]{64}$/);
    assert.match(rule.svgSha256, /^[a-f0-9]{64}$/);
  }
  for (const field of ["url", "sha256", "svgSha256"]) {
    const all = Object.values(rules).map(row => row[field]);
    assert.equal(new Set(all).size, all.length);
  }
});

test("Icon checks reject a stale copy, a wrong URL and non-RGBA or wrong-size PNG headers", () => {
  const png = Buffer.alloc(33);
  png.write("89504e470d0a1a0a0000000d4948445200000200000002000806", "hex");
  const rule = { url: "https://example.invalid/icon.png", sha256: createHash("sha256").update(png).digest("hex") };
  const entry = { InternalName: "Example", IconUrl: rule.url };
  verifyShield(entry, png, rule);
  assert.throws(() => verifyShield({ ...entry, IconUrl: rule.url + ".old" }, png, rule), /URL/);
  png[32]++;
  assert.throws(() => verifyShield(entry, png, rule), /artwork/);
  png[25] = 2;
  assert.throws(() => verifyShield(entry, png, rule), /RGBA/);
  png[25] = 6;
  png[19]++;
  assert.throws(() => verifyShield(entry, png, rule), /512/);
});
