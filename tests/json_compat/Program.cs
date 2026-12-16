using System.Text.Json.Nodes;
using UrduYoshlarServer;

if (args.Length != 1) throw new ArgumentException("Supply the existing data directory.");
foreach (var file in Directory.GetFiles(args[0], "*.json"))
{
    var original = File.ReadAllText(file);
    var parsed = JsonNode.Parse(original);
    var json = parsed is JsonArray
        ? JsonHelper.Serialize(JsonHelper.DeserializeList(original))
        : JsonHelper.Serialize(JsonHelper.DeserializeDict(original));
    if (!JsonNode.DeepEquals(parsed, JsonNode.Parse(json)))
        throw new InvalidOperationException("JSON compatibility mismatch: " + Path.GetFileName(file));
}
Console.WriteLine("Existing JSON semantic round-trip: passed");
