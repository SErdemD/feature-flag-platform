namespace FeatureFlags.Store.Models;

public record DemoUser(string Id, string Name, string Country, string Plan);

// Platformun /api/evaluate yanıtı
public record EvaluationResult(string FlagKey, bool Enabled, string Reason);

public record StorePage(DemoUser User, Dictionary<string, EvaluationResult> Results, bool PlatformReachable);
