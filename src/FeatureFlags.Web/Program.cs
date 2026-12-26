using FeatureFlags.Web.Data;
using FeatureFlags.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// Bağlantı dizesi çözümlenirken okunur (testlerde geçersiz kılınabilsin diye)
builder.Services.AddDbContext<AppDbContext>((sp, o) =>
    o.UseSqlite(sp.GetRequiredService<IConfiguration>().GetConnectionString("Default")));
builder.Services.AddScoped<FlagService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    SeedData.Initialize(scope.ServiceProvider.GetRequiredService<AppDbContext>());

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error");

app.UseRouting();
app.MapControllerRoute("default", "{controller=Flags}/{action=Index}/{id?}");

app.Run();

public partial class Program { } // Entegrasyon testleri için
