namespace FeatureFlags.Web.Models;

public record UserContext(string Id, string? Country, string? Plan, string Name = "")
{
    public string? Get(string attribute) => attribute switch
    {
        "country" => Country,
        "plan" => Plan,
        _ => null
    };
}

// Reason: FLAG_NOT_FOUND, DISABLED, SEGMENT_MISMATCH, OUTSIDE_ROLLOUT, MATCH
public record EvaluationResult(string FlagKey, bool Enabled, string Reason);
