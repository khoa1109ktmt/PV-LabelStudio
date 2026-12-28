# PV LabelStudio – Development Plan

## Milestone 1: WPF application foundation
- [x] Create the Visual Studio solution and WPF .NET 8 project
- [x] Add application entry point and main window
- [x] Add common label-size presets
- [x] Add custom width and height fields in millimeters
- [x] Add initial Citizen CL-E321 profile constants
- [x] Add Windows x64 GitHub Actions build and publish workflow
- [ ] Confirm a successful Windows Actions build and fix any build errors

## Milestone 2: Label designer engine
- [ ] Implement an actual design canvas and element collection
- [ ] Add text elements with font, size, alignment, and rotation
- [ ] Add image/logo import, resize, and aspect-ratio preservation
- [ ] Add barcode and QR elements
- [ ] Add lines and basic shapes
- [ ] Select, move, resize, duplicate, and delete elements
- [ ] Add exact X/Y/width/height and margins in millimeters
- [ ] Add spacing, alignment guides, grid, and snapping
- [ ] Warn when elements extend outside the label boundary

## Milestone 3: Templates
- [ ] Define label and element models
- [ ] Save templates as JSON
- [ ] Open and validate templates
- [ ] Persist dimensions, margins, element positions, and image references

## Milestone 4: Product data
- [ ] Product model and SQLite storage
- [ ] CSV import
- [ ] Excel import using ClosedXML
- [ ] Map product fields to label elements
- [ ] Preview a label using a selected product record

## Milestone 5: Citizen CL-E321 printing
- [ ] Detect/select the installed Citizen CL-E321 Windows printer queue
- [ ] Read driver capabilities and printer resolution
- [ ] Use 203 dpi (8 dots/mm) when confirmed by the device/driver
- [ ] Enforce 104 mm maximum printable width separately from media width
- [ ] Configure label size, orientation, gap/die-cut, black-mark, or continuous media as supported
- [ ] Add physical-size-aware print preview and explicit 100% scale
- [ ] Add one-label test print and feed/calibration workflow
- [ ] Add horizontal/vertical offset calibration
- [ ] Render barcodes and images for monochrome thermal output
- [ ] Add batch printing and print queue handling
- [ ] Verify on the actual CL-E321 and label stock

## Milestone 6: Packaging and release
- [x] Add initial Windows x64 self-contained publish workflow
- [ ] Verify workflow build and published artifact
- [ ] Add versioning and application settings
- [ ] Add logging and crash-safe error reporting
- [ ] Prepare installer or portable package
- [ ] Publish tested executable to GitHub Releases
- [ ] Write user documentation and test on a clean Windows PC

## Common editable starter presets

- 30 × 20 mm — small product / price label
- 40 × 30 mm — compact product label
- 50 × 30 mm — general-purpose product label (initial default)
- 50 × 40 mm — product details and barcode
- 60 × 40 mm — medium product / stock label
- 70 × 50 mm — wide product label
- 100 × 150 mm — shipping / courier label

All presets are editable. Label media gap and black-mark positions depend on the actual stock and must be configured or calibrated.

## Confirmed printer profile

- Model: Citizen CL-E321
- Native resolution: 203 dpi (8 dots/mm)
- Maximum print width: 104 mm
- Media width range: 25–118 mm
- Media sensing: adjustable gap and reflective black mark
- Print methods: direct thermal and thermal transfer

## Development rule

Complete and test one milestone at a time. A GitHub commit is not a successful build; check the Windows Actions result and fix issues before proceeding.
