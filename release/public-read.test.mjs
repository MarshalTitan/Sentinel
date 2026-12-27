import assert from 'node:assert/strict';
import test from 'node:test';
import { readPublic } from './public-read.mjs';

test('read the same public URL after a transient or rate-limit response', async () => {
  const delays = [], responses = [503, 429, 200];
  const result = await readPublic('feed', async url => {
    assert.equal(url, 'feed');
    return new Response('[1]', { status: responses.shift() });
  }, ms => delays.push(ms));
  assert.deepEqual(result, [1]);
  assert.deepEqual(delays, [1000, 2000]);
});

test('permanent errors and malformed data stop, outages are bounded', async () => {
  const fail = () => assert.fail('unexpected wait');
  await assert.rejects(readPublic('feed', () => new Response('', { status: 404 }), fail), /404/);
  await assert.rejects(readPublic('feed', () => new Response('bad'), fail), SyntaxError);
  let attempts = 0;
  await assert.rejects(readPublic('feed', () => { attempts++; throw Error('offline'); }, () => {}), /offline/);
  assert.equal(attempts, 4);
});
