import { decodeContentsResponse } from './catalog.mjs';

// Hosted runners share a public GitHub API quota. A quota response alone
// cannot establish that a child disappeared. Use the public branch URL on
// transient API errors and enforce the same catalog and ZIP checks downstream.
export function childReader(request = globalThis.fetch, notice = console.log) {
  let limited = false;
  return async ({ owner, repository, branch }) => {
    if (owner !== 'MarshalTitan' || !/^[A-Za-z][A-Za-z0-9-]*$/.test(repository)
        || !branch.split('/').every(segment => /^[A-Za-z0-9_-][A-Za-z0-9._-]*$/.test(segment)))
      throw Error('Invalid child manifest location');
    const key = owner + '/' + repository;
    const label = key + '@' + branch + '/repo.json';
    const get = (url, headers) => request(url, {
      headers: { 'User-Agent': 'SentinelCatalogGenerator/1.0', ...headers },
      redirect: 'error', signal: AbortSignal.timeout(30000),
    });
    if (!limited) {
      const api = new URL('https://api.github.com/repos/' + key + '/contents/repo.json');
      api.searchParams.set('ref', branch);
      const response = await get(api, {
        Accept: 'application/vnd.github+json', 'X-GitHub-Api-Version': '2022-11-28',
      });
      if (response.ok) return decodeContentsResponse(await response.json(), label);
      limited = response.status === 403 || response.status === 429;
      if (!limited && response.status < 500) throw Error(label + ' returned HTTP ' + response.status);
      notice('GitHub Contents returned HTTP ' + response.status + ' for ' + label
        + '. Checking public branch manifests directly.');
    }
    const raw = new URL('https://raw.githubusercontent.com/' + key + '/' + branch + '/repo.json');
    raw.searchParams.set('sentinel', Date.now());
    const response = await get(raw);
    if (!response.ok) throw Error(label + ' raw manifest returned HTTP ' + response.status);
    return response.json();
  };
}
