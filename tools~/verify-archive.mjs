import path from 'node:path';
import fs from 'node:fs';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { root, packageRoot } from './lib.mjs';
const pkg = JSON.parse(fs.readFileSync(path.join(packageRoot, 'package.json')));
const archive = process.argv[2] || path.join(root, `artifacts/${pkg.name}-${pkg.version}.tgz`);
const result = spawnSync('tar', ['-tzf', archive], { encoding: 'utf8' });
if (result.error || result.status !== 0) throw result.error || new Error(result.stderr);
const entries = result.stdout.trim().split(/\r?\n/).map(name => name.replace(/\/$/, ''));
const allowed = new Set(['package.json', 'README.md', 'LICENSE', 'CHANGELOG.md', 'Third Party Notices.md',
  'Runtime', 'Runtime.meta', 'Editor', 'Editor.meta', 'Tests', 'Tests.meta', 'Samples~', 'Documentation~',
  'package.json.meta', 'README.md.meta', 'LICENSE.meta', 'CHANGELOG.md.meta', 'Third Party Notices.md.meta']);
for (const entry of entries) {
  assert.ok(entry === 'package' || entry.startsWith('package/'), 'archive root: ' + entry);
  assert.ok(!entry.split('/').includes('..') && !entry.includes('\\'), 'unsafe entry: ' + entry);
  const top = entry.split('/')[1];
  if (top) assert.ok(allowed.has(top), 'unexpected package content: ' + entry);
}
for (const required of ['package.json', 'LICENSE', 'Runtime/Plugins/Android/TactileHaptics.aar',
  'Runtime/Plugins/iOS/TactileHaptics.mm', 'Samples~/Playground/HapticsPlayground.cs', 'Documentation~/index.md'])
  assert.ok(entries.includes('package/' + required), 'missing ' + required);
console.log(`Archive verified: ${entries.length} safe entries; no development/toolchain files.`);
