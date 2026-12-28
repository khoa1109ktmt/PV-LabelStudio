# PV LabelStudio

PV LabelStudio is a Windows desktop application for designing product labels and printing them on thermal label printers. It is built with C#, WPF, and .NET 8.

## Current development build

The first WPF application shell has been added to the repository. It currently provides:
- Main desktop window and initial designer layout
- Common editable label-size presets
- Custom width and height entry in millimeters
- Initial Citizen CL-E321 printer profile constants (203 DPI and 104 mm maximum print width)
- Illustrative label canvas preview
- GitHub Actions workflow for Windows x64 build and self-contained publish

**Important:** This is an early development shell, not a finished label-printing product. Text/image/barcode editing, real template serialization, printer-driver integration, print calibration, and physical printing are not implemented yet. The canvas is illustrative only and must not be used as a print-accurate preview.

## Common label-size presets

| Preset | Width × height | Typical use |
|---|---:|---|
| Small product | 30 × 20 mm | Small items and price labels |
| Compact product | 40 × 30 mm | Retail/product identification |
| General product | 50 × 30 mm | General-purpose product labels |
| Product + barcode | 50 × 40 mm | Product details and barcode |
| Medium product | 60 × 40 mm | Product information and stock |
| Wide product | 70 × 50 mm | Larger product descriptions |
| Shipping | 100 × 150 mm | Parcel and courier labels |

All preset dimensions are editable. Users will be able to save custom sizes in a later milestone.

## Confirmed printer: Citizen CL-E321

| Specification | Value |
|---|---:|
| Native resolution | 203 dpi (8 dots/mm) |
| Maximum print width | 104 mm |
| Media width range | 25–118 mm |
| Media sensing | Adjustable gap and reflective black mark |
| Print methods | Direct thermal and thermal transfer |

The application will initially use the installed Citizen Windows driver. Actual media size, gap, black-mark position, and calibration must be configured for the label roll being used. Media width is not the same as printable width.

## Technology

- WPF / .NET 8 / C#
- MVVM-oriented architecture
- ZXing.Net planned for barcode and QR generation
- ClosedXML planned for Excel import
- SQLite planned for local product data
- System.Text.Json planned for template files
- Windows printing APIs and Citizen driver planned for printing

## Repository structure

- src/PV.LabelStudio — WPF application
- tests/PV.LabelStudio.Tests — planned automated tests
- docs — architecture, development plan, and getting-started notes
- .github/workflows/windows-build.yml — Windows build and publish workflow

## Build and release

GitHub Actions builds the app on Windows and publishes a self-contained win-x64 executable. A workflow artifact is uploaded for successful builds. A GitHub Release will receive the executable when a release is published.

The executable has not yet been verified until the Windows Actions workflow completes successfully. Check the Actions tab before treating an artifact as a usable build.

## Documentation

- [Architecture](docs/Architecture.md)
- [Development Plan](docs/DevelopmentPlan.md)
- [Getting Started](docs/GettingStarted.md)

## License

No license has been selected yet. All rights reserved by the repository owner unless a license is added.
