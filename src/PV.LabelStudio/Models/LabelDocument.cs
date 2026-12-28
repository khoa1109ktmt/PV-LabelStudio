namespace PV.LabelStudio.Models;

public sealed class LabelDocument
{
    public string FormatVersion { get; set; } = "1.1";
    public string Name { get; set; } = "My label";
    // Size of one individual label, in millimeters.
    public double WidthMm { get; set; } = 25;
    public double HeightMm { get; set; } = 15;
    public int Columns { get; set; } = 4;
    public double GapMm { get; set; } = 0.5;
    public double OuterMarginMm { get; set; } = 1;
    public double CornerRadiusMm { get; set; } = 1.5;
    public double MarginTopMm { get; set; } = 1;
    public double MarginBottomMm { get; set; } = 1;
    public double MarginLeftMm { get; set; } = 1;
    public double MarginRightMm { get; set; } = 1;
    public List<LabelElement> Elements { get; set; } = [];
}
