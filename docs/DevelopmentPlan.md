# PV LabelStudio – Development Plan

## Milestone 1: WPF application foundation
- [x] Create Visual Studio solution and WPF .NET 8 project
- [x] Add application entry point and main window
- [x] Add common label-size presets and editable dimensions
- [x] Add Citizen CL-E321 profile constants
- [x] Add Windows x64 GitHub Actions build and publish workflow
- [x] Verify successful Windows Actions build and self-contained artifact

## Milestone 2: Core label designer
- [x] Create label document and element models
- [x] Add interactive design canvas using physical millimeter coordinates
- [x] Add text, rectangle, and line elements
- [x] Select and drag elements on the canvas
- [x] Edit element text, X/Y, width/height, font size, and bold style
- [x] Duplicate and delete selected elements
- [ ] Add barcode and QR Code elements
- [ ] Add alignment, snapping, and out-of-bounds visual warnings
- [ ] Add font family, text alignment, rotation, and line style controls

## Milestone 3: Templates
- [x] Save templates as JSON
- [x] Open and validate JSON templates
- [x] Persist label dimensions and element positions/properties
- [ ] Add template thumbnails and recent files

## Milestone 4: Product data
- [ ] Product model and SQLite storage
- [ ] CSV import
- [ ] Excel import
- [ ] Map product fields to label elements
- [ ] Preview labels from product records

## Milestone 5: Citizen CL-E321 printing
- [ ] Detect/select installed Citizen CL-E321 Windows printer queue
- [ ] Read driver capabilities and printer resolution
- [ ] Configure label size and gap/black-mark media mode
- [ ] Add physical-size-aware print preview and explicit 100% scale
- [ ] Add one-label test print and feed/calibration workflow
- [ ] Add horizontal/vertical offset calibration
- [ ] Add batch printing and print queue handling
- [ ] Verify on actual CL-E321 and label stock

## Milestone 6: Packaging and release
- [x] Add Windows x64 self-contained publish workflow
- [x] Verify initial published artifact
- [ ] Rebuild after each feature milestone and fix errors
- [ ] Add versioning, settings, logging, and crash-safe reporting
- [ ] Publish tested executable to GitHub Releases
- [ ] Test on a clean Windows PC

## Common editable presets
- 30 × 20 mm — small product / price
- 40 × 30 mm — compact product
- 50 × 30 mm — general-purpose product
- 50 × 40 mm — product + barcode
- 60 × 40 mm — medium product / stock
- 70 × 50 mm — wide product
- 100 × 150 mm — shipping / courier

## Printer profile
- Citizen CL-E321
- 203 dpi (8 dots/mm)
- Maximum print width: 104 mm
- Media width range: 25–118 mm
- Adjustable gap and reflective black-mark sensing
- Direct thermal and thermal transfer

## Scope note
Image and logo insertion are intentionally deferred from the current version. Focus first on text, shapes, barcode/QR, templates, and reliable printing.
