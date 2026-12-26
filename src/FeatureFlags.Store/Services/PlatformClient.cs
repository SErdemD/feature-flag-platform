using System.Text.Json;
using FeatureFlags.Store.Models;

namespace FeatureFlags.Store.Services;

// Flag'leri HTTP ile platformdan alır
public class PlatformClient(HttpClient http, ILogger<PlatformClient> logger)
{
    // Platforma ulaşılamazsa hata fırlatmaz: tüm flag'ler kapalı sayılır, Reachable = false döner.
    public async Task<(EvaluationResult[] Results, bool Reachable)> EvaluateAsync(string[] flagKeys, DemoUser user)
    {
        try
        {
            return (await Task.WhenAll(flagKeys.Select(key => EvaluateAsync(key, user))), true);
        }
        // Sırasıyla: bağlantı hatası veya 4xx/5xx, zaman aşımı, bozuk yanıt
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning("Platforma ulaşılamadı, varsayılanlar kullanılıyor: {Message}", ex.Message);
            return (flagKeys.Select(key => new EvaluationResult(key, false, "PLATFORM_UNREACHABLE")).ToArray(), false);
        }
    }

    private async Task<EvaluationResult> EvaluateAsync(string key, DemoUser user) =>
        await http.GetFromJsonAsync<EvaluationResult>(
            $"/api/evaluate?flag={key}&userId={user.Id}&country={user.Country}&plan={user.Plan}")
        ?? throw new JsonException("Boş yanıt");
}
