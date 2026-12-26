using System.Net;
using FeatureFlags.Store.Models;
using FeatureFlags.Store.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace FeatureFlags.Tests;

public class PlatformClientTests
{
    private static readonly DemoUser Ali = new("u1", "Ali", "TR", "free");

    // Gerçek ağ yerine geçen sahte platform
    private class FakePlatform(Func<string, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            respond(request.RequestUri!.PathAndQuery, ct);
    }

    private static Task<(EvaluationResult[] Results, bool Reachable)> Evaluate(
        Func<string, CancellationToken, Task<HttpResponseMessage>> respond)
    {
        var http = new HttpClient(new FakePlatform(respond))
        {
            BaseAddress = new Uri("http://platform"),
            Timeout = TimeSpan.FromMilliseconds(200)
        };
        return new PlatformClient(http, NullLogger<PlatformClient>.Instance).EvaluateAllAsync(Ali);
    }

    // Platformda iki flag var, ikisi de açık
    private static Task<HttpResponseMessage> Ayakta(string url, CancellationToken ct) =>
        Task.FromResult(new HttpResponseMessage
        {
            Content = new StringContent(
                url == "/api/flags" ? """[{"key":"dark_mode"},{"key":"yeni_flag"}]"""
                : url.Contains("flag=dark_mode") ? """{"flagKey":"dark_mode","enabled":true,"reason":"MATCH"}"""
                : """{"flagKey":"yeni_flag","enabled":true,"reason":"MATCH"}""")
        });

    [Fact]
    public async Task Platformdaki_her_flag_kendiliginden_gelir()
    {
        var (results, reachable) = await Evaluate(Ayakta);

        Assert.True(reachable);
        Assert.Equal([new("dark_mode", true, "MATCH"), new("yeni_flag", true, "MATCH")], results);
    }

    [Theory]
    [InlineData("baglanti_yok")]
    [InlineData("zaman_asimi")]
    [InlineData("sunucu_hatasi")]
    [InlineData("bozuk_yanit")]
    public async Task Platforma_ulasilamazsa_bilinen_tum_flagler_kapali(string durum)
    {
        await Evaluate(Ayakta);   // mağaza flag'leri bir kez görmüş olsun

        var (results, reachable) = await Evaluate(async (_, ct) =>
        {
            if (durum == "baglanti_yok") throw new HttpRequestException("bağlantı reddedildi");
            if (durum == "zaman_asimi") await Task.Delay(Timeout.Infinite, ct);
            return durum == "sunucu_hatasi"
                ? new HttpResponseMessage(HttpStatusCode.InternalServerError)
                : new HttpResponseMessage { Content = new StringContent("<html>") };
        });

        Assert.False(reachable);
        Assert.Equal(["dark_mode", "yeni_flag"], results.Select(r => r.FlagKey));
        Assert.All(results, r => Assert.False(r.Enabled));
        Assert.All(results, r => Assert.Equal("PLATFORM_UNREACHABLE", r.Reason));
    }
}
