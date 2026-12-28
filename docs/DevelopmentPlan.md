# PV LabelStudio – Development Plan

## Milestone 1: Project foundation
- [ ] Create the Visual Studio solution and WPF .NET 8 project
- [ ] Configure folders, namespaces, and MVVM foundation
- [ ] Build the main application window
- [ ] Confirm the application builds and runs

## Milestone 2: Label designer foundation
- [ ] Create the design canvas
- [ ] Add custom label width and height settings in millimeters
- [ ] Add reusable label-size presets
- [ ] Render a basic text element
- [ ] Select, move, and resize elements
- [ ] Add precise X/Y/width/height properties in millimeters
- [ ] Add top, bottom, left, and right margin settings
- [ ] Add element spacing, alignment, and optional grid/snap helpers
- [ ] Warn when an element extends beyond the label boundary

## Milestone 3: Templates
- [ ] Define label and element models
- [ ] Save templates as JSON
- [ ] Open and validate templates
- [ ] Persist custom sizes, margins, spacing, and element positions

## Milestone 4: Design elements
- [ ] Text
- [ ] Import and place PNG/JPG/JPEG images and logos
- [ ] Resize images while preserving aspect ratio
- [ ] Basic shapes and lines
- [ ] Code 128, EAN-13, and UPC-A barcodes
- [ ] QR codes

## Milestone 5: Product data
- [ ] Product model and SQLite storage
- [ ] CSV import
- [ ] Excel import using ClosedXML
- [ ] Map product fields to label elements

## Milestone 6: Citizen CL-E321 printing
- [ ] Detect/select the installed Citizen CL-E321 Windows printer queue
- [ ] Use the documented 203 dpi (8 dots/mm) printer profile
- [ ] Enforce 104 mm maximum printable width separately from media width
- [ ] Configure custom label width/height and orientation
- [ ] Support gap/die-cut, reflective black-mark, and continuous stock options when the driver exposes them
- [ ] Add physical-size-aware print preview and explicit 100% scale
- [ ] Add one-label test print and feed/calibration workflow
- [ ] Add horizontal/vertical offset calibration
- [ ] Render barcodes and images appropriately for monochrome thermal output
- [ ] Add batch printing from product data
- [ ] Test with the user's actual label stock and CL-E321 driver
- [ ] Consider optional ZPL2/Datamax backend only after real-device validation

## Milestone 7: Packaging and release
- [ ] Add application settings and error logging
- [ ] Configure GitHub Actions to publish a Windows x64 self-contained build
- [ ] Prepare installer or portable publish package
- [ ] Publish tested release assets for download
- [ ] Write user documentation
- [ ] Test on a clean Windows machine

## Confirmed printer profile

- Model: Citizen CL-E321
- Native resolution: 203 dpi (8 dots/mm)
- Maximum print width: 104 mm
- Media width range: 25–118 mm
- Media sensing: adjustable gap and reflective black mark
- Print methods: direct thermal and thermal transfer
- Emulations listed by manufacturer: Zebra ZPL2, Datamax DMX, Eltron EPL2

Media gap length and actual label dimensions depend on the label roll being used; they must be configured/calibrated rather than guessed.

## Development rule

Complete and test one milestone at a time. Do not add all features in one large code change. Each step should leave the solution in a buildable state.
