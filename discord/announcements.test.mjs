import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { deliver, destinations, message, project, routes, stable, validateRelease,
  verifyDestination } from './announcements.mjs';
import { approvedBlobs, checkState, enqueue } from './history.mjs';

const catalog = JSON.parse(readFileSync(new URL('../repo.json', import.meta.url)));
const yaml = readFileSync(new URL('../.github/workflows/discord-changelogs.yml', import.meta.url), 'utf8');
const route = routes[0];
const live = stable(catalog, route);
const revision = s => s.repeat(40);
const change = (v, entry = live) => {
  const url = entry.DownloadLinkInstall.replace('/v' + entry.AssemblyVersion + '/', '/v' + v + '/');
  return { ...entry, DownloadLinkInstall: url, DownloadLinkUpdate: url, AssemblyVersion: v };
};
function release(e) {
  return {
    draft: false, prerelease: true, published_at: '2024-02-03T12:00:00Z',
    tag_name: 'v' + e.AssemblyVersion, html_url: e.RepoUrl.replace(/\/$/, '') + '/releases/tag/v' + e.AssemblyVersion,
    body: 'Better performance.', assets: [{ state: 'uploaded', name: e.InternalName + '.zip',
      browser_download_url: e.DownloadLinkInstall, size: 50000 }],
  };
}
const dest = { guild: '1'.repeat(18), channel: '2'.repeat(18), id: '3'.repeat(18), url: 'https://example.invalid' };
const hook = { id: dest.id, guild_id: dest.guild, channel_id: dest.channel, type: 1 };
const json = (data, status = 200) => Response.json(data, { status });
const payload = message(route, live, release(live), live);
const state = () => ({ schema: 1, cursor: revision('a'),
  baseline: Object.fromEntries(routes.map(r => [r.id, stable(catalog, r).AssemblyVersion])), records: {} });

test('one unique environment secret and public release route per plugin', () => {
  assert.equal(routes.length, 23);
  assert.equal(new Set(routes.map(r => r.secret)).size, 23);
  const channels = Object.fromEntries(routes.map((r,i) => [r.id, String(100000000000000000n + BigInt(i))]));
  const env = { DISCORD_ROUTES: JSON.stringify({ guild: dest.guild, channels }) };
  const get = destinations(env);
  for (const r of routes) {
    assert.ok(yaml.includes(r.secret + ': $' + '{{ secrets.' + r.secret + ' }}'));
    const e = stable(catalog, r);
    assert.ok(message(r, e, release(e), e).embeds[0].title.startsWith(r.name + ' v'));
    assert.throws(() => get(r));
    env[r.secret] = 'https://discord.com/api/' + 'webhooks/' + dest.id + '/example';
    assert.equal(get(r).channel, channels[r.id]);
    env[r.secret] += '?thread_id=unexpected';
    assert.throws(() => get(r));
  }
  channels[routes[1].id] = channels[route.id];
  assert.throws(() => destinations({ DISCORD_ROUTES: JSON.stringify({ guild: dest.guild, channels }) }));
});

test('stable promotion qualifies even with a GitHub prerelease flag, but drafts and mismatches fail', () => {
  const good = release(live);
  assert.ok(validateRelease(route, live, good));
  for (const patch of [{draft:true}, {published_at:null}, {tag_name:'other'}, {html_url:'https://example.invalid'},
    {assets:[]}, {assets:[{...good.assets[0],state:'new'}]}, {assets:[{...good.assets[0],size:0}]}])
    assert.throws(() => validateRelease(route, live, { ...good, ...patch }));
  assert.throws(() => stable([{ ...live, DownloadLinkUpdate: 'https://example.invalid' }], route));
  assert.equal(stable([{ ...live, IsTestingExclusive: true }], route), null);
  assert.throws(() => message(route, live, good, null));
  assert.throws(() => message(route, live, good, change('0.0.0.0')));
});

test('only successful same-repository main validation and reconciliation approve a catalog', () => {
  const rows = [{ sha:'a', blob:'old',time:100 }, {sha:'b',parent:'a',blob:'new',time:2000,reconciled:true}];
  const run = { conclusion:'success',head_branch:'main',head_sha:'a',head_repository:{full_name:project},
    repository:{full_name:project}, name:'Update Sentinel Catalog', path:'.github/workflows/update-catalog.yml',
    run_started_at:new Date(1000).toISOString(), updated_at:new Date(3000).toISOString(), event:'repository_dispatch' };
  assert.deepEqual([...approvedBlobs(rows,[run])],['new']);
  for (const patch of [{conclusion:'failure'}, {conclusion:'cancelled'}, {event:'pull_request'}, {head_branch:'test'},
    {head_repository:{full_name:'fork'}}, {path:'other'}, {name:'unrelated'}])
    assert.equal(approvedBlobs(rows,[{...run,...patch}]).size,0);
  assert.deepEqual([...approvedBlobs(rows,[{...run,event:'push',head_sha:'b',name:'Validate Catalog',
    path:'.github/workflows/validate.yml'}])],['new']);
});

