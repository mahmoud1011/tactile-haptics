// Optional helper for the temporary Windows toolchain downloaded by bootstrap-local.
import fs from 'node:fs';
import path from 'node:path';
import { root, run } from './lib.mjs';
const tools = process.argv[2];
if (!tools) throw new Error('Supply the bootstrap-local tool directory.');
const jdk = fs.readdirSync(tools).find(name => name.startsWith('jdk-') && fs.statSync(path.join(tools, name)).isDirectory());
if (!jdk) throw new Error('JDK extraction has not finished.');
const env = { ...process.env, JAVA_HOME: path.join(tools, jdk), ANDROID_HOME: path.join(tools, 'android-sdk') };
run(path.join(env.JAVA_HOME, 'bin/java.exe'), ['-version']);
for (const [tool, ...args] of [
  ['test-android.mjs'], ['build-android.mjs'], ['build-android.mjs', '--check'],
  ['meta.mjs', '--write'], ['validate-package.mjs'], ['pack.mjs'], ['verify-archive.mjs']
]) run(process.execPath, [path.join(root, 'tools~', tool), ...args], { env });
