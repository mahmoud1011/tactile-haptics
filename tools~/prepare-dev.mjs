import fs from 'node:fs';
import path from 'node:path';
import { root } from './lib.mjs';
const source = path.join(root, 'Samples~/Playground');
const target = path.join(root, 'Development~/Assets/Playground');
if (fs.existsSync(target)) throw new Error('Sample already copied. Remove only this generated Assets/Playground copy before refreshing it.');
fs.mkdirSync(path.dirname(target), { recursive: true });
fs.cpSync(source, target, { recursive: true });
console.log('Prepared Development~/Assets/Playground. Open Development~ in the pinned Unity Editor.');
