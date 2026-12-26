using FeatureFlags.Store.Models;

namespace FeatureFlags.Tests;

public class StorePageTests
{
    [Theory]
    [InlineData(true, " kampanya20 ", true)]
    [InlineData(true, "YANLIS", false)]
    [InlineData(true, null, false)]
    [InlineData(false, "KAMPANYA20", false)]   // flag kapalıysa doğru kod da işlemez
    public void Kod_yalnizca_kampanya_acikken_gecerli(bool flagAcik, string? kod, bool beklenen)
    {
        var results = new Dictionary<string, EvaluationResult> { ["kampanya_banner"] = new("kampanya_banner", flagAcik, "") };
        Assert.Equal(beklenen, new StorePage(new("u1", "Ali", "TR", "free"), results, true, kod).Discount);
    }
}
