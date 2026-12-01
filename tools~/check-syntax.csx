// Optional Roslyn csi check. Syntax only; does not substitute for Unity compilation.
using System;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var root = Args[0];
var variants = new[] { new[] { "UNITY_EDITOR" }, new[] { "UNITY_ANDROID" }, new[] { "UNITY_IOS" }, new[] { "ENABLE_INPUT_SYSTEM" } };
int count = 0;
foreach (var file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories).Where(f => !f.Contains("artifacts")))
{
    foreach (var symbols in variants)
    {
        var options = new CSharpParseOptions(LanguageVersion.CSharp9, preprocessorSymbols: symbols);
        var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(file), options, file);
        var errors = tree.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
        if (errors.Length > 0) throw new Exception(string.Join("\n", errors.Select(d => d.ToString())));
    }
    count++;
}
Console.WriteLine(count + " C# files parsed under Editor/Android/iOS/InputSystem configurations. Syntax only; Unity API validation pending.");
