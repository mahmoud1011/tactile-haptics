import fs from 'node:fs';
import path from 'node:path';
import { createHash } from 'node:crypto';
import { root, packageRoot, run, files, executable } from './lib.mjs';
import { zip } from './zip.mjs';
const sdk = process.env.ANDROID_HOME || process.env.ANDROID_SDK_ROOT;
if (!sdk) throw new Error('Set ANDROID_HOME to an Android SDK with platforms/android-36.');
const java = process.env.JAVA_HOME ? path.join(process.env.JAVA_HOME, 'bin') : '';
const javac = java ? path.join(java, executable('javac')) : executable('javac');
const native = path.join(root, 'Native~/android');
fs.mkdirSync(path.join(root, 'artifacts'), { recursive: true });
// Fresh compilation output prevents deleted/renamed classes from leaking into the AAR.
const output = fs.mkdtempSync(path.join(root, 'artifacts/android-classes-'));
const sources = files(path.join(native, 'src')).filter(f => f.endsWith('.java'));
run(javac, ['-source', '8', '-target', '8', '-encoding', 'UTF-8', '-g:none',
  '-classpath', path.join(sdk, 'platforms/android-36/android.jar'), '-d', output, ...sources]);
const classes = Object.fromEntries(files(output).filter(f => f.endsWith('.class')).map(f => [path.relative(output, f).replaceAll('\\', '/'), fs.readFileSync(f)]));
const aar = zip({ 'classes.jar': zip(classes), 'AndroidManifest.xml': fs.readFileSync(path.join(native, 'AndroidManifest.xml')),
  'proguard.txt': fs.readFileSync(path.join(native, 'consumer-rules.pro')), 'R.txt': '' });
const destination = path.join(packageRoot, 'Runtime/Plugins/Android/TactileHaptics.aar');
const sourceHash = createHash('sha256');
for (const file of [...sources, path.join(native, 'AndroidManifest.xml'), path.join(native, 'consumer-rules.pro'), path.join(root, 'tools~/build-android.mjs'), path.join(root, 'tools~/zip.mjs')].sort()) {
  sourceHash.update(path.relative(root, file).replaceAll('\\', '/')); sourceHash.update(fs.readFileSync(file));
}
const fingerprint = { sourceSha256: sourceHash.digest('hex'), aarSha256: createHash('sha256').update(aar).digest('hex'), compileSdk: 36, javaTarget: 8 };
if (process.argv.includes('--check')) {
  if (!fs.existsSync(destination) || !fs.readFileSync(destination).equals(aar)) throw new Error('Checked-in AAR differs from source rebuild.');
  const recorded = JSON.parse(fs.readFileSync(path.join(native, 'artifact.json')));
  if (JSON.stringify(recorded) !== JSON.stringify(fingerprint)) throw new Error('Artifact fingerprint differs.');
  console.log('AAR matches source rebuild.');
} else {
  fs.mkdirSync(path.dirname(destination), { recursive: true });
  fs.writeFileSync(destination, aar);
  fs.writeFileSync(path.join(native, 'artifact.json'), JSON.stringify(fingerprint, null, 2) + '\n');
  console.log('Built', destination, fingerprint.aarSha256);
}
