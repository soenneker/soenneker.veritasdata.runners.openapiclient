using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Soenneker.VeritasData.Runners.OpenApiClient.Utils;

namespace Soenneker.VeritasData.Runners.OpenApiClient.Tests;

public sealed class VeritasDataOpenApiClientRunnerTests
{
    [Test]
    public async Task AddsTheApiHostOnlyWhenMissing()
    {
        JsonObject document = VeritasDataSpecification.Parse("""{"paths":{}}""");
        await Assert.That(document["servers"]![0]!["url"]!.GetValue<string>()).IsEqualTo("https://api.veritasdata.dev");

        JsonObject custom = VeritasDataSpecification.Parse("""{"servers":[{"url":"https://example.invalid"}]}""");
        await Assert.That(custom["servers"]![0]!["url"]!.GetValue<string>()).IsEqualTo("https://example.invalid");
    }
}
