using System.Text.Json.Nodes;

namespace Soenneker.VeritasData.Runners.OpenApiClient.Utils;

internal static class VeritasDataSpecification
{
    public static JsonObject Parse(string source)
    {
        JsonObject document = JsonNode.Parse(source)!.AsObject();
        document["servers"] ??= new JsonArray(new JsonObject { ["url"] = "https://api.veritasdata.dev" });
        return document;
    }
}
