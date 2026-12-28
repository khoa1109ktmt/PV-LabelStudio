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

### Image and Layout Engine
Supports importing image assets (PNG, JPG, JPEG), preserving aspect ratio, resizing, positioning, and arranging images with text, barcodes, and shapes. Every element has precise X/Y position and width/height values. The designer will provide margins, spacing, alignment, and optional snap/grid helpers.

### Printing Engine
Provides print preview, printer selection, page/label sizing, printer capability checks, and batch printing through installed Windows printer drivers.

## 4. Measurement and rendering

- Store label dimensions and element positions in **millimeters**.
- Support custom label width and height, plus reusable size presets.
- Support configurable top, bottom, left, and right safe margins.
- Support exact element spacing and coordinates in millimeters.
- Convert millimeters to WPF device-independent units for on-screen display.
- Convert measurements to printer output dimensions using the selected printer's capabilities and resolution (DPI).
- Keep screen rendering separate from print rendering to avoid treating a monitor preview as print-accurate output.
- Clip or warn about elements placed outside the physical label boundary.

## 5. Thermal printer strategy

The user's printer brand is **Citizen**, but the exact model is not yet known. Therefore, the first implementation must not assume a specific Citizen command language or DPI.

- Start with printers installed in Windows and their official/installed driver, using the Windows print subsystem.
- Read the selected printer's reported capabilities where possible (printable area, resolution, paper sizes, orientation).
- Allow the user to select a custom label size and configure media tracking where the driver exposes those options.
- Account for roll labels, continuous media, and die-cut labels with gaps; expose gap/stock settings only when supported by the driver or a verified device integration.
- Provide print preview, a one-label test print, and calibration controls for horizontal/vertical offset and feed alignment.
- Avoid scaling the finished label unexpectedly; preserve physical dimensions and make scaling behavior explicit.
- Keep thermal-friendly output in mind: crisp black-and-white output, predictable barcode sizing, and no dependence on color printing.

Do not send raw ZPL, TSPL, or ESC/POS commands to a Citizen printer until its exact model and supported printer language have been confirmed. Direct printer-language support can be added later for verified models; it must not be guessed from the brand alone.

## 6. Quality principles

- Validate template dimensions and element data before saving or printing.
- Keep file and database operations behind services.
- Avoid hard-coding printer-specific assumptions in the designer.
- Add tests for unit conversion, template serialization, barcode data validation, and print-layout boundaries.
- Verify physical output on the user's actual printer before declaring printer-specific support complete.
