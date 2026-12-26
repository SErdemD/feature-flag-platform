using System.Security.Cryptography;
using System.Text;
using FeatureFlags.Web.Models;

namespace FeatureFlags.Web.Services;

// Saf mantık: veritabanına bağlı değil, birim testi kolay.
public static class FlagEvaluator
{
    public static EvaluationResult Evaluate(Flag? flag, string flagKey, UserContext user)
    {
        if (flag is null)
            return new(flagKey, false, "FLAG_NOT_FOUND");   // güvenli varsayılan: kapalı

        if (!flag.Enabled)
            return new(flagKey, false, "DISABLED");

        if (!string.IsNullOrEmpty(flag.SegmentAttribute) &&
            !string.Equals(user.Get(flag.SegmentAttribute), flag.SegmentValue, StringComparison.OrdinalIgnoreCase))
            return new(flagKey, false, "SEGMENT_MISMATCH");

        if (Bucket(flagKey, user.Id) >= flag.RolloutPercent)
            return new(flagKey, false, "OUTSIDE_ROLLOUT");

        return new(flagKey, true, "MATCH");
    }

    // Kullanıcıyı 0-99 arası bir kovaya yerleştirir. Aynı girdi her zaman aynı kova.
    // (string.GetHashCode her çalıştırmada değiştiği için SHA-256 kullanılır.)
    public static int Bucket(string flagKey, string userId)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{flagKey}:{userId}"));
        return (int)(BitConverter.ToUInt32(hash, 0) % 100);
    }
}
