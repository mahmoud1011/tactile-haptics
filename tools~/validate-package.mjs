import fs from 'node:fs';
import path from 'node:path';
import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
import { root, files } from './lib.mjs';
import { assets } from './meta.mjs';
const read = name => fs.readFileSync(path.join(root, name), 'utf8');
const pkg = JSON.parse(read('package.json'));
assert.equal(pkg.name, 'com.tactilefoundry.haptics');
assert.match(pkg.version, /^\d+\.\d+\.\d+(?:-[a-zA-Z0-9.-]+)?$/);
assert.equal(pkg.license, 'MIT');
assert.equal(pkg.unity, '6000.3');
for (const file of ['README.md', 'LICENSE', 'CHANGELOG.md', 'CONTRIBUTING.md', 'Documentation~/index.md', 'docs~/testing.md', 'docs~/benchmarks.md']) assert.ok(read(file).trim(), file);
assert.match(read('README.md'), /iOS.*experimental/i);
const guids = new Set();
for (const asset of assets()) {
  const text = read(asset + '.meta');
  const guid = text.match(/^guid: ([a-f0-9]{32})$/m)?.[1];
  assert.ok(guid && !guids.has(guid), 'missing/duplicate GUID: ' + asset); guids.add(guid);
}
const definitions = files(root).filter(f => f.endsWith('.asmdef') && !f.includes(path.sep + 'artifacts' + path.sep));
const names = definitions.map(file => JSON.parse(fs.readFileSync(file)).name);
assert.equal(names.length, new Set(names).size, 'duplicate assembly names');
for (const file of definitions) {
  const definition = JSON.parse(fs.readFileSync(file));
  for (const reference of definition.references || []) {
    assert.ok(names.includes(reference) || ['UnityEngine.UI', 'Unity.TextMeshPro'].includes(reference), `unknown assembly ${reference}`);
  }
}
for (const file of files(path.join(root, 'Runtime')).filter(f => f.endsWith('.cs'))) {
  assert.doesNotMatch(fs.readFileSync(file, 'utf8'), /\busing UnityEditor\b/);
  assert.doesNotMatch(fs.readFileSync(file, 'utf8'), /MahmoudAnwar|mahmoudanwar/);
}
const aar = fs.readFileSync(path.join(root, 'Runtime/Plugins/Android/TactileHaptics.aar'));
assert.equal(aar.readUInt32LE(0), 0x04034b50, 'AAR must be a real ZIP');
assert.equal(createHash('sha256').update(aar).digest('hex'), JSON.parse(read('Native~/android/artifact.json')).aarSha256);
assert.match(read('Runtime/Plugins/Android/TactileHaptics.aar.meta'), /Android: Android/);
assert.match(read('Runtime/Plugins/iOS/TactileHaptics.mm.meta'), /CompileFlags: -fobjc-arc/);
const manifest = JSON.parse(read('Development~/Packages/manifest.json'));
assert.equal(manifest.dependencies[pkg.name], 'file:../..');
for (const sample of pkg.samples) assert.ok(fs.statSync(path.join(root, sample.path)).isDirectory());
console.log(`Package validation passed: ${guids.size} asset GUIDs, ${names.length} assemblies, real AAR.`);
