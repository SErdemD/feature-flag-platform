using FeatureFlags.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeatureFlags.Web.Controllers;

public class LogsController(FlagService flags) : Controller
{
    public async Task<IActionResult> Index() => View(await flags.GetLogsAsync());
}
