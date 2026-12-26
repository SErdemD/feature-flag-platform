using System.ComponentModel.DataAnnotations;

namespace FeatureFlags.Web.Models;

public class Flag
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Anahtar zorunlu"), StringLength(50, ErrorMessage = "En fazla 50 karakter")]
    [RegularExpression("^[a-z0-9_]+$", ErrorMessage = "Sadece küçük harf, rakam ve _ kullanılabilir")]
    public string Key { get; set; } = "";

    [StringLength(200, ErrorMessage = "En fazla 200 karakter")]
    public string? Description { get; set; }

    public bool Enabled { get; set; }

    [Range(0, 100, ErrorMessage = "Yüzde 0-100 arası olmalı")]
    public int RolloutPercent { get; set; } = 100;

    // Opsiyonel segment kuralı: SegmentAttribute == SegmentValue (örn. plan == premium)
    public string? SegmentAttribute { get; set; }
    public string? SegmentValue { get; set; }
}
