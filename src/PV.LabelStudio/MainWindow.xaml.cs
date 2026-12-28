using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using PV.LabelStudio.Models;
using PV.LabelStudio.Services;

namespace PV.LabelStudio;

public partial class MainWindow : Window
{
    private readonly LabelPresetService _presetService = new();
    private readonly PrinterProfile _printerProfile = new();

    public MainWindow()
    {
        InitializeComponent();
        PresetCombo.ItemsSource = _presetService.GetDefaults();
        PresetCombo.SelectedIndex = 2;
    }

    private void PresetCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PresetCombo.SelectedItem is not LabelPreset preset || WidthBox is null) return;
        WidthBox.Text = preset.WidthMm.ToString(CultureInfo.InvariantCulture);
        HeightBox.Text = preset.HeightMm.ToString(CultureInfo.InvariantCulture);
        UpdateCanvasLabel(preset.WidthMm, preset.HeightMm);
    }

    private void ApplyDimensions_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadDimensions(out var width, out var height)) return;
        if (!_printerProfile.IsPrintableWidth(width))
        {
            MessageBox.Show($"Printable width must be greater than 0 and no more than {_printerProfile.MaximumPrintWidthMm} mm for Citizen CL-E321.", "Invalid label width", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        UpdateCanvasLabel(width, height);
        StatusText.Text = $"Applied {width:0.##} × {height:0.##} mm";
    }

    private bool TryReadDimensions(out decimal width, out decimal height)
    {
        var culture = CultureInfo.InvariantCulture;
        if (decimal.TryParse(WidthBox.Text, NumberStyles.Number, culture, out width) &&
            decimal.TryParse(HeightBox.Text, NumberStyles.Number, culture, out height) &&
            width > 0 && height > 0 && height <= 300) return true;

        MessageBox.Show("Enter positive dimensions in millimeters. This starter build supports heights up to 300 mm.", "Invalid dimensions", MessageBoxButton.OK, MessageBoxImage.Warning);
        width = height = 0;
        return false;
    }

    private void UpdateCanvasLabel(decimal width, decimal height)
    {
        LabelSurface.Width = (double)width * 10;
        LabelSurface.Height = (double)height * 10;
        CanvasSizeText.Text = $"{width:0.##} × {height:0.##} mm";
    }

    private void NewLabel_Click(object sender, RoutedEventArgs e)
    {
        PresetCombo.SelectedIndex = 2;
        StatusText.Text = "New 50 × 30 mm label";
    }

    private void OpenTemplate_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "PV LabelStudio template (*.json)|*.json|All files (*.*)|*.*" };
        if (dialog.ShowDialog() == true)
            MessageBox.Show("Template loading will be implemented in the template milestone.", "Not available yet", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void SaveTemplate_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "PV LabelStudio template (*.json)|*.json", FileName = "MyLabel.json" };
        if (dialog.ShowDialog() == true)
            MessageBox.Show("Template saving will be implemented in the template milestone.", "Not available yet", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ComingSoon_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("This design tool is planned for the next designer milestone.", "PV LabelStudio", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
