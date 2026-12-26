using FeatureFlags.Store.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<PlatformClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Platform:BaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(2);   // platform yavaşsa mağaza beklemesin
});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Store}/{action=Index}");

app.Run();
