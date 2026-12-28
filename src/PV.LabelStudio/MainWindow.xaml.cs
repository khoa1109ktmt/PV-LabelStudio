using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Printing;
using ZXing;
using ZXing.Common;
using System.Windows.Shapes;
using Microsoft.Win32;
using PV.LabelStudio.Models;
using PV.LabelStudio.Services;

namespace PV.LabelStudio;

public partial class MainWindow : Window
{
    private const double DipPerMm = 96.0 / 25.4;
    private readonly LabelPresetService _presetService = new();
    private readonly PrinterProfile _printerProfile = new();
    private readonly TemplateService _templateService = new();
    private LabelDocument _document = new();
    private LabelElement? _selected;
    private Point _dragStart;
    private double _elementStartX;
    private double _elementStartY;
    private bool _isDragging;
    private FrameworkElement? _dragVisual;
    private bool _loadingProperties;
    private TextBox? _inlineEditor;
    private LabelElement? _editingElement;

    public MainWindow()
    {
        InitializeComponent();
        AppVersionText.Text = $"v{new GitHubUpdateService().GetCurrentVersion()}";
        PresetCombo.ItemsSource = _presetService.GetDefaults();
        PresetCombo.SelectedIndex = -1;
        WidthBox.Text = "25";
        HeightBox.Text = "15";
        ColumnsBox.Text = "4";
        GapBox.Text = "0.5";
        MarginBox.Text = "1";
        _document.WidthMm = 25;
        _document.HeightMm = 15;
        _document.Columns = 4;
        _document.GapMm = 0.5;
        _document.OuterMarginMm = 1;
        ApplyDimensions(false);
    }

