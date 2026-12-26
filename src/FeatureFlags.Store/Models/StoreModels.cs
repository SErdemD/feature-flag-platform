namespace FeatureFlags.Store.Models;

public record DemoUser(string Id, string Name, string Country, string Plan);

// Platformun /api/flags yanıtından yalnızca anahtar gerekir
public record FlagInfo(string Key);

// Platformun /api/evaluate yanıtı
public record EvaluationResult(string FlagKey, bool Enabled, string Reason);

public record StorePage(DemoUser User, Dictionary<string, EvaluationResult> Results, bool PlatformReachable, string? Code)
{
    public const string CampaignCode = "KAMPANYA20";

    // Platformda olmayan ya da silinmiş flag kapalı sayılır
    public bool On(string key) => Results.TryGetValue(key, out var r) && r.Enabled;

    // Kod yalnızca kampanya flag'i bu kullanıcıya açıkken geçerli
    public bool Discount => On("kampanya_banner") &&
        string.Equals(Code?.Trim(), CampaignCode, StringComparison.OrdinalIgnoreCase);
}
