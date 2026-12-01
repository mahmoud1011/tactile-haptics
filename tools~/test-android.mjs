import fs from 'node:fs';
import path from 'node:path';
import { root, run, executable } from './lib.mjs';
const output = path.join(root, 'artifacts/java-tests');
fs.mkdirSync(output, { recursive: true });
const javaBin = process.env.JAVA_HOME ? path.join(process.env.JAVA_HOME, 'bin') : '';
const command = name => javaBin ? path.join(javaBin, executable(name)) : executable(name);
run(command('javac'), ['-source', '8', '-target', '8', '-d', output,
  path.join(root, 'Native~/android/src/com/tactilefoundry/haptics/PresetMapping.java'),
  path.join(root, 'Native~/android/tests/PresetMappingTest.java')]);
run(command('java'), ['-cp', output, 'PresetMappingTest']);
