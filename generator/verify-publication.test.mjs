import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import test from "node:test";
import { verifyPublishedCatalog } from "./verify-publication.mjs";

const feed = "https://raw.githubusercontent.com/MarshalTitan/Sentinel/main/repo.json";
const expected = JSON.parse(readFileSync(new URL("../repo.json", import.meta.url), "utf8"));
const stale = structuredClone(expected);
stale[0].Description += " (older description)";

function fixture(respond) {
  let elapsed = 0;
  const requests = [];
  const options = {
    now: () => elapsed,
    sleep: async ms => { elapsed += ms; },
    request: async (url, init) => {
      requests.push([url.href, init]);
      return respond(requests.length);
    },
  };
  return { requests, options, elapsed: options.now };
}

test("public verification waits through a five-minute stale cache and uses fresh anonymous GETs", async () => {
  const f = fixture(n => Response.json(n <= 20 ? stale : expected));
  await verifyPublishedCatalog(feed, "candidate", expected, f.options);
  assert.equal(f.elapsed(), 300_000);
  assert.equal(f.requests.length, 21);
  f.requests.forEach(([url, init], i) => {
    assert.equal(url, feed + "?catalog=candidate&attempt=" + (i + 1));
    assert.deepEqual(init.headers, { "User-Agent": "SentinelCatalogGenerator/1.0" });
    assert.equal(init.method ?? "GET", "GET");
  });
});

test("persistent valid but different public data fails within a bounded wait", async () => {
  const f = fixture(() => Response.json(stale));
  await assert.rejects(verifyPublishedCatalog(feed, "candidate", expected, f.options), /expected commit/);
  assert.equal(f.requests.length, 24);
  assert(f.elapsed() <= 360_000);
});

test("public verification rejects malformed feeds and retries transient errors", async () => {
  const f = fixture(n => n === 1 ? new Response("", {status: 503}) : Response.json(n === 2 ? {} : expected));
  await verifyPublishedCatalog(feed, "candidate", expected, f.options);
  assert.equal(f.requests.length, 3);
  const invalid = fixture(() => Response.json({}));
  await assert.rejects(verifyPublishedCatalog(feed, "candidate", {}, invalid.options), /verification failed/);
});
