using System.Text.Json;

namespace PokemonInHome.Api.Tests.Integration;

internal static class HttpExtensions
{
    /// <summary>The body as JSON. It fails with the body text when the status is not the expected one.</summary>
    public static async Task<JsonElement> ShouldBe(this HttpResponseMessage response, HttpStatusCode status)
    {
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(status, body);
        return body.Length == 0 ? default : JsonSerializer.Deserialize<JsonElement>(body);
    }

    public static string? Code(this JsonElement problem) => problem.GetProperty("code").GetString();
}
