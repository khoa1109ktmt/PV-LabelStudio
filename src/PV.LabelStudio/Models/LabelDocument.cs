namespace PV.LabelStudio.Models;

public sealed class LabelDocument
{
    public string FormatVersion { get; set; } = "1.0";
    public string Name { get; set; } = "My label";
    public double WidthMm { get; set; } = 50;
    public double HeightMm { get; set; } = 30;
    public double MarginTopMm { get; set; } = 1;
    public double MarginBottomMm { get; set; } = 1;
    public double MarginLeftMm { get; set; } = 1;
    public double MarginRightMm { get; set; } = 1;
    public List<LabelElement> Elements { get; set; } = [];
}
