# PV LabelStudio – Architecture

## 1. Application approach

PV LabelStudio will be a Windows desktop application built with C# and WPF on .NET 8. The UI will follow the MVVM pattern so that screen layout, application state, and business logic remain separated.

## 2. Proposed layers

- **Presentation (WPF):** windows, pages, reusable controls, commands, and view models.
- **Application:** use cases for templates, products, importing data, and printing.
- **Domain:** label dimensions, label elements, product records, and template rules.
- **Infrastructure:** SQLite persistence, JSON files, Excel/CSV readers, image assets, and Windows printer integration.

## 3. Main modules

### Designer Engine
Owns the label canvas, element positioning, selection, resizing, alignment, and measurement conversion.

### Template Manager
Creates, loads, saves, and validates label templates. Templates will initially use JSON.

### Product Data
Stores product records and maps imported spreadsheet columns to label fields.

### Barcode Engine
Generates supported 1D barcodes and QR codes. The first implementation is planned around ZXing.Net.

### Printing Engine
Provides print preview, printer selection, page/label sizing, and batch printing through installed Windows printer drivers.

## 4. Measurement and rendering

- Store label dimensions and element positions in **millimeters**.
- Convert millimeters to WPF device-independent units for on-screen display.
- Convert measurements to printer output dimensions using the selected printer's capabilities and resolution.
- Keep screen rendering separate from print rendering to avoid treating a monitor preview as print-accurate output.

## 5. Initial printer strategy

The first release will use Windows-installed printer drivers. This supports a broad range of thermal printers without requiring a model-specific protocol implementation.

Direct printer languages such as ZPL, TSPL, or ESC/POS may be considered later, based on actual printer models and testing.

## 6. Quality principles

- Validate template dimensions and element data before saving or printing.
- Keep file and database operations behind services.
- Avoid hard-coding printer-specific assumptions in the designer.
- Add tests for unit conversion, template serialization, and barcode data validation.
