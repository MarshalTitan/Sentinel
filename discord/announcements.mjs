import { readFileSync } from 'node:fs';
import { compareVersions, validateEntry } from '../generator/catalog.mjs';

export const project = 'MarshalTitan/Sentinel';
const registry = JSON.parse(readFileSync(new URL('../generator/plugins.json', import.meta.url)));
const names = [
  "S Rank Sentinel",
  "Classy Sentinel",
  "Sentinel Profiles",
  "Sentinel Relay",
  "Sentinel HUD",
  "Sentinel Hub",
  "Sentinel Train",
  "Sentinel Leves",
  "Sentinel Scheduler",
  "Sentinel Rewind",
  "Sentinel Duo",
  "Sentinel Goals",
  "Sentinel Inventory",
  "Sentinel Spoils",
  "Sentinel Farms",
  "Sentinel Reset",
  "Sentinel Roster",
  "Sentinel Glamour",
  "Sentinel Atlas",
  "Sentinel Exchange",
  "Sentinel Workshop",
  "Sentinel Azure",
  "Sentinel Prism",
];

export const routes = names.map(name => {
  const id = name.replaceAll(' ', '');
  const record = registry.find(p => p.internalName === id);
  const repository = ({ SentinelTrain: 'SentinelTrain-Releases', SentinelScheduler: 'Sentinel' })[id] || id;
  const branch = id === 'SentinelScheduler' ? 'scheduler-releases' : 'main';
  if (record?.owner !== 'MarshalTitan' || record.repository !== repository || record.branch !== branch)
    throw Error('Unexpected release registry. Check the Discord allowlist.');
  const secret = 'DISCORD_WEBHOOK_' + name.toUpperCase().replaceAll(' ', '_').replace('S_RANK_', 'SRANK_');
  return { id, name, repository, branch, record, secret };
});

export function stable(catalog, route) {
  const matches = (Array.isArray(catalog) ? catalog : [catalog]).filter(x => x.InternalName === route.id);
  if (matches.length !== 1 || matches[0].IsTestingExclusive || matches[0].IsHide) return null;
  const e = matches[0];
  validateEntry(e, route.record);
  const expected = 'https://github.com/MarshalTitan/' + route.repository +
    '/releases/download/v' + e.AssemblyVersion + '/' + route.id + '.zip';
  if (e.Name !== route.name || e.DownloadLinkInstall !== expected || e.DownloadLinkUpdate !== expected)
    throw Error('Unrecognized live entry');
  return e;
}

export function sameBuild(a, b) {
  return !!a && !!b && ['Name', 'InternalName', 'AssemblyVersion', 'DownloadLinkInstall',
    'DownloadLinkUpdate', 'DalamudApiLevel'].every(field => a[field] === b[field]);
}

export function validateRelease(route, e, release) {
  const tag = 'v' + e.AssemblyVersion;
  const url = 'https://github.com/MarshalTitan/' + route.repository + '/releases/tag/' + tag;
  const assets = release.assets?.filter(a => a.name === route.id + '.zip') || [];
  // Several live packages on the stable feed have GitHub's prerelease flag.
  if (release.draft !== false || release.tag_name !== tag || release.html_url !== url ||
      !(Date.parse(release.published_at) <= Date.now()) || assets.length !== 1 ||
      assets[0].state !== 'uploaded' || !(assets[0].size > 0) ||
      assets[0].browser_download_url !== e.DownloadLinkInstall) throw Error('Unpublished release or missing ZIP');
  return assets[0];
}

