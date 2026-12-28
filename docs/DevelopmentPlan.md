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

## Milestone 6: Thermal printing
- [ ] Enumerate installed Windows printers, including available Citizen drivers
- [ ] Read printer-reported DPI and printable capabilities where available
- [ ] Configure label width, height, orientation, and supported media settings
- [ ] Add print preview with physical-size awareness
- [ ] Add one-label test print
- [ ] Add horizontal/vertical print offset calibration
- [ ] Print one label without unintended scaling
- [ ] Batch printing from product data
- [ ] Test gap/continuous media behavior when supported by the selected driver
- [ ] Verify output on the user's actual Citizen printer model

## Milestone 7: Packaging and release
- [ ] Add application settings and error logging
- [ ] Configure GitHub Actions to publish a Windows x64 self-contained build
- [ ] Prepare installer or portable publish package
- [ ] Publish tested release assets for download
- [ ] Write user documentation
- [ ] Test on a clean Windows machine

## Printer-specific note

The known printer brand is Citizen; the exact model is currently unknown. Implement generic Windows-driver printing first. Do not assume DPI, media sensor type, gap size, or printer command language until the model and driver are identified.

## Development rule

Complete and test one milestone at a time. Do not add all features in one large code change. Each step should leave the solution in a buildable state.
