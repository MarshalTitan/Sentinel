import { mkdtemp, rm } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { execFile } from 'node:child_process';
import { promisify } from 'node:util';

const execute = promisify(execFile);

// An empty, temporary Git directory, no checkout, no submodule recursion, no
// inherited checkout headers, credential helper, Actions token or user config.
// Never execute code from the fetched tag on the catalog runner.
export async function publicTag(repo, version) {
  if (!/^[A-Za-z][A-Za-z0-9-]+$/.test(repo) || !/^\d+\.\d+\.\d+\.\d+$/.test(version))
    throw Error('Invalid public source repository or version');
  const cwd = await mkdtemp(join(tmpdir(), 'sentinel-source-'));
  const env = {
    PATH: process.env.PATH, SystemRoot: process.env.SystemRoot, HOME: cwd, USERPROFILE: cwd,
    GIT_CONFIG_NOSYSTEM: '1', GIT_TERMINAL_PROMPT: '0', GIT_ALLOW_PROTOCOL: 'https',
    GIT_NO_LAZY_FETCH: '1', GCM_INTERACTIVE: 'Never',
  };
  async function git(...args) {
    return (await execute('git', ['-c', 'credential.helper=', ...args], {
      cwd, env, timeout: 90000, maxBuffer: 4 * 1024 * 1024,
    })).stdout;
  }
  try {
    await git('init', '--bare', '--quiet', '--template=');
    await git('fetch', '--quiet', '--depth=1', '--no-tags', '--no-recurse-submodules',
      '--filter=blob:limit=1m', 'https://github.com/MarshalTitan/' + repo + '.git',
      'refs/tags/v' + version);
    const commit = (await git('rev-parse', '--verify', 'FETCH_HEAD^{commit}')).trim();
    const listing = (await git('ls-tree', '-rz', commit)).split('\0');
    const files = new Set(), submodules = new Set(), selected = new Map();
    for (const line of listing) {
      const match = /^(100644|100755|160000) (?:blob|commit) ([a-f0-9]{40})\t(.+)$/.exec(line);
      if (!match) continue;
      const [, mode, sha, path] = match;
      if (mode === '160000') {
        submodules.add(path);
        continue;
      }
      files.add(path);
      if (path === 'assets/icon.svg' || /(?:^|\/)(?:Directory\.Build\.props|sentinelcore-packages\.json|packages\.lock\.json|[^/]+\.csproj|README\.md|\.gitmodules)$/i.test(path))
        selected.set(path, sha);
    }
    const texts = new Map();
    for (const [path, sha] of selected)
      texts.set(path, await git('cat-file', 'blob', sha));
    return { commit, files, submodules, texts };
  } finally {
    await rm(cwd, { recursive: true, force: true, maxRetries: 3 });
  }
}
