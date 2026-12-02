// Optional Windows fallback when only .NET Framework is installed.
// CSC_PATH must point to a modern Roslyn csc.exe, not the legacy C# 5 compiler.
import fs from 'node:fs';
import path from 'node:path';
import { root, packageRoot, run, files } from './lib.mjs';
if (!process.env.CSC_PATH) throw new Error('Set CSC_PATH to Roslyn csc.exe (Microsoft.Net.Compilers.Toolset 4.8.0).');
const output = path.join(root, 'artifacts/TactileFoundry.Haptics.Core.Tests.exe');
fs.mkdirSync(path.dirname(output), { recursive: true });
run(process.env.CSC_PATH, ['/nologo', '/langversion:9', '/target:exe', `/out:${output}`,
  ...files(path.join(packageRoot, 'Runtime/Core')).filter(f => f.endsWith('.cs')),
  path.join(root, 'Tests~/Core.Tests/Program.cs')]);
run(output, []);
