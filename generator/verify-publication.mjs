import { isDeepStrictEqual } from "node:util";
import { setTimeout as delay } from "node:timers/promises";
import { validateCatalog } from "./catalog.mjs";

// A successful Contents API write can precede the public raw feed by several
// minutes. Re-read that feed only, with a fresh URL per attempt. Never repeat a
// write, change the expected snapshot or fall back to authenticated contents.
export async function verifyPublishedCatalog(publicUrl, cacheKey, expected, {
  request = fetch, now = Date.now, sleep = delay,
} = {}) {
  const deadline = now() + 360_000;
  let lastError;
  for (let attempt = 1; attempt <= 24; attempt += 1) {
    const remaining = deadline - now();
    if (remaining <= 0) break;
    const url = new URL(publicUrl);
    url.searchParams.set("catalog", cacheKey);
    url.searchParams.set("attempt", String(attempt));
    try {
      const response = await request(url, {
        headers: { "User-Agent": "SentinelCatalogGenerator/1.0" },
        signal: AbortSignal.timeout(Math.min(20_000, remaining)),
      });
      if (!response.ok) throw new Error(`HTTP ${response.status}`);
      const actual = await response.json();
      validateCatalog(actual);
      if (!isDeepStrictEqual(actual, expected))
        throw new Error("public content has not reached the expected commit yet");
      return;
    } catch (error) {
      lastError = error;
      const wait = Math.min(15_000, deadline - now());
      if (attempt < 24 && wait > 0) await sleep(wait);
    }
  }
  throw new Error(`Public catalog verification failed: ${lastError?.message ?? "timed out"}`);
}
