using FeatureFlags.Web.Models;
using FeatureFlags.Web.Services;

namespace FeatureFlags.Tests;

public class FlagEvaluatorTests
{
    private static readonly UserContext Ali = new("u1", "TR", "free");
    private static readonly UserContext Ayse = new("u2", "TR", "premium");

    [Fact]
    public void Olmayan_flag_kapali_doner()
    {
        var r = FlagEvaluator.Evaluate(null, "yok", Ali);
        Assert.False(r.Enabled);
        Assert.Equal("FLAG_NOT_FOUND", r.Reason);
    }

    [Fact]
    public void Kapali_flag_kapali_doner()
    {
        var r = FlagEvaluator.Evaluate(new Flag { Key = "x", Enabled = false }, "x", Ali);
        Assert.Equal("DISABLED", r.Reason);
    }

    [Fact]
    public void Segment_sadece_eslesen_kullaniciya_acilir()
    {
        var flag = new Flag { Key = "x", Enabled = true, SegmentAttribute = "plan", SegmentValue = "premium" };

        Assert.True(FlagEvaluator.Evaluate(flag, "x", Ayse).Enabled);
        Assert.Equal("SEGMENT_MISMATCH", FlagEvaluator.Evaluate(flag, "x", Ali).Reason);
    }

    [Fact]
    public void Kova_deterministik_ve_0_99_arasi()
    {
        var b = FlagEvaluator.Bucket("dark_mode", "u1");
        Assert.Equal(b, FlagEvaluator.Bucket("dark_mode", "u1"));
        Assert.InRange(b, 0, 99);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(100, 1000, 1000)]
    [InlineData(50, 400, 600)]   // ~%50 beklenir
    public void Yuzde_dagitimi_dogru_oranda(int percent, int min, int max)
    {
        var flag = new Flag { Key = "test", Enabled = true, RolloutPercent = percent };
        var count = Enumerable.Range(0, 1000)
            .Count(i => FlagEvaluator.Evaluate(flag, "test", new UserContext($"user{i}", null, null)).Enabled);
        Assert.InRange(count, min, max);
    }
}
