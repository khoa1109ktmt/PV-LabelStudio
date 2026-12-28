using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using PV.LabelStudio.Models;

namespace PV.LabelStudio.Services;

public sealed class TemplateService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public void Save(LabelDocument document, string path)
    {
        var json = JsonSerializer.Serialize(document, Options);
        File.WriteAllText(path, json);
    }

    public LabelDocument Load(string path)
    {
        var json = File.ReadAllText(path);
        var document = JsonSerializer.Deserialize<LabelDocument>(json, Options)
            ?? throw new InvalidDataException("The selected file is not a valid PV LabelStudio template.");

        if (document.FormatVersion != "1.0")
            throw new InvalidDataException($"Unsupported template version: {document.FormatVersion}");
        if (document.WidthMm <= 0 || document.HeightMm <= 0 || document.WidthMm > 104 || document.HeightMm > 1000)
            throw new InvalidDataException("Template dimensions are outside the supported range.");
        if (document.Elements.Count > 500)
            throw new InvalidDataException("The template contains too many elements.");

        return document;
    }
}
