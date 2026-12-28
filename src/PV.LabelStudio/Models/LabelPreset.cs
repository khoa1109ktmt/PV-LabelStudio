namespace PV.LabelStudio.Models;
public sealed record LabelPreset(string Name, decimal WidthMm, decimal HeightMm, string Description)
{
    public override string ToString() => Name;
}
