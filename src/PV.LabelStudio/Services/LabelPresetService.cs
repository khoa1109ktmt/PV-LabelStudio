using PV.LabelStudio.Models;
namespace PV.LabelStudio.Services;
public sealed class LabelPresetService
{
    public IReadOnlyList<LabelPreset> GetDefaults() =>
    [
        new("30 × 20 mm — Small product", 30, 20, "Small items and price labels"),
        new("40 × 30 mm — Compact product", 40, 30, "Retail/product identification"),
        new("50 × 30 mm — General product", 50, 30, "General-purpose product label"),
        new("50 × 40 mm — Product + barcode", 50, 40, "Product details and barcode"),
        new("60 × 40 mm — Medium product", 60, 40, "Product information and stock"),
        new("70 × 50 mm — Wide product", 70, 50, "Larger product descriptions"),
        new("100 × 150 mm — Shipping", 100, 150, "Parcel and courier label")
    ];
}
