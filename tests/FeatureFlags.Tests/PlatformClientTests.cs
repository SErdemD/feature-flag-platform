using System.Net;
using FeatureFlags.Store.Models;
using FeatureFlags.Store.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace FeatureFlags.Tests;

public class PlatformClientTests
{
    private static readonly DemoUser Ali = new("u1", "Ali", "TR", "free");

    // Gerçek ağ yerine geçen sahte platform
    private class FakePlatform(Func<CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) => respond(ct);
    }

    private static Task<(EvaluationResult[] Results, bool Reachable)> Evaluate(
        Func<CancellationToken, Task<HttpResponseMessage>> respond)
    {
        var http = new HttpClient(new FakePlatform(respond))
        {
            BaseAddress = new Uri("http://platform"),
            Timeout = TimeSpan.FromMilliseconds(200)
        };
        return new PlatformClient(http, NullLogger<PlatformClient>.Instance).EvaluateAsync(["dark_mode", "oneri_bolumu"], Ali);
    }

    [Theory]
    [InlineData("baglanti_yok")]
    [InlineData("zaman_asimi")]
    [InlineData("sunucu_hatasi")]
    [InlineData("bozuk_yanit")]
    public async Task Platforma_ulasilamazsa_tum_flagler_kapali(string durum)
    {
        var (results, reachable) = await Evaluate(async ct =>
        {
            if (durum == "baglanti_yok") throw new HttpRequestException("bağlantı reddedildi");
            if (durum == "zaman_asimi") await Task.Delay(Timeout.Infinite, ct);
            return durum == "sunucu_hatasi"
                ? new HttpResponseMessage(HttpStatusCode.InternalServerError)
                : new HttpResponseMessage { Content = new StringContent("<html>") };
        });

        Assert.False(reachable);
        Assert.Equal(["dark_mode", "oneri_bolumu"], results.Select(r => r.FlagKey));
        Assert.All(results, r => Assert.False(r.Enabled));
        Assert.All(results, r => Assert.Equal("PLATFORM_UNREACHABLE", r.Reason));
    }

    [Fact]
    public async Task Platform_ayaktaysa_sonucu_aynen_doner()
    {
        var (results, reachable) = await Evaluate(_ => Task.FromResult(new HttpResponseMessage
        {
            Content = new StringContent("""{"flagKey":"dark_mode","enabled":true,"reason":"MATCH"}""")
        }));

        Assert.True(reachable);
        Assert.Equal(new EvaluationResult("dark_mode", true, "MATCH"), results[0]);
    }
}
