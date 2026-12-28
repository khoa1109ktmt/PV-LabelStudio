namespace PV.LabelStudio.Models;

public enum LabelElementType
{
    Text,
    Rectangle,
    Line,
    Barcode,
    QrCode
}

public sealed class LabelElement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public LabelElementType Type { get; set; } = LabelElementType.Text;
    public string Text { get; set; } = "New text";
    public double Xmm { get; set; } = 2;
    public double Ymm { get; set; } = 2;
    public double WidthMm { get; set; } = 25;
    public double HeightMm { get; set; } = 6;
    public double FontSizePt { get; set; } = 10;
    public bool Bold { get; set; }
    public string Alignment { get; set; } = "Left";
    public double StrokeWidth { get; set; } = 0.25;
}
