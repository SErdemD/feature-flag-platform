using FeatureFlags.Web.Models;

namespace FeatureFlags.Web.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Flags.Any()) return;

        db.Flags.AddRange(
            new Flag { Key = "kampanya_banner", Description = "İndirim bandı ve kupon kodu", Enabled = true },
            new Flag { Key = "dark_mode", Description = "Koyu tema tuşu", Enabled = false },
            new Flag { Key = "oneri_bolumu", Description = "Size özel ürünler (sadece premium)", Enabled = true,
                       SegmentAttribute = "plan", SegmentValue = "premium" },
            new Flag { Key = "yeni_odeme_butonu", Description = "Yeni satın al butonu (%30)", Enabled = true,
                       RolloutPercent = 30 });
        db.SaveChanges();
    }
}
