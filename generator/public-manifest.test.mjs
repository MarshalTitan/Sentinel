import { strict as assert } from 'node:assert';
import test from 'node:test';
import { childReader } from './public-manifest.mjs';

const scheduler = { owner: 'MarshalTitan', repository: 'Sentinel', branch: 'scheduler-releases' };
const leves = { owner: 'MarshalTitan', repository: 'SentinelLeves', branch: 'main' };
const data = [{ InternalName: 'SentinelScheduler' }];

test('unauthenticated Contents is authoritative when available', async () => {
  const read = childReader(async (url, { headers }) => {
    assert.equal(url.hostname, 'api.github.com');
    assert.equal(url.searchParams.get('ref'), scheduler.branch);
    assert.equal(headers.Authorization, undefined);
    const content = Buffer.from(JSON.stringify(data)).toString('base64');
    return Response.json({ type: 'file', encoding: 'base64', content });
  });
  assert.deepEqual(await read(scheduler), data);
});

test('403 and 429 switch the whole run to fresh anonymous child URLs, including Scheduler', async () => {
  for (const status of [403, 429]) {
    const calls = [];
    const read = childReader(async (url, options) => {
      assert.equal(options.headers.Authorization, undefined);
      assert.equal(options.redirect, 'error');
      calls.push(url);
      return calls.length === 1 ? new Response(null, { status }) : Response.json(data);
    }, () => {});
    assert.deepEqual(await read(scheduler), data);
    await read(leves);
    assert.deepEqual(calls.map(url => url.hostname), ['api.github.com', 'raw.githubusercontent.com', 'raw.githubusercontent.com']);
    assert.equal(calls[1].pathname, '/MarshalTitan/Sentinel/scheduler-releases/repo.json');
    assert.equal(calls[2].pathname, '/MarshalTitan/SentinelLeves/main/repo.json');
    assert.ok(calls[2].searchParams.has('sentinel'));
  }
});

test('bad locations, missing manifests and invalid raw documents still fail', async () => {
  const read = childReader(async () => new Response(null, { status: 404 }));
  await assert.rejects(read({ ...leves, owner: 'another' }), /Invalid/);
  await assert.rejects(read({ ...leves, branch: '../main' }), /Invalid/);
  await assert.rejects(read(leves), /404/);
  const bad = childReader(async url => url.hostname === 'api.github.com'
    ? new Response(null, { status: 503 }) : new Response('not-json'), () => {});
  await assert.rejects(bad(leves), SyntaxError);
});
