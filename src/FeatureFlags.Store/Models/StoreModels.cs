namespace FeatureFlags.Store.Models;

public record DemoUser(string Id, string Name, string Country, string Plan);

// Platformun /api/evaluate yanıtı
public record EvaluationResult(string FlagKey, bool Enabled, string Reason);

public record StorePage(DemoUser User, Dictionary<string, EvaluationResult> Results, bool PlatformReachable, string? Code)
{
    public const string CampaignCode = "KAMPANYA20";

    // Kod yalnızca kampanya flag'i bu kullanıcıya açıkken geçerli
    public bool Discount => Results["kampanya_banner"].Enabled &&
        string.Equals(Code?.Trim(), CampaignCode, StringComparison.OrdinalIgnoreCase);
}
