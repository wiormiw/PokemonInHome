using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>The keys in the database protect all sign-ins, so a stolen database alone must not be enough to use them.</summary>
public sealed class SignInKeyTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string NewKey()
    {
        using var rsa = RSA.Create(2048);
        using var certificate = new CertificateRequest("CN=test", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
            .CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(1));
        return Convert.ToBase64String(certificate.Export(X509ContentType.Pkcs12));
    }

    private WebApplicationFactory<Program> Host(string database, string key) => factory.WithWebHostBuilder(builder =>
        builder.UseSetting("ConnectionStrings:appdb", database).UseSetting("SignIn:Key", key));

    [Fact]
    public async Task The_keys_are_encrypted_and_a_sign_in_survives_a_restart_only_with_the_same_key()
    {
        var database = factory.NewDatabase();
        var key = NewKey();
        await using var first = Host(database, key);
        using var player = await first.CreatePlayerAsync();
        var login = await player.Client.PostAsJsonAsync("/api/auth/login", new { player.Email, TestPlayer.Password }, Ct);
        var cookie = login.Headers.GetValues("Set-Cookie").Single().Split(';')[0];

        var stored = await first.QueryAsync(db => db.DataProtectionKeys.Select(one => one.Xml!).ToListAsync(Ct));
        stored.ShouldNotBeEmpty();
        stored.ShouldAllBe(xml => xml.Contains("EncryptedData") && !xml.Contains("masterKey"));

        (await StatusAsync(key)).ShouldBe(HttpStatusCode.OK);
        (await StatusAsync(NewKey())).ShouldBe(HttpStatusCode.Unauthorized);

        async Task<HttpStatusCode> StatusAsync(string restartedWith)
        {
            await using var restarted = Host(database, restartedWith);
            using var client = restarted.CreateClient(new() { BaseAddress = new Uri("https://localhost"), HandleCookies = false });
            client.DefaultRequestHeaders.Add("Cookie", cookie);
            return (await client.GetAsync("/api/auth/me", Ct)).StatusCode;
        }
    }

    [Fact]
    public void Production_does_not_start_without_a_key()
    {
        factory.SkipWithoutDocker();
        using var host = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));

        Should.Throw<InvalidOperationException>(() => host.CreateClient()).Message.ShouldContain("SignIn:Key");
    }
}