function changes(text, route, version) {
  let notes = (text || '').normalize('NFKC').replace(/\r/g, '').trim();
  // Hold suspicious notes entirely. They must never reach a job log or Discord.
  if (/(?:discord(?:app)?\.(?:com|net)\/(?:api\/(?:v\d+\/)?webhooks|invite)|discord\.gg\/|github_pat_|gh[pousr]_|-----BEGIN [A-Z ]*PRIVATE KEY|(?:bearer\s+|(?:secret|api[_ -]?key|password|token|authorization)\s*[:=]\s*)\S+|[\w.+-]+@[\w.-]+\.[a-z]{2,}|[a-z]:\\users\\|\/(?:users|home)\/|<[@#][!&]?\d+>|(?:character|tester) (?:name|id)\s*[:=]|[\w-]{23,}\.[\w-]{6,}\.[\w-]{24,}|[a-zA-Z0-9_-]{55,})/i.test(notes))
    throw Error('Review public release notes');
  const lines = notes.split('\n');
  const head = lines[0].replace(/^[#* ]+/, '').replace(/[* ]+$/, '');
  if ([route.name + ' ' + version, route.name + ' v' + version].includes(head)) lines.shift();
  notes = lines.join('\n')
    .replace(/[\u0000-\u0009\u000b-\u001f\u007f\u200b-\u200f\u202a-\u202e\u2066-\u2069]/g, '')
    .replace(/!?\[([^\]\n]+)\]\([^)]+\)/g, '$1')
    .replace(/(?:\b[a-z][a-z0-9+.-]*:\/\/|www\.)\S+/gi, '')
    .replace(/<[^>\n]*>/g, '').replace(/@[\w.-]+/g, '[mention]')
    .replace(/[*~\x60|\\]/g, '').replace(/^[#>]+\s*/gm, '').replace(/\n{3,}/g, '\n\n').trim();
  if (!notes) return 'No release notes were provided for this version.';
  if (notes.length <= 3800) return notes;
  return notes.slice(0, 3720).replace(/[\uD800-\uDBFF]$/, '').trimEnd() +
    '…\n\nSee the full release notes on GitHub.';
}

export function message(route, e, release, live) {
  validateRelease(route, e, release);
  const version = e.AssemblyVersion;
  if (!live || compareVersions(live.AssemblyVersion, version) < 0 ||
      (live.AssemblyVersion === version && !sameBuild(e, live))) throw Error('Withdrawn or changed release');
  const status = live.AssemblyVersion === version
    ? 'Live in the Sentinel Dalamud catalog'
    : 'Published to the Sentinel Dalamud catalog. Current version is ' + live.AssemblyVersion + '.';
  const icon = /^https:\/\/raw\.githubusercontent\.com\/MarshalTitan\/[a-zA-Z0-9-]+\/[a-zA-Z0-9_./-]+\.png$/.test(e.IconUrl)
    ? e.IconUrl : undefined;
  return {
    username: 'Sentinel Releases', avatar_url: icon, allowed_mentions: { parse: [] },
    embeds: [{
      title: route.name + ' v' + version, url: release.html_url, color: 0x6957C8,
      description: changes(release.body, route, version),
      fields: [
        { name: 'Publication status', value: status },
        { name: 'GitHub', value: '[View release and full notes](' + release.html_url + ')' },
      ],
      footer: { text: 'sentinel:' + route.id + ':' + version },
    }],
  };
}

const snowflake = s => typeof s === 'string' && /^\d{17,20}$/.test(s);
export function destinations(env) {
  const { guild, channels } = JSON.parse(env.DISCORD_ROUTES);
  const ids = routes.map(r => channels[r.id]);
  if (!snowflake(guild) || !ids.every(snowflake) || new Set(ids).size !== routes.length ||
      Object.keys(channels).length !== routes.length) throw Error('Invalid channel routing table');
  return route => {
    const match = /^https:\/\/discord\.com\/api\/(?:v10\/)?webhooks\/(\d{17,20})\/([A-Za-z0-9._-]+)$/
      .exec(env[route.secret]?.trim() || '');
    if (!match) throw Error('Missing or malformed webhook');
    return { guild, channel: channels[route.id], id: match[1],
      url: 'https://discord.com/api/v10/webhooks/' + match[1] + '/' + match[2] };
  };
}

export async function verifyDestination(dest, request = fetch) {
  const r = await request(dest.url, { redirect: 'error', signal: AbortSignal.timeout(15000) });
  if (!r.ok) throw Error('Webhook unavailable');
  const hook = await r.json();
  if (hook.type !== 1 || hook.id !== dest.id || hook.guild_id !== dest.guild || hook.channel_id !== dest.channel)
    throw Error('Webhook destination mismatch');
}

// Reserve before POST. An interrupted or uncertain send stays pending until
// an operator checks the deterministic footer. A definite 429 is safe to retry.
export async function deliver(record, dest, payload, save, request = fetch, clock = Date.now) {
  if (record.status !== 'queued' || (record.retryAfter || 0) > clock()) return;
  await verifyDestination(dest, request);
  record.status = 'pending';
  delete record.retryAfter;
  await save();
  const r = await request(dest.url + '?wait=true', {
    method: 'POST', redirect: 'error', signal: AbortSignal.timeout(20000),
    headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(payload),
  });
  if (r.status === 429) {
    const seconds = Number((await r.json()).retry_after);
    if (Number.isFinite(seconds) && seconds > 0) {
      record.status = 'queued';
      record.retryAfter = clock() + Math.ceil(seconds * 1000);
      await save();
    }
    throw Error('Rate limited');
  }
  if ([400, 401, 403, 404].includes(r.status)) {
    record.status = 'queued';
    await save();
    throw Error('Discord rejected message');
  }
  if (!r.ok) throw Error('Uncertain outcome');
  const receipt = await r.json();
  if (!snowflake(receipt.id) || receipt.channel_id !== dest.channel || receipt.webhook_id !== dest.id ||
      receipt.embeds?.[0]?.footer?.text !== payload.embeds[0].footer.text) throw Error('Unverified delivery');
  record.status = 'sent';
  record.sentAt = new Date(clock()).toISOString();
  await save();
}
