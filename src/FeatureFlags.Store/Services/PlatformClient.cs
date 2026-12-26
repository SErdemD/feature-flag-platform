using System.Text.Json;
using FeatureFlags.Store.Models;

namespace FeatureFlags.Store.Services;

// Flag'leri HTTP ile platformdan alır
public class PlatformClient(HttpClient http, ILogger<PlatformClient> logger)
{
    // Platform kapanınca tabloda hangi flag'lerin kapalı sayıldığı görünsün diye son liste hatırlanır
    private static string[] lastKeys = [];

    // Platforma ulaşılamazsa hata fırlatmaz: tüm flag'ler kapalı sayılır, Reachable = false döner.
    public async Task<(EvaluationResult[] Results, bool Reachable)> EvaluateAllAsync(DemoUser user)
    {
        try
        {
            var flags = await GetAsync<FlagInfo[]>("/api/flags");
            lastKeys = flags.Select(f => f.Key).ToArray();
            return (await Task.WhenAll(flags.Select(f => GetAsync<EvaluationResult>(
                $"/api/evaluate?flag={f.Key}&userId={user.Id}&country={user.Country}&plan={user.Plan}"))), true);
        }
        // Sırasıyla: bağlantı hatası veya 4xx/5xx, zaman aşımı, bozuk yanıt
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning("Platforma ulaşılamadı, varsayılanlar kullanılıyor: {Message}", ex.Message);
            return (lastKeys.Select(key => new EvaluationResult(key, false, "PLATFORM_UNREACHABLE")).ToArray(), false);
        }
    }

    private async Task<T> GetAsync<T>(string url) =>
        await http.GetFromJsonAsync<T>(url) ?? throw new JsonException("Boş yanıt");
}
