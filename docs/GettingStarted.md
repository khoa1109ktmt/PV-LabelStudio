# Getting started

## Current starter build

The first WPF shell targets .NET 8 for Windows and includes a main application window, common label-size presets, editable width and height in millimeters, a Citizen CL-E321 profile (203 dpi, 104 mm maximum print width), and an initial canvas preview.

Element insertion, template saving/loading, and physical printing are placeholders until their milestones are implemented. The canvas is illustrative and is not yet a final print renderer.

## Build locally

On Windows with the .NET 8 SDK, run:

    dotnet restore PV-LabelStudio.sln
    dotnet build PV-LabelStudio.sln -c Release
    dotnet publish src/PV.LabelStudio/PV.LabelStudio.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

## Download a build

GitHub Actions builds the WPF application on Windows and uploads a PV-LabelStudio-win-x64 workflow artifact. Once a GitHub Release is published, the workflow also attaches the executable.

A successful commit does not prove that the Windows build succeeded. Check the Actions run and download only an artifact from a successful run.