test('baseline is silent, two new versions are retained, reruns and rollbacks are silent', () => {
  const s = state();
  checkState(s);
  enqueue(s, catalog, revision('a'));
  assert.equal(Object.keys(s.records).length, 0);
  for (const v of ['90.0.0.1','90.0.0.2','90.0.0.2','89.0.0.0'])
    enqueue(s, [change(v)], revision('b'));
  checkState(s);
  assert.deepEqual(Object.keys(s.records),[route.id + ':90.0.0.1',route.id + ':90.0.0.2']);
  const v1 = change('90.0.0.1');
  assert.match(message(route,v1,release(v1),change('90.0.0.2')).embeds[0].fields[0].value, /90\.0\.0\.2/);
});

test('public notes are bounded, no mentions, private material is held', () => {
  const format = body => message(route,live,{ ...release(live),body },live);
  assert.deepEqual(payload.allowed_mentions,{parse:[]});
  assert.equal(payload.embeds[0].footer.text,'sentinel:' + route.id + ':' + live.AssemblyVersion);
  assert.match(format('').embeds[0].description,/No release notes/);
  assert.ok(format('Fixed menu. '.repeat(600)).embeds[0].description.length < 4096);
  assert.doesNotMatch(format('@everyone **Fix** [link](https://example.invalid)').embeds[0].description,/@|https:/);
  for (const body of ['token=example','test@example.invalid','<@1234>','discord.com/api/' + 'webhooks/example'])
    assert.throws(() => format(body));
});

test('a moved webhook or wrong server cannot be used', async () => {
  for (const patch of [{channel_id:'elsewhere'}, {guild_id:'other'}, {type:3}, {id:'different'}])
    await assert.rejects(verifyDestination(dest, async () => json({...hook,...patch})));
});

test('reserve first, require a receipt, and skip duplicate delivery', async () => {
  const record = {status:'queued'}, writes = [];
  let posts = 0;
  const request = async (url, init) => {
    assert.equal(init.redirect, 'error');
    if (!init.method) return json(hook);
    assert.equal(record.status,'pending');
    assert.equal(init.method,'POST');
    assert.equal(url, dest.url + '?wait=true');
    posts++;
    return json({id:'4'.repeat(18),channel_id:dest.channel,webhook_id:dest.id,embeds:payload.embeds});
  };
  for (let n=0;n<2;n++) await deliver(record,dest,payload,async () => writes.push(record.status),request);
  assert.deepEqual(writes,['pending','sent']);
  assert.equal(posts,1);
});

test('failed ledger reservation prevents any post', async () => {
  let posts = 0;
  await assert.rejects(deliver({status:'queued'},dest,payload,async () => {throw Error('conflict');},
    async (_,init) => {if (init.method) posts++;return json(hook);}));
  assert.equal(posts,0);
});

test('timeout, invalid receipt and server errors require review, never blind retry', async () => {
  for (const response of [() => { throw Error('timeout'); }, () => json({}), () => json({},502)]) {
    const record = {status:'queued'};
    let posts=0;
    const attempt=()=>deliver(record,dest,payload,async()=>{},async (_,init)=>{
      if (!init.method) return json(hook);
      posts++;
      return response();
    });
    await assert.rejects(attempt());
    assert.equal(record.status,'pending');
    await attempt();
    assert.equal(posts,1);
  }
});

test('rate limiting defers retry until the Discord deadline', async () => {
  const record={status:'queued'};
  let posts=0;
  const attempt=()=>deliver(record,dest,payload,async()=>{},async (_,init)=>{
    if (!init.method) return json(hook);
    posts++;
    return json({ retry_after: 1.5 },429);
  },()=>1000);
  await assert.rejects(attempt());
  assert.equal(record.status,'queued');
  assert.equal(record.retryAfter,2500);
  await attempt();
  assert.equal(posts,1);
});

test('late validation retains the older approved update when a newer snapshot was already queued', () => {
  const s = state();
  enqueue(s, [change('90.0.0.2')], revision('c'));
  enqueue(s, [change('90.0.0.1')], revision('b'), new Set([revision('c')]));
  assert.equal(Object.keys(s.records).length, 2);
});

test('a crash writing the receipt leaves a durable hold', async () => {
  const record = {status:'queued'};
  let stored, posts = 0;
  const save = async () => {
    if (record.status === 'sent') throw Error('storage unavailable');
    stored = structuredClone(record);
  };
  const request = async (_, init) => {
    if (!init.method) return json(hook);
    posts++;
    return json({id:'4'.repeat(18),channel_id:dest.channel,webhook_id:dest.id,embeds:payload.embeds});
  };
  await assert.rejects(deliver(record,dest,payload,save,request));
  assert.equal(stored.status, 'pending');
  await deliver(stored,dest,payload,save,request);
  assert.equal(posts,1);
});