    private void PresetCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PresetCombo.SelectedItem is not LabelPreset preset || WidthBox is null) return;
        WidthBox.Text = preset.WidthMm.ToString(CultureInfo.InvariantCulture);
        HeightBox.Text = preset.HeightMm.ToString(CultureInfo.InvariantCulture);
        ApplyDimensions(false);
    }

    private void ApplyDimensions_Click(object sender, RoutedEventArgs e) => ApplyDimensions(true);

    private void ApplyDimensions(bool showErrors)
    {
        if (!TryReadDimensions(out var width, out var height)) return;
        if (!int.TryParse(ColumnsBox.Text, out var columns) || columns < 1 || columns > 4 ||
            !TryNumber(GapBox.Text, out var gap) || gap < 0 ||
            !TryNumber(MarginBox.Text, out var margin) || margin < 0)
        {
            if (showErrors) MessageBox.Show("Columns must be 1–4. Gap and outer margin must be zero or greater.", "Invalid layout", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var totalWidth = (double)(columns * width) + (columns - 1) * gap + 2 * margin;
        var totalHeight = (double)height + 2 * margin;
        if (!_printerProfile.IsPrintableWidth((decimal)totalWidth))
        {
            if (showErrors) MessageBox.Show($"The complete row is {totalWidth:0.##} mm wide, exceeding the Citizen CL-E321 104 mm print-width limit. Reduce the gap, margins, label width or columns.", "Layout too wide", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _document.WidthMm = (double)width;
        _document.HeightMm = (double)height;
        _document.Columns = columns;
        _document.GapMm = gap;
        _document.OuterMarginMm = margin;
        DesignCanvas.Width = totalWidth * DipPerMm;
        DesignCanvas.Height = totalHeight * DipPerMm;
        CanvasSizeText.Text = $"{totalWidth:0.##} × {totalHeight:0.##} mm · {columns} labels";
        RenderElements();
        StatusText.Text = $"Roll layout: {columns} × {width:0.##} × {height:0.##} mm";
    }

    private bool TryReadDimensions(out decimal width, out decimal height)
    {
        if (decimal.TryParse(WidthBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out width) &&
            decimal.TryParse(HeightBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out height) &&
            width > 0 && height > 0 && height <= 1000) return true;
        width = height = 0;
        if (IsLoaded) MessageBox.Show("Enter positive label dimensions in millimeters. Height limit: 1000 mm.", "Invalid dimensions", MessageBoxButton.OK, MessageBoxImage.Warning);
        return false;
    }

    private void AddText_Click(object sender, RoutedEventArgs e)
    {
        var item = new LabelElement { Type = LabelElementType.Text, Text = "Double-click properties to edit", Xmm = _document.OuterMarginMm + 2, Ymm = _document.OuterMarginMm + 2, WidthMm = Math.Max(8, _document.WidthMm - 4), HeightMm = 7, FontSizePt = 10 };
        _document.Elements.Add(item);
        RenderElements();
        SelectElement(item);
    }

    private void AddRectangle_Click(object sender, RoutedEventArgs e)
    {
        var item = new LabelElement { Type = LabelElementType.Rectangle, Xmm = _document.OuterMarginMm + 2, Ymm = _document.OuterMarginMm + 2, WidthMm = Math.Min(20, _document.WidthMm - 4), HeightMm = Math.Min(10, _document.HeightMm - 4) };
        _document.Elements.Add(item);
        RenderElements();
        SelectElement(item);
    }

    private void AddBarcode_Click(object sender, RoutedEventArgs e) => AddCodeElement(LabelElementType.Barcode, "1234567890");

    private void AddQrCode_Click(object sender, RoutedEventArgs e) => AddCodeElement(LabelElementType.QrCode, "https://example.com");

    private void AddCodeElement(LabelElementType type, string value)
    {
        var item = new LabelElement { Type = type, Text = value, Xmm = _document.OuterMarginMm + 2, Ymm = _document.OuterMarginMm + 2, WidthMm = Math.Min(type == LabelElementType.Barcode ? 20 : 10, _document.WidthMm - 4), HeightMm = Math.Min(type == LabelElementType.Barcode ? 12 : 18, _document.HeightMm - 4) };
        _document.Elements.Add(item);
        RenderElements();
        SelectElement(item);
    }

    private void AddLine_Click(object sender, RoutedEventArgs e)
    {
        var item = new LabelElement { Type = LabelElementType.Line, Xmm = _document.OuterMarginMm + 2, Ymm = _document.OuterMarginMm + 2, WidthMm = Math.Max(8, _document.WidthMm - 4), HeightMm = 0.5, StrokeWidth = 0.25 };
        _document.Elements.Add(item);
        RenderElements();
        SelectElement(item);
    }

    private void RenderElements()
    {
        DesignCanvas.Children.Clear();
        var radius = _document.CornerRadiusMm * DipPerMm;
        for (var i = 0; i < _document.Columns; i++)
        {
            var label = new Border
            {
                Width = _document.WidthMm * DipPerMm,
                Height = _document.HeightMm * DipPerMm,
                CornerRadius = new CornerRadius(radius),
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(180, 185, 192)),
                BorderThickness = new Thickness(Math.Max(0.5, 0.18 * DipPerMm)),
                IsHitTestVisible = false
            };
            Canvas.SetLeft(label, (_document.OuterMarginMm + i * (_document.WidthMm + _document.GapMm)) * DipPerMm);
            Canvas.SetTop(label, _document.OuterMarginMm * DipPerMm);
            DesignCanvas.Children.Add(label);
        }

        foreach (var item in _document.Elements)
        {
            FrameworkElement content;
            if (item.Type == LabelElementType.Text)
            {
                content = new TextBlock
                {
                    Text = item.Text,
                    Foreground = Brushes.Black,
                    FontSize = Math.Max(4, item.FontSizePt * 96 / 72),
                    FontWeight = item.Bold ? FontWeights.Bold : FontWeights.Normal,
                    TextWrapping = TextWrapping.Wrap,
                    TextAlignment = ParseAlignment(item.Alignment),
                    VerticalAlignment = VerticalAlignment.Center
                };
            }
            else if (item.Type is LabelElementType.Barcode or LabelElementType.QrCode)
            {
                content = new Image { Source = CreateCodeBitmap(item), Stretch = Stretch.Fill };
            }
            else if (item.Type == LabelElementType.Rectangle)
            {
                content = new Border
                {
                    Background = Brushes.Transparent,
                    BorderBrush = Brushes.Black,
                    BorderThickness = new Thickness(Math.Max(1, item.StrokeWidth * DipPerMm))
                };
            }
            else
            {
                // A larger transparent hit target makes thin lines easy to select.
                content = new Border
                {
                    Background = Brushes.Black,
                    Height = Math.Max(1, item.StrokeWidth * DipPerMm),
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };
            }

            var width = Math.Max(1, item.WidthMm * DipPerMm);
            var contentHeight = item.Type == LabelElementType.Line
                ? Math.Max(1, item.StrokeWidth * DipPerMm)
                : Math.Max(1, item.HeightMm * DipPerMm);
            var hitHeight = item.Type == LabelElementType.Line ? Math.Max(8, contentHeight) : contentHeight;
            content.Width = width;
            content.Height = contentHeight;

            var wrapper = new Grid
            {
                Width = width,
                Height = hitHeight,
                Background = Brushes.Transparent,
                Tag = item,
                Cursor = Cursors.SizeAll
            };
            wrapper.Children.Add(content);

            if (_selected?.Id == item.Id)
            {
                wrapper.Children.Add(new Border
                {
                    BorderBrush = Brushes.OrangeRed,
                    BorderThickness = new Thickness(1),
                    IsHitTestVisible = false
                });

                var grip = new Thumb
                {
                    Width = 10,
                    Height = 10,
                    Background = Brushes.OrangeRed,
                    BorderBrush = Brushes.White,
                    BorderThickness = new Thickness(1),
                    Cursor = Cursors.SizeNWSE,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    ToolTip = "Drag to resize"
                };
                grip.DragCompleted += (_, _) =>
                {
                    // Regenerate barcode/QR pixels at their final dimensions.
                    RenderElements();
                    LoadSelectedProperties();
                    StatusText.Text = "Element resized";
                };
                grip.DragDelta += (_, e) =>
                {
                    var maxWidth = Math.Max(1, DesignCanvas.Width - Canvas.GetLeft(wrapper));
                    var maxHeight = Math.Max(1, DesignCanvas.Height - Canvas.GetTop(wrapper));
                    var oldHeight = Math.Max(1, wrapper.Height);
                    var newWidth = Math.Clamp(wrapper.Width + e.HorizontalChange, 8, maxWidth);
                    var newHeight = Math.Clamp(wrapper.Height + e.VerticalChange, 8, maxHeight);

                    // Keep QR codes square to avoid distorting their modules.
                    if (item.Type == LabelElementType.QrCode)
                    {
                        var side = Math.Clamp(Math.Min(newWidth, newHeight), 8, Math.Min(maxWidth, maxHeight));
                        newWidth = side;
                        newHeight = side;
                    }

                    wrapper.Width = newWidth;
                    content.Width = newWidth;
                    item.WidthMm = newWidth / DipPerMm;
                    if (item.Type != LabelElementType.Line)
                    {
                        wrapper.Height = newHeight;
                        content.Height = newHeight;
                        item.HeightMm = newHeight / DipPerMm;

                        // Scale the actual font size along with the text object's height.
                        if (item.Type == LabelElementType.Text)
                        {
                            item.FontSizePt = Math.Clamp(item.FontSizePt * (newHeight / oldHeight), 4, 96);
                            if (content is TextBlock textBlock)
                                textBlock.FontSize = Math.Max(4, item.FontSizePt * 96 / 72);
                        }
                    }
                    else
                    {
                        // A line remains visually thin; dragging its corner changes its length.
                        item.HeightMm = Math.Max(0.2, item.HeightMm);
                    }
                };
                wrapper.Children.Add(grip);
            }

            wrapper.MouseLeftButtonDown += Element_MouseLeftButtonDown;
            wrapper.MouseMove += Element_MouseMove;
            wrapper.MouseLeftButtonUp += Element_MouseLeftButtonUp;
            Canvas.SetLeft(wrapper, item.Xmm * DipPerMm);
            Canvas.SetTop(wrapper, item.Ymm * DipPerMm - (item.Type == LabelElementType.Line ? (hitHeight - contentHeight) / 2 : 0));
            DesignCanvas.Children.Add(wrapper);
        }
    }

    private static BitmapSource CreateCodeBitmap(LabelElement item)
    {
        var format = item.Type == LabelElementType.QrCode ? BarcodeFormat.QR_CODE : BarcodeFormat.CODE_128;
        var writer = new BarcodeWriterPixelData
        {
            Format = format,
            Options = new EncodingOptions
            {
                Width = Math.Clamp((int)(item.WidthMm * 8), 64, 1600),
                Height = Math.Clamp((int)(item.HeightMm * 8), 48, 1200),
                Margin = item.Type == LabelElementType.QrCode ? 1 : 2,
                PureBarcode = item.Type == LabelElementType.Barcode
            }
        };
        var pixels = writer.Write(string.IsNullOrWhiteSpace(item.Text) ? " " : item.Text);
        return BitmapSource.Create(pixels.Width, pixels.Height, 96, 96, PixelFormats.Bgra32, null, pixels.Pixels, pixels.Width * 4);
    }

    private static TextAlignment ParseAlignment(string value) => value switch
    {
        "Center" => TextAlignment.Center,
        "Right" => TextAlignment.Right,
        _ => TextAlignment.Left
    };

    private void Element_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement visual || visual.Tag is not LabelElement item) return;
        if (e.ClickCount >= 2 && item.Type == LabelElementType.Text)
        {
            SelectElement(item);
            BeginInlineTextEdit(item);
            e.Handled = true;
            return;
        }
        SelectElement(item);
        _dragVisual = DesignCanvas.Children.OfType<FrameworkElement>()
            .FirstOrDefault(x => x.Tag is LabelElement tagged && tagged.Id == item.Id);
        if (_dragVisual is null) return;
        _dragStart = e.GetPosition(DesignCanvas);
        _elementStartX = item.Xmm;
        _elementStartY = item.Ymm;
        _isDragging = true;
        _dragVisual.CaptureMouse();
        e.Handled = true;
    }


    private void BeginInlineTextEdit(LabelElement item)
    {
        if (_inlineEditor is not null) CommitInlineTextEdit();
        _editingElement = item;
        var editor = new TextBox
        {
            Text = item.Text,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            FontSize = Math.Max(4, item.FontSizePt * 96 / 72),
            FontWeight = item.Bold ? FontWeights.Bold : FontWeights.Normal,
            TextAlignment = ParseAlignment(item.Alignment),
            Foreground = Brushes.Black,
            Background = Brushes.White,
            BorderBrush = Brushes.OrangeRed,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(2),
            Width = Math.Max(24, item.WidthMm * DipPerMm),
            Height = Math.Max(22, item.HeightMm * DipPerMm),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        editor.KeyDown += InlineEditor_KeyDown;
        editor.LostKeyboardFocus += InlineEditor_LostKeyboardFocus;
        _inlineEditor = editor;
        Canvas.SetLeft(editor, item.Xmm * DipPerMm);
        Canvas.SetTop(editor, item.Ymm * DipPerMm);
        Panel.SetZIndex(editor, 1000);
        DesignCanvas.Children.Add(editor);
        editor.Focus();
        editor.SelectAll();
        StatusText.Text = "Editing text · Ctrl+Enter to apply, Esc to cancel";
    }

    private void InlineEditor_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
        {
            CommitInlineTextEdit();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            CancelInlineTextEdit();
            e.Handled = true;
        }
    }

    private void InlineEditor_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (_inlineEditor is not null) CommitInlineTextEdit();
    }

    private void CommitInlineTextEdit()
    {
        if (_inlineEditor is null) return;
        var editor = _inlineEditor;
        var item = _editingElement;
        _inlineEditor = null;
        _editingElement = null;
        editor.LostKeyboardFocus -= InlineEditor_LostKeyboardFocus;
        if (item is not null) item.Text = editor.Text;
        DesignCanvas.Children.Remove(editor);
        RenderElements();
        LoadSelectedProperties();
        StatusText.Text = "Text updated";
    }

    private void CancelInlineTextEdit()
    {
        if (_inlineEditor is null) return;
        var editor = _inlineEditor;
        _inlineEditor = null;
        _editingElement = null;
        editor.LostKeyboardFocus -= InlineEditor_LostKeyboardFocus;
        DesignCanvas.Children.Remove(editor);
        RenderElements();
        LoadSelectedProperties();
        StatusText.Text = "Text edit cancelled";
    }

    private void Element_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging || e.LeftButton != MouseButtonState.Pressed || _selected is null) return;
        var point = e.GetPosition(DesignCanvas);
        _selected.Xmm = Math.Clamp(Math.Round((_elementStartX + (point.X - _dragStart.X) / DipPerMm) * 2) / 2, 0, Math.Max(0, (DesignCanvas.Width / DipPerMm) - _selected.WidthMm));
        _selected.Ymm = Math.Clamp(Math.Round((_elementStartY + (point.Y - _dragStart.Y) / DipPerMm) * 2) / 2, 0, Math.Max(0, (DesignCanvas.Height / DipPerMm) - _selected.HeightMm));
        if (_dragVisual is not null)
        {
            Canvas.SetLeft(_dragVisual, _selected.Xmm * DipPerMm);
            Canvas.SetTop(_dragVisual, _selected.Ymm * DipPerMm - (_selected.Type == LabelElementType.Line ? (Math.Max(8, _selected.StrokeWidth * DipPerMm) - Math.Max(1, _selected.StrokeWidth * DipPerMm)) / 2 : 0));
        }
        LoadSelectedProperties();
    }

    private void Element_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        _isDragging = false;
        _dragVisual?.ReleaseMouseCapture();
        _dragVisual = null;
        StatusText.Text = "Element repositioned";
    }

    private void SelectElement(LabelElement item)
    {
        _selected = item;
        RenderElements();
        LoadSelectedProperties();
        StatusText.Text = $"{item.Type} selected";
    }

    private void LoadSelectedProperties()
    {
        _loadingProperties = true;
        var item = _selected;
        ElementTextBox.Text = item?.Text ?? "";
        XBox.Text = item?.Xmm.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        YBox.Text = item?.Ymm.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        ElementWidthBox.Text = item?.WidthMm.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        ElementHeightBox.Text = item?.HeightMm.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        FontSizeBox.Text = item?.FontSizePt.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        BoldCheck.IsChecked = item?.Bold ?? false;
        AlignmentCombo.SelectedValue = item?.Alignment ?? "Left";
        _loadingProperties = false;
    }

    private void ApplyElementProperties_Click(object sender, RoutedEventArgs e)
    {
        if (_loadingProperties || _selected is null) return;
        if (!TryNumber(XBox.Text, out var x) || !TryNumber(YBox.Text, out var y) ||
            !TryNumber(ElementWidthBox.Text, out var width) || !TryNumber(ElementHeightBox.Text, out var height) ||
            !TryNumber(FontSizeBox.Text, out var fontSize) || width <= 0 || height <= 0 || fontSize <= 0)
        {
            MessageBox.Show("Enter valid positive values for position, size and font size.", "Invalid properties", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _selected.Text = ElementTextBox.Text;
        _selected.Xmm = Math.Clamp(x, 0, Math.Max(0, DesignCanvas.Width / DipPerMm - 0.5));
        _selected.Ymm = Math.Clamp(y, 0, Math.Max(0, DesignCanvas.Height / DipPerMm - 0.5));
        _selected.WidthMm = Math.Min(width, _document.WidthMm - _selected.Xmm);
        _selected.HeightMm = Math.Min(height, _document.HeightMm - _selected.Ymm);
        _selected.FontSizePt = fontSize;
        _selected.Bold = BoldCheck.IsChecked == true;
        _selected.Alignment = AlignmentCombo.SelectedValue?.ToString() ?? "Left";
        RenderElements();
        LoadSelectedProperties();
        StatusText.Text = "Element properties applied";
    }

    private static bool TryNumber(string value, out double result) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) && double.IsFinite(result);

    private void Duplicate_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        var copy = new LabelElement
        {
            Type = _selected.Type, Text = _selected.Text,
            Xmm = Math.Min(DesignCanvas.Width / DipPerMm - _selected.WidthMm, _selected.Xmm + 2),
            Ymm = Math.Min(DesignCanvas.Height / DipPerMm - _selected.HeightMm, _selected.Ymm + 2),
            WidthMm = _selected.WidthMm, HeightMm = _selected.HeightMm,
            FontSizePt = _selected.FontSizePt, Bold = _selected.Bold,
            Alignment = _selected.Alignment, StrokeWidth = _selected.StrokeWidth
        };
        _document.Elements.Add(copy);
        SelectElement(copy);
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        _document.Elements.Remove(_selected);
        _selected = null;
        RenderElements();
        LoadSelectedProperties();
        StatusText.Text = "Element deleted";
    }

    private void NewLabel_Click(object sender, RoutedEventArgs e)
    {
        _document = new LabelDocument { WidthMm = 25, HeightMm = 15, Columns = 4, GapMm = 0.5, OuterMarginMm = 1 };
        _selected = null;
        PresetCombo.SelectedIndex = -1;
        WidthBox.Text = "25";
        HeightBox.Text = "15";
        ColumnsBox.Text = "4";
        GapBox.Text = "0.5";
        MarginBox.Text = "1";
        ApplyDimensions(false);
        RenderElements();
        LoadSelectedProperties();
        StatusText.Text = "New four-up 25 × 15 mm roll";
    }

    private void OpenTemplate_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "PV LabelStudio template (*.json)|*.json" };
        if (dialog.ShowDialog() != true) return;
        try
        {
            _document = _templateService.Load(dialog.FileName);
            _selected = null;
            WidthBox.Text = _document.WidthMm.ToString(CultureInfo.InvariantCulture);
            HeightBox.Text = _document.HeightMm.ToString(CultureInfo.InvariantCulture);
            ColumnsBox.Text = _document.Columns.ToString(CultureInfo.InvariantCulture);
            GapBox.Text = _document.GapMm.ToString(CultureInfo.InvariantCulture);
            MarginBox.Text = _document.OuterMarginMm.ToString(CultureInfo.InvariantCulture);
            ApplyDimensions(false);
            RenderElements();
            LoadSelectedProperties();
            StatusText.Text = $"Opened {System.IO.Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not open template: {ex.Message}", "Open template", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void PrintLabel_Click(object sender, RoutedEventArgs e)
    {
        var previousSelection = _selected;
        try
        {
            _selected = null;
            RenderElements();
            var dialog = new PrintDialog();
            if (dialog.ShowDialog() != true) return;
            var pageWidth = DesignCanvas.Width;
            var pageHeight = DesignCanvas.Height;
            dialog.PrintTicket ??= new PrintTicket();
            dialog.PrintTicket.PageMediaSize = new PageMediaSize(pageWidth, pageHeight);
            dialog.PrintTicket.PageScalingFactor = 100;
            // The gray canvas background is only a design aid; print the label stock as white.
            DesignCanvas.Background = Brushes.White;
            dialog.PrintVisual(DesignCanvas, $"PV LabelStudio - {_document.Name}");
            StatusText.Text = "Four-up print job sent. Verify the first row dimensions and feed alignment before batch printing.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not print label: {ex.Message}", "Print label", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _selected = previousSelection;
            DesignCanvas.Background = new SolidColorBrush(Color.FromRgb(221, 225, 230));
            RenderElements();
        }
    }

    private void MinimizeWindow_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void MaximizeWindow_Click(object sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void CloseWindow_Click(object sender, RoutedEventArgs e) => Close();

    private async void CheckUpdates_Click(object sender, RoutedEventArgs e)
    {
        var updateButton = sender as Button;
        if (updateButton is not null) updateButton.IsEnabled = false;
        try
        {
            StatusText.Text = "Checking GitHub for updates...";
            var updater = new GitHubUpdateService();
            var currentVersion = updater.GetCurrentVersion();
            AppVersionText.Text = $"v{currentVersion}";
            var update = await updater.CheckForUpdateAsync();

            if (update is null)
            {
                StatusText.Text = "You are using the latest version.";
                MessageBox.Show($"PV LabelStudio v{currentVersion} is already up to date.", "No updates available", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var answer = MessageBox.Show(
                $"A new version is available: v{update.Version}\nCurrent version: v{currentVersion}\n\nUpdate now? The app will close and restart automatically.",
                "PV LabelStudio update",
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);

            if (answer != MessageBoxResult.Yes)
            {
                StatusText.Text = "Update postponed.";
                return;
            }

            StatusText.Text = "Downloading update...";
            await updater.DownloadAndStartUpdateAsync(update);
            StatusText.Text = "Restarting to install update...";
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            StatusText.Text = "Update check failed.";
            MessageBox.Show($"Could not update PV LabelStudio.\n\n{ex.Message}\n\nPlease check your internet connection or visit the GitHub Releases page.", "Update failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            if (updateButton is not null) updateButton.IsEnabled = true;
        }
    }

    private void SaveTemplate_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "PV LabelStudio template (*.json)|*.json", FileName = "MyLabel.json" };
        if (dialog.ShowDialog() != true) return;
        try
        {
            _document.Name = System.IO.Path.GetFileNameWithoutExtension(dialog.FileName);
            _templateService.Save(_document, dialog.FileName);
            StatusText.Text = "Template saved";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not save template: {ex.Message}", "Save template", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}