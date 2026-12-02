import fs from 'node:fs';
import path from 'node:path';
import { createHash } from 'node:crypto';
import { root, packageRoot, run } from './lib.mjs';
run(process.execPath, [path.join(root, 'tools~/validate-package.mjs')]);
const pkg = JSON.parse(fs.readFileSync(path.join(packageRoot, 'package.json')));
fs.mkdirSync(path.join(root, 'artifacts'), { recursive: true });
const stage = fs.mkdtempSync(path.join(root, 'artifacts/package-'));
const destination = path.join(stage, 'package'); fs.mkdirSync(destination);
const included = ['package.json', 'README.md', 'LICENSE', 'CHANGELOG.md', 'Third Party Notices.md', 'Runtime', 'Editor', 'Tests', 'Samples~', 'Documentation~'];
for (const name of included) {
  fs.cpSync(path.join(packageRoot, name), path.join(destination, name), { recursive: true });
  if (fs.existsSync(path.join(packageRoot, name + '.meta'))) fs.copyFileSync(path.join(packageRoot, name + '.meta'), path.join(destination, name + '.meta'));
}
const archive = path.join(root, `artifacts/${pkg.name}-${pkg.version}.tgz`);
run('tar', ['-czf', archive, '-C', stage, 'package']);
const checksum = createHash('sha256').update(fs.readFileSync(archive)).digest('hex');
fs.writeFileSync(archive + '.sha256', `${checksum}  ${path.basename(archive)}\n`);
console.log('Created', archive, checksum);
