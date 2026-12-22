#!/usr/bin/env node
import { readFile, writeFile } from 'node:fs/promises';
import { validateCatalog, validateRegistry } from './catalog.mjs';
import { validateHub } from './hub.mjs';
import { checkRegistry, checkCandidate, inventory, verifyCore } from './published-source.mjs';

const registry = JSON.parse(await readFile(new URL('./plugins.json', import.meta.url)));
const catalog = JSON.parse(await readFile(new URL('../repo.json', import.meta.url)));
validateRegistry(registry);
checkRegistry(registry);
validateHub(registry);
validateCatalog(catalog);
if (catalog.length !== registry.length) throw Error('Public catalog and source registry counts differ');

const evidence = [];
const failed = [];
async function inspect(label, task) {
  try {
    const result = await task();
    for (const row of result) {
      console.log([row.name, row.tag, row.commit, row.project || row.evidence || 'Core packages'].join(' '));
      evidence.push(row);
    }
  } catch (err) {
    console.error(label + ' failed source or package verification: ' + err.message);
    failed.push(label);
  }
}

for (const [tag, core] of Object.entries(inventory.core))
  await inspect('Core ' + tag, async () => [await verifyCore(tag, core)]);

async function check(record) {
  await inspect(record.internalName, async () => {
    const rows = [];
    const entry = catalog.find(p => p.InternalName === record.internalName);
    if (!entry) throw Error('Not present in repo.json');
    await checkCandidate(entry, record, [], row => rows.push(row));
    if (!rows.length) throw Error('No source evidence');
    return rows;
  });
}

for (let offset = 0; offset < registry.length; offset += 3)
  await Promise.all(registry.slice(offset, offset + 3).map(check));

evidence.sort((a, b) => a.name.localeCompare(b.name) || a.tag.localeCompare(b.tag));
if (process.argv[2])
  await writeFile(process.argv[2], JSON.stringify({ evidence, failed }, null, 2) + '\n');
if (failed.length) throw Error('Public source checks failed for ' + failed.join(', '));
console.log('Verified public package and source policy for ' + registry.length + ' plugins and the registered Core releases.');
