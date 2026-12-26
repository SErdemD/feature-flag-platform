using FeatureFlags.Web.Models;
using FeatureFlags.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeatureFlags.Web.Controllers;

public class FlagsController(FlagService flags) : Controller
{
    public async Task<IActionResult> Index() => View(await flags.GetAllAsync());

    public IActionResult Create() => View(new Flag());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Flag flag)
    {
        if (!await IsValidAsync(flag)) return View(flag);

        await flags.CreateAsync(flag);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var flag = await flags.GetAsync(id);
        return flag is null ? NotFound() : View(flag);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Flag flag)
    {
        if (id != flag.Id) return BadRequest();
        if (!await flags.ExistsAsync(id)) return NotFound();
        if (!await IsValidAsync(flag)) return View(flag);

        await flags.UpdateAsync(flag);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        try { await flags.ToggleAsync(id); }
        catch (KeyNotFoundException) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try { await flags.DeleteAsync(id); }
        catch (KeyNotFoundException) { return NotFound(); }
        return RedirectToAction(nameof(Index));
    }

    [Route("/Error")]
    public IActionResult Error() => View();

    private async Task<bool> IsValidAsync(Flag f)
    {
        if (await flags.KeyExistsAsync(f.Key, f.Id))
            ModelState.AddModelError(nameof(Flag.Key), "Bu anahtar zaten var");
        if (string.IsNullOrEmpty(f.SegmentAttribute) != string.IsNullOrEmpty(f.SegmentValue))
            ModelState.AddModelError(nameof(Flag.SegmentValue), "Segment alanı ve değeri birlikte girilmeli");
        return ModelState.IsValid;
    }
}
