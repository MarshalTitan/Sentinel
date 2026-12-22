using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;

// Read metadata only. Do not instantiate plugin code from the downloaded package.
// Comparing raw IL does not establish byte equality of PDBs, native code or manifests.
if(args.Length != 2) throw new ArgumentException("Provide original and rebuilt DLL paths.");
var original = File.ReadAllBytes(args[0]);
var rebuild = File.ReadAllBytes(args[1]);
foreach(var b in new[]{original, rebuild}) {
    using var image = new PEReader(new MemoryStream(b));
    var meta=image.GetMetadataReader();
    Console.WriteLine($"Image size {b.Length} metadata {meta.MetadataLength} ID {meta.GetGuid(meta.GetModuleDefinition().Mvid)}");
    foreach(var dir in image.ReadDebugDirectory()) {
        if(dir.Type==DebugDirectoryEntryType.CodeView)
            Console.WriteLine($"PDB file {Path.GetFileName(image.ReadCodeViewDebugDirectoryData(dir).Path)}");
    }
    foreach(var attr in meta.GetAssemblyDefinition().GetCustomAttributes().Select(meta.GetCustomAttribute)) {
        Console.WriteLine($"Custom {Convert.ToHexString(SHA256.HashData(meta.GetBlobBytes(attr.Value)))[..12]}");
    }
}
Console.WriteLine("Byte offsets: " + string.Join(",",Enumerable.Range(0,Math.Min(original.Length,rebuild.Length)).Where(i=>original[i]!=rebuild[i]).Take(45)));
foreach(var p in Enumerable.Range(0,Math.Min(original.Length,rebuild.Length)).Where(i=>original[i]!=rebuild[i] && i>512).Take(4)){
    foreach(var b in new[]{original,rebuild}) Console.WriteLine("Metadata diff "+p+" "+new string(b.Skip(p-30).Take(60).Select(i=>i>=32&&i<127?(char)i:'.').ToArray()));
}
var recorded = Methods(original).ToArray();
var observed = Methods(rebuild).ToArray();
if (recorded.Length == 0 || !recorded.SequenceEqual(observed))
{
    var diff = recorded.Zip(observed).Where(x => x.First != x.Second).ToList();
    Console.WriteLine($"Different signatures or bodies: {diff.Count} of {recorded.Length} / {observed.Length}");
    foreach (var pair in diff.Take(2)) Console.WriteLine(pair.First + " != " + pair.Second);
    throw new InvalidDataException("Managed release code mismatch");
}
Console.WriteLine($"Matched {observed.Length} method records. DLL bytes identical: {original.SequenceEqual(rebuild)}");

static IEnumerable<string> Methods(byte[] bytes)
{
    using var image = new PEReader(new MemoryStream(bytes));
    var meta = image.GetMetadataReader();
    foreach (var h in meta.MethodDefinitions)
    {
        var method = meta.GetMethodDefinition(h);
        var type = meta.GetTypeDefinition(method.GetDeclaringType());
        string code = "";
        if(method.RelativeVirtualAddress != 0)
        {
            int size = image.GetMethodBody(method.RelativeVirtualAddress).Size;
            var data = image.GetSectionData(method.RelativeVirtualAddress).GetContent(0,size);
            code = Convert.ToHexString(SHA256.HashData(data.AsSpan()));
        }
        // File-local source generator names embed a hash of the absolute build path.
        // Limit normalization to this prefix, keeping the generated class, signature and full method body.
        string typeName = meta.GetString(type.Name);
        if (meta.GetString(type.Namespace) == "System.Text.RegularExpressions.Generated")
            typeName = System.Text.RegularExpressions.Regex.Replace(typeName, @"^<RegexGenerator_g>F[A-F0-9]{64}__", "<RegexGenerator_g>F__");
        yield return $"{meta.GetString(type.Namespace)}.{typeName}.{meta.GetString(method.Name)} {method.Attributes} {method.ImplAttributes} {Convert.ToHexString(meta.GetBlobBytes(method.Signature))} {code}";
    }
}
