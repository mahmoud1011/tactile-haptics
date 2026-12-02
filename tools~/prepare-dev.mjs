import fs from 'node:fs';
import path from 'node:path';
import { root } from './lib.mjs';
const source = path.join(root, 'Samples~/Playground');
const target = path.join(root, 'Development~/Assets/Playground');
const refresh = process.argv.includes('--refresh');
if (fs.existsSync(target) && !refresh)
  throw new Error('Sample already copied. Run with --refresh to overwrite generated sample files from Samples~/Playground. Keep your edits in Samples~, not the generated copy.');
if (refresh) console.log('Refreshing generated Assets/Playground files from Samples~/Playground. Unrelated destination files are retained.');
fs.mkdirSync(path.dirname(target), { recursive: true });
fs.cpSync(source, target, { recursive: true });
console.log('Prepared Development~/Assets/Playground. Open Development~ in the pinned Unity Editor.');
