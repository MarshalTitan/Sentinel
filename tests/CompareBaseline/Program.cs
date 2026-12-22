using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Text.Json;

// Compare executable method bodies despite changes in checkout, symbols and revision metadata.
if (args.Length != 2) throw new ArgumentException("Supply the original and rebuilt 0.1.2.1 packages.");
using var oldZip = ZipFile.OpenRead(args[0]);
using var newZip = ZipFile.OpenRead(args[1]);
if (!oldZip.Entries.Select(e => e.FullName).Order().SequenceEqual(newZip.Entries.Select(e=>e.FullName).Order()))
    throw new InvalidDataException("Different package contents");
foreach (var item in oldZip.Entries)
{
    var oldBytes = Bytes(item);
    var newBytes = Bytes(newZip.GetEntry(item.FullName)!);
    if (item.FullName is "SentinelScheduler.dll" or "SentinelScheduler.Core.dll")
    {
        var baseline = Methods(oldBytes).ToArray();
        var rebuilt = Methods(newBytes).ToArray();
        if (baseline.Length == 0 || !baseline.SequenceEqual(rebuilt))
        {
            var different = baseline.Zip(rebuilt).Where(p=>p.First!=p.Second).ToList();
            Console.WriteLine($"Different methods: {different.Count} of {baseline.Length} / {rebuilt.Length}.");
            foreach (var pair in different.Take(3)) Console.WriteLine($"{pair.First} vs {pair.Second}");
            throw new Exception("Different IL in "+item.FullName);
        }
        Console.WriteLine($"Compared {baseline.Length} method signatures and bodies in {item.FullName}.");
    }
    else if (item.FullName.EndsWith(".json"))
    {
        using var a = JsonDocument.Parse(oldBytes);
        using var b = JsonDocument.Parse(newBytes);
        if (!JsonElement.DeepEquals(a.RootElement,b.RootElement)) throw new Exception("Different manifest or dependency graph");
    }
    else if (item.FullName.EndsWith(".txt"))
    {
        static string Normalize(byte[] value) => System.Text.Encoding.UTF8.GetString(value).ReplaceLineEndings("\n");
        if (Normalize(oldBytes)!=Normalize(newBytes)) throw new Exception("Changed attribution");
    }
    else if (!oldBytes.AsSpan().SequenceEqual(newBytes)) throw new Exception("File changed: "+item.FullName);
}
Console.WriteLine("Original distribution and rebuilt package have matching dependency payloads, manifests, methods and notices.");

static byte[] Bytes(ZipArchiveEntry item)
{
    using var stream = item.Open();
    using var sum = new MemoryStream();
    stream.CopyTo(sum);
    return sum.ToArray();
}
static IEnumerable<string> Methods(byte[] data)
{
    using var image = new PEReader(new MemoryStream(data));
    var meta = image.GetMetadataReader();
    Console.WriteLine(string.Join(" ",meta.TypeReferences.Take(30).Select(r => meta.GetString(meta.GetTypeReference(r).Name))));
    foreach (var id in meta.MethodDefinitions)
    {
        var m = meta.GetMethodDefinition(id);
        var t = meta.GetTypeDefinition(m.GetDeclaringType());
        var digest = "";
        if (m.RelativeVirtualAddress != 0)
        {
            var size = image.GetMethodBody(m.RelativeVirtualAddress).Size;
            digest = Convert.ToHexString(SHA256.HashData(image.GetSectionData(m.RelativeVirtualAddress).GetContent(0,size).ToArray()));
        }
        yield return $"{meta.GetString(t.Namespace)}.{meta.GetString(t.Name)}.{meta.GetString(m.Name)} {m.Attributes} {Convert.ToHexString(meta.GetBlobBytes(m.Signature))} {digest}";
    }
}
