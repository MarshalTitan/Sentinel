import { setTimeout as sleep } from 'node:timers/promises';

// Retry transient GET failures only. Invalid JSON and permanent errors should
// still fail the run. Writes, notifications and hash checks never use this path.
export async function readPublic(url, request = fetch, wait = sleep) {
  for (let attempt = 0; attempt < 4; attempt++) {
    let response;
    try {
      response = await request(url, { signal: AbortSignal.timeout(30000) });
    } catch (error) {
      if (attempt === 3) throw error;
    }
    if (response?.ok) return response.json();
    if (response && (attempt === 3 || (response.status < 500 && response.status !== 429)))
      throw Error('Distribution endpoint unavailable: ' + response.status);
    await wait(1000 * 2 ** attempt);
  }
}
