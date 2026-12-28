# PV LabelStudio

**PV LabelStudio** is a Windows desktop application for designing product labels and printing them on thermal label printers.

The project is being developed with **C# / WPF / .NET 8** using an MVVM-oriented architecture.

## Planned features

- Visual label designer with drag-and-drop elements
- Common editable label-size presets and custom width/height in millimeters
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
- Thermal printing profile for the Citizen CL-E321

## Common label-size presets

The designer will include these editable starting sizes:

| Preset | Width × height | Typical use |
|---|---:|---|
| Small product | 30 × 20 mm | Small items and price labels |
| Compact product | 40 × 30 mm | Retail/product identification |
| General product | 50 × 30 mm | General-purpose product labels |
| Product + barcode | 50 × 40 mm | Product details and barcode |
| Medium product | 60 × 40 mm | Product information and stock |
| Wide product | 70 × 50 mm | Larger product descriptions |
| Shipping | 100 × 150 mm | Parcel and courier labels |

These are common starting points only. Users can change every size, create custom presets, and set the actual label-roll gap/black-mark parameters for their media.

## Confirmed printer: Citizen CL-E321

The project is being tailored to the Citizen CL-E321 using manufacturer-published specifications:

| Specification | CL-E321 |
|---|---:|
| Native print resolution | 203 dpi (8 dots/mm) |
| Maximum print width | 104 mm |
| Media width range | 25–118 mm |
| Print methods | Direct thermal and thermal transfer |
| Media sensing | Adjustable gap and reflective black mark |
| Interfaces | USB, RS-232, Ethernet |
| Printer emulations | Zebra ZPL2, Datamax DMX, Eltron EPL2 |

Important: the maximum media width (118 mm) is not the printable width (104 mm). Label-stock gap length and label dimensions depend on the roll being used and must be configured/calibrated.

The first printing implementation will use the installed Citizen Windows driver. An optional direct ZPL2/Datamax backend may be considered after validation with the actual printer configuration.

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
| Printing | Windows printing APIs / Citizen driver |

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

The repository currently contains project documentation and the implementation plan. The WPF solution and application code will be added in the next development step.

See [Development Plan](docs/DevelopmentPlan.md) and [Architecture](docs/Architecture.md).

## Getting started

Prerequisites for development:

- Windows 10 or Windows 11
- Visual Studio 2022
- .NET 8 SDK
- Git (optional if using GitHub Desktop)

The release goal is a Windows x64 self-contained package so end users can download and run the application without separately installing the .NET runtime.

## License

No license has been selected yet. All rights reserved by the repository owner unless a license is added.
