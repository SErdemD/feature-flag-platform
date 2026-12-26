using FeatureFlags.Web.Data;
using FeatureFlags.Web.Models;
using FeatureFlags.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<FlagService>();

var app = builder.Build();

// Veritabanı henüz hazır değilse 2 saniye arayla en fazla 10 kez dene
for (var attempt = 1; ; attempt++)
{
    try
    {
        using var scope = app.Services.CreateScope();
        SeedData.Initialize(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        break;
    }
    catch (Exception ex) when (attempt < 10)
    {
        app.Logger.LogWarning("Veritabanı hazır değil ({Attempt}/10): {Message}", attempt, ex.Message);
        Thread.Sleep(2000);
    }
}

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error");

app.UseStaticFiles();
app.UseRouting();
// Değerlendirmeyi de çalıştırır: veritabanını doğrular, mağazanın ilk isteği soğuk başlangıca takılmaz
app.MapGet("/health", async (FlagService flags) => await flags.EvaluateAsync("health", new UserContext("health", null, null)));
app.MapControllerRoute("default", "{controller=Flags}/{action=Index}/{id?}");

app.Run();

public partial class Program { } // Entegrasyon testleri için
