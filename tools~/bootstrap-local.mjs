// Opt-in build tools only. Installs into a caller-provided temporary directory.
import fs from 'node:fs';
import path from 'node:path';
import { createHash } from 'node:crypto';
import { run } from './lib.mjs';
const target = process.argv[2];
if (!target || !path.isAbsolute(target)) throw new Error('Supply an absolute temporary tool directory.');
fs.mkdirSync(target, { recursive: true });
async function download(url, destination, expectedHash) {
  const cached = fs.existsSync(destination);
  const valid = cached && (!expectedHash || createHash('sha256').update(fs.readFileSync(destination)).digest('hex') === expectedHash);
  if (!valid) {
    console.log('Downloading', new URL(url).hostname, path.basename(destination));
    run(process.platform === 'win32' ? 'curl.exe' : 'curl',
      ['-L', '--fail', '--retry', '3', '--continue-at', '-', '--output', destination, url]);
  }
  if (expectedHash && createHash('sha256').update(fs.readFileSync(destination)).digest('hex') !== expectedHash)
    throw new Error('Download checksum mismatch: ' + destination);
}
async function compiler() {
  const archive = path.join(target, 'roslyn.nupkg');
  await download('https://api.nuget.org/v3-flatcontainer/microsoft.net.compilers.toolset/4.8.0/microsoft.net.compilers.toolset.4.8.0.nupkg', archive);
  const out = path.join(target, 'roslyn'); fs.mkdirSync(out, { recursive: true });
  run('tar', ['-xf', archive, '-C', out]);
  console.log('CSC_PATH=' + path.join(out, 'tasks/net472/csc.exe'));
}
async function jdk() {
  const response = await fetch('https://api.adoptium.net/v3/assets/latest/17/hotspot?architecture=x64&image_type=jdk&os=windows&vendor=eclipse');
  if (!response.ok) throw new Error('Adoptium metadata: ' + response.status);
  const [{ binary }] = await response.json();
  const archive = path.join(target, 'jdk.zip');
  await download(binary.package.link, archive, binary.package.checksum);
  run('tar', ['-xf', archive, '-C', target]);
  const folder = fs.readdirSync(target).find(n => n.startsWith('jdk-') && fs.statSync(path.join(target, n)).isDirectory());
  console.log('JAVA_HOME=' + path.join(target, folder));
}
async function android() {
  const response = await fetch('https://dl.google.com/android/repository/repository2-3.xml');
  if (!response.ok) throw new Error('Android metadata: ' + response.status);
  const xml = await response.text();
  const block = xml.match(/<remotePackage path="platforms;android-36"[\s\S]*?<\/remotePackage>/)?.[0];
  const url = block?.match(/<url>([^<]+)<\/url>/)?.[1];
  if (!url) throw new Error('Android API 36 archive not found.');
  const archive = path.join(target, 'android-platform.zip');
  await download('https://dl.google.com/android/repository/' + url, archive);
  const sdk = path.join(target, 'android-sdk');
  const platforms = path.join(sdk, 'platforms'); fs.mkdirSync(platforms, { recursive: true });
  run('tar', ['-xf', archive, '-C', platforms]);
  const existing = fs.readdirSync(platforms).find(n => fs.existsSync(path.join(platforms, n, 'android.jar')));
  if (existing !== 'android-36') fs.renameSync(path.join(platforms, existing), path.join(platforms, 'android-36'));
  console.log('ANDROID_HOME=' + sdk);
}
const results = await Promise.allSettled([compiler(), jdk(), android()]);
for (const result of results) if (result.status === 'rejected') { console.error(result.reason); process.exitCode = 1; }
