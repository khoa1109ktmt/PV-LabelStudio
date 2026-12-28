# PV LabelStudio

**PV LabelStudio** is a Windows desktop application for designing product labels and printing them on thermal label printers.

The project is being developed with **C# / WPF / .NET 8** using an MVVM-oriented architecture.

## Planned features

- Visual label designer with drag-and-drop elements
- Custom label width and height in millimeters, plus reusable presets
- Adjustable top, bottom, left, and right margins
- Precise element positions and spacing in millimeters
- Import and place product images and logos (PNG, JPG, JPEG)
- Text, images/logos, and basic shapes
- 1D barcodes: Code 128, EAN-13, UPC-A
- QR code generation
- Save, open, and reuse label templates
- Product data management
- Excel and CSV import
- Batch label printing
- Print preview, printer selection, and printer settings
- Thermal printing through installed Windows printer drivers, starting with generic Citizen compatibility

## Thermal printer approach

The known printer brand is **Citizen**; the exact model has not yet been identified. The first version will use the Windows printer driver installed for the device instead of guessing a model-specific command language or DPI. Printer-specific calibration and media options will be implemented according to the capabilities exposed by the selected driver and verified hardware.

## Technology

| Area | Technology |
|---|---|
| Desktop UI | WPF, .NET 8 |
| Language | C# |
| Architecture | MVVM |
| Barcode / QR | ZXing.Net |
| Excel | ClosedXML |
| Local database | SQLite |
| Template format | System.Text.Json |
| Printing | Windows printing APIs / printer drivers |

## Repository layout

```text
PV-LabelStudio/
├── src/
│   └── PV.LabelStudio/
├── tests/
│   └── PV.LabelStudio.Tests/
├── docs/
│   ├── Architecture.md
│   └── DevelopmentPlan.md
├── .gitignore
└── README.md
```

## Development status

The repository currently contains the initial project documentation and structure plan. The WPF solution and application code will be added in the next development step.

See [Development Plan](docs/DevelopmentPlan.md) and [Architecture](docs/Architecture.md).

## Getting started

Prerequisites for development:

- Windows 10 or Windows 11
- Visual Studio 2022
- .NET 8 SDK
- Git (optional if using GitHub Desktop)

The first milestone is to create and run the WPF .NET 8 application shell.

## License

No license has been selected yet. All rights reserved by the repository owner unless a license is added.
