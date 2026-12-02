import fs from 'node:fs';
import path from 'node:path';
import { root, packageRoot } from './lib.mjs';
for (const required of ['Assets', 'Packages/manifest.json', 'ProjectSettings/ProjectVersion.txt'])
  if (!fs.existsSync(path.join(root, required)))
    throw new Error('Open/create the root Unity project first. Missing: ' + required);
const manifest = JSON.parse(fs.readFileSync(path.join(root, 'Packages/manifest.json')));
if (!manifest.dependencies?.['com.unity.ugui'])
  throw new Error('Install Unity UI (uGUI) through Unity Package Manager before preparing the optional sample.');
const source = path.join(packageRoot, 'Samples~/Playground');
const target = path.join(root, 'Assets/Playground');
const refresh = process.argv.includes('--refresh');
if (fs.existsSync(target) && !refresh)
  throw new Error('Sample already copied. Use --refresh to overwrite generated sample files. Keep edits in Packages/com.tactilefoundry.haptics/Samples~/Playground.');
if (refresh) console.log('Refreshing generated Assets/Playground files; unrelated destination files are retained.');
fs.mkdirSync(path.dirname(target), { recursive: true });
fs.cpSync(source, target, { recursive: true });
console.log('Prepared Assets/Playground. Open the repository root in Unity Hub.');
