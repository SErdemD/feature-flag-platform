using FeatureFlags.Store.Models;
using FeatureFlags.Store.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeatureFlags.Store.Controllers;

// Flag'leri platformdan HTTP ile alan demo mağaza
public class StoreController(PlatformClient platform) : Controller
{
    public static readonly DemoUser[] Users =
    [
        new("u1", "Ali", "TR", "free"),
        new("u2", "Ayşe", "TR", "premium"),
        new("u3", "John", "US", "free")
    ];

    private static readonly string[] FlagKeys =
        ["kampanya_banner", "dark_mode", "oneri_bolumu", "yeni_odeme_butonu"];

    public async Task<IActionResult> Index(string userId = "u1", string? kod = null)
    {
        var user = Users.FirstOrDefault(u => u.Id == userId) ?? Users[0];
        var (results, reachable) = await platform.EvaluateAsync(FlagKeys, user);
        return View(new StorePage(user, results.ToDictionary(r => r.FlagKey), reachable, kod));
    }
}
