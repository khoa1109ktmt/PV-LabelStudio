namespace PV.LabelStudio.Services;
public sealed class PrinterProfile
{
    public string Model => "Citizen CL-E321";
    public int Dpi => 203;
    public decimal MaximumPrintWidthMm => 104m;
    public decimal MinimumMediaWidthMm => 25m;
    public decimal MaximumMediaWidthMm => 118m;
    public int MillimetersToDots(decimal mm) => (int)Math.Round(mm * Dpi / 25.4m, MidpointRounding.AwayFromZero);
    public bool IsPrintableWidth(decimal widthMm) => widthMm > 0 && widthMm <= MaximumPrintWidthMm;
}
