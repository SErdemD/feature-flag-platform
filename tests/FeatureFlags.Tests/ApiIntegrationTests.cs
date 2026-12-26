using System.Net;
using System.Net.Http.Json;
using FeatureFlags.Web.Data;
using FeatureFlags.Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FeatureFlags.Tests;

// Testler Docker istemesin: Postgres kaydı kaldırılır, yerine geçici bir SQLite dosyası konur
public class TestFactory : WebApplicationFactory<Program>
{
    private readonly string _db = Path.Combine(Path.GetTempPath(), $"flags_test_{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(o => o.UseSqlite($"Data Source={_db}"));
        });
}

public class ApiIntegrationTests(TestFactory factory) : IClassFixture<TestFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Seed_flag_herkese_acik()
    {
        var r = await _client.GetFromJsonAsync<EvaluationResult>("/api/evaluate?flag=kampanya_banner&userId=u1");
        Assert.True(r!.Enabled);
    }

    [Fact]
    public async Task Olmayan_flag_varsayilan_kapali()
    {
        var r = await _client.GetFromJsonAsync<EvaluationResult>("/api/evaluate?flag=yok&userId=u1");
        Assert.False(r!.Enabled);
        Assert.Equal("FLAG_NOT_FOUND", r.Reason);
    }

    [Fact]
    public async Task UserId_eksikse_400()
    {
        var res = await _client.GetAsync("/api/evaluate?flag=dark_mode");
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Segmentli_flag_premiuma_acik_free_e_kapali()
    {
        var premium = await _client.GetFromJsonAsync<EvaluationResult>("/api/evaluate?flag=oneri_bolumu&userId=u2&plan=premium");
        var free = await _client.GetFromJsonAsync<EvaluationResult>("/api/evaluate?flag=oneri_bolumu&userId=u1&plan=free");
        Assert.True(premium!.Enabled);
        Assert.False(free!.Enabled);
    }
}
