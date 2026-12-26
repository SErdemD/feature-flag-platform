using FeatureFlags.Web.Models;
using FeatureFlags.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FeatureFlags.Web.Controllers;

// Diğer sistemlerin kullandığı REST API
[ApiController]
[Route("api")]
public class EvaluateController(FlagService flags) : ControllerBase
{
    // GET /api/evaluate?flag=dark_mode&userId=u1&country=TR&plan=free
    [HttpGet("evaluate")]
    public async Task<ActionResult<EvaluationResult>> Evaluate(string? flag, string? userId, string? country, string? plan)
    {
        if (string.IsNullOrWhiteSpace(flag) || string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { error = "flag ve userId zorunlu" });

        return await flags.EvaluateAsync(flag, new UserContext(userId, country, plan));
    }

    // GET /api/flags
    [HttpGet("flags")]
    public async Task<List<Flag>> All() => await flags.GetAllAsync();
}
