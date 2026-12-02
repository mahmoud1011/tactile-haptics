import fs from 'node:fs';
import path from 'node:path';
import { createHash } from 'node:crypto';
import { packageRoot as root } from './lib.mjs';
export function assets() {
  const list = [];
  function walk(relative) {
    const full = path.join(root, relative);
    if (!fs.existsSync(full)) return;
    list.push(relative);
    if (fs.statSync(full).isDirectory())
      for (const entry of fs.readdirSync(full)) if (!entry.endsWith('.meta')) walk(relative + '/' + entry);
  }
  for (const dir of ['Runtime', 'Editor', 'Tests', 'Samples~/Playground', 'Documentation~']) walk(dir);
  return list.filter(name => name !== 'Documentation~');
}
export function meta(relative) {
  const guid = createHash('sha256').update('tactilefoundry.haptics/' + relative).digest('hex').slice(0, 32);
  const dir = fs.statSync(path.join(root, relative)).isDirectory();
  let importer;
  if (dir) importer = 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n';
  else if (relative.endsWith('.aar') || relative.endsWith('.mm')) {
    const android = relative.endsWith('.aar');
    importer = `PluginImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  iconMap: {}\n  executionOrder: {}\n  defineConstraints: []\n  isPreloaded: 0\n  isOverridable: 0\n  isExplicitlyReferenced: 0\n  validateReferences: 1\n  platformData:\n  - first:\n      Any: \n    second:\n      enabled: 0\n      settings: {}\n  - first:\n      ${android ? 'Android: Android' : 'iPhone: iOS'}\n    second:\n      enabled: 1\n      settings:${android ? ' {}' : '\n        CompileFlags: -fobjc-arc\n        FrameworkDependencies: UIKit'}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`;
  } else if (relative.endsWith('.cs')) importer = 'MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n';
  else importer = `${relative.endsWith('.asmdef') ? 'AssemblyDefinitionImporter' : 'DefaultImporter'}:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`;
  return `fileFormatVersion: 2\nguid: ${guid}\n${importer}`.replace(/[ \t]+$/gm, '');
}
if (process.argv.includes('--write')) {
  for (const asset of assets()) {
    const filename = path.join(root, asset + '.meta');
    if (!fs.existsSync(filename)) fs.writeFileSync(filename, meta(asset));
  }
  console.log('Generated stable metadata for package assets.');
}
