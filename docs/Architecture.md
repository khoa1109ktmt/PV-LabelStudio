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
Provides print preview, printer selection, page/label sizing, printer capability checks, and batch printing.

## 4. Common label-size presets

Provide useful starting presets for common retail, product, asset, and shipping labels. These are convenience presets only; every dimension remains editable and users can save their own sizes.

| Preset | Width × height | Typical use |
|---|---:|---|
| Small product | 30 × 20 mm | Small items, price labels |
| Compact product | 40 × 30 mm | Retail/product identification |
| General product | 50 × 30 mm | Common product labels |
| Product / barcode | 50 ×  label height   40 mm | Product details and barcode |
| Medium product | 60 × 40 mm | Product information, stock labels |
| Wide product | 70 × 50 mm | Larger product descriptions |
| Shipping | 100 × 150 mm | Parcel and courier labels |

The preset list is not a restriction. The user can enter any supported width and height within the selected printer's printable limits. Orientation can be changed, and custom presets can be saved.

## 5. Measurement and rendering

- Store label dimensions and element positions in **millimeters**.
- Support custom label width and height, plus reusable size presets.
- Support configurable top, bottom, left, and right safe margins.
- Support exact element spacing and coordinates in millimeters.
- Convert millimeters to WPF device-independent units for on-screen display.
- Convert measurements to printer dots using the selected printer resolution.
- Keep screen rendering separate from print rendering to avoid treating a monitor preview as print-accurate output.
- Clip or warn about elements placed outside the physical label boundary.
- Make print scaling explicit; default to 100% physical size rather than fit-to-page.

## 6. Known printer profile: Citizen CL-E321

The confirmed device is **Citizen CL-E321**. The initial printer profile will use these manufacturer specifications:

- Print resolution: **203 dpi (8 dots/mm)**.
- Maximum print width: **104 mm**.
- Media width range: **25–118 mm**.
- Print methods: direct thermal and thermal transfer.
- Media support: roll and fanfold; die-cut, continuous, and perforated media.
- Media sensing: adjustable gap sensor and reflective black-mark sensor.
- Standard interfaces: USB, RS-232, and 10/100 Ethernet.
- Printer emulations include Zebra ZPL2, Datamax DMX, and Eltron EPL2.

Implementation rules:

1. First use the installed Citizen Windows driver and Windows print subsystem. Enumerate the installed printer and query its reported capabilities rather than assuming every driver exposes identical settings.
2. Provide a CL-E321 printer profile with 203 dpi as its documented native resolution. If the driver reports a different active setting, show the driver-reported value and warn about a mismatch.
3. Enforce a maximum printable width of 104 mm for the device profile. Media width and printable width are different: do not allow a 118 mm media roll to imply 118 mm of printable width.
4. Allow custom label width/height, media type (gap/die-cut, black mark, or continuous), and calibration offsets. Expose only options that are actually supported by the selected driver/device.
5. Include feed/calibration and one-label test-print workflows. The physical gap length belongs to the label stock and must be measured or configured; do not hard-code a universal gap.
6. Preserve the label's physical dimensions and avoid unintended fit-to-page scaling.
7. Keep output crisp and thermal-friendly. Convert vector/text/barcode content to the printer's dot grid at 203 dpi; use monochrome/dithered image output with a preview of the result.
8. Direct ZPL2 or Datamax DMX output may be added as an optional advanced backend after testing against the installed CL-E321 firmware/emulation configuration. Do not assume that sending raw commands through an arbitrary Windows queue is safe.

## 7. Quality principles

- Validate template dimensions and element data before saving or printing.
- Keep file and database operations behind services.
- Avoid hard-coding printer-specific assumptions outside printer profiles.
- Add tests for unit-to-dot conversion, template serialization, barcode data validation, and print-layout boundaries.
- Verify physical output on the user's actual printer and media before declaring printer-specific support complete.

## 8. Manufacturer references

- Citizen CL-E321 product specifications: https://www.citizen-systems.com/en/products/printer/label/cl-e321
- Citizen CL-E321/CL-E331 manual: https://www.citizen-systems.co.jp/cms/c-s/support/download/printer/manual/cl-e321_331/En/index.html
