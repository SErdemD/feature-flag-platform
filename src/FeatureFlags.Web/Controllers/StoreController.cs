using FeatureFlags.Web.Models;
using FeatureFlags.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeatureFlags.Web.Controllers;

// Flag'leri kullanan demo mağaza
public class StoreController(FlagService flags) : Controller
{
    public static readonly UserContext[] Users =
    [
        new("u1", "TR", "free", "Ali"),
        new("u2", "TR", "premium", "Ayşe"),
        new("u3", "US", "free", "John")
    ];

    public static readonly string[] FlagKeys =
        ["kampanya_banner", "dark_mode", "oneri_bolumu", "yeni_odeme_butonu"];

    public async Task<IActionResult> Index(string userId = "u1")
    {
        var user = Users.FirstOrDefault(u => u.Id == userId) ?? Users[0];

        var results = new Dictionary<string, EvaluationResult>();
        foreach (var key in FlagKeys)
            results[key] = await flags.EvaluateAsync(key, user);

        ViewBag.User = user;
        return View(results);
    }
}
