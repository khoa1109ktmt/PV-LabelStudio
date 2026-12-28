# PV LabelStudio – Development Plan

## Milestone 1: Project foundation
- [ ] Create the Visual Studio solution and WPF .NET 8 project
- [ ] Configure folders, namespaces, and MVVM foundation
- [ ] Build the main application window
- [ ] Confirm the application builds and runs

## Milestone 2: Label designer foundation
- [ ] Create the design canvas
- [ ] Add label width and height settings in millimeters
- [ ] Render a basic text element
- [ ] Select and move elements
- [ ] Add resize handles and alignment helpers

## Milestone 3: Templates
- [ ] Define label and element models
- [ ] Save templates as JSON
- [ ] Open and validate templates
- [ ] Add common label-size presets

## Milestone 4: Design elements
- [ ] Text
- [ ] Images and logos
- [ ] Basic shapes and lines
- [ ] Code 128, EAN-13, and UPC-A barcodes
- [ ] QR codes

## Milestone 5: Product data
- [ ] Product model and SQLite storage
- [ ] CSV import
- [ ] Excel import using ClosedXML
- [ ] Map product fields to label elements

## Milestone 6: Printing
- [ ] Print preview
- [ ] Enumerate installed printers
- [ ] Configure label/page dimensions
- [ ] Print one label
- [ ] Batch printing from product data
- [ ] Test with real thermal printer hardware

## Milestone 7: Packaging and release
- [ ] Add application settings and error logging
- [ ] Prepare installer or publish package
- [ ] Write user documentation
- [ ] Test on a clean Windows machine

## Development rule

Complete and test one milestone at a time. Do not add all features in one large code change. Each step should leave the solution in a buildable state.
