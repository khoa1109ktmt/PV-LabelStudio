using System.IO;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace PV.LabelStudio.Services;

public sealed record GitHubUpdateInfo(Version Version, string TagName, string DownloadUrl, string ReleaseUrl);

public sealed class GitHubUpdateService
{
    private const string Repository = "khoa1109ktmt/PV-LabelStudio";
    private const string ExecutableName = "PV.LabelStudio.exe";
    private static readonly HttpClient Http = CreateHttpClient();

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.UserAgent.ParseAdd("PV-LabelStudio-Updater/1.0");
        client.Timeout = TimeSpan.FromMinutes(10);
        return client;
    }

    public Version GetCurrentVersion() =>
        Assembly.GetEntryAssembly()?.GetName().Version ?? new Version(0, 1, 0);

    public async Task<GitHubUpdateInfo?> CheckForUpdateAsync(CancellationToken cancellationToken = default)
    {
        using var response = await Http.GetAsync(
            $"https://api.github.com/repos/{Repository}/releases/latest",
            cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new InvalidOperationException("Chưa có bản GitHub Release nào được phát hành. Hãy tạo Release đầu tiên (tag v1.0.2) để bật chức năng cập nhật.");

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var root = document.RootElement;

        var tag = root.GetProperty("tag_name").GetString()
            ?? throw new InvalidOperationException("GitHub release does not contain a version tag.");
        var versionText = tag.TrimStart('v', 'V');
        if (!Version.TryParse(versionText, out var latestVersion))
            throw new InvalidOperationException($"Release tag '{tag}' is not a valid version. Use tags such as v0.1.1.");

        var releaseUrl = root.TryGetProperty("html_url", out var htmlUrl)
            ? htmlUrl.GetString() ?? $"https://github.com/{Repository}/releases/latest"
            : $"https://github.com/{Repository}/releases/latest";

        var asset = root.GetProperty("assets").EnumerateArray()
            .FirstOrDefault(a => string.Equals(
                a.GetProperty("name").GetString(),
                ExecutableName,
                StringComparison.OrdinalIgnoreCase));

        if (asset.ValueKind == JsonValueKind.Undefined)
            throw new InvalidOperationException($"The latest GitHub Release does not contain {ExecutableName}. Publish a release using the Windows Build workflow first.");

        var downloadUrl = asset.GetProperty("browser_download_url").GetString()
            ?? throw new InvalidOperationException("The release executable download URL is missing.");

        if (latestVersion <= GetCurrentVersion())
            return null;

        return new GitHubUpdateInfo(latestVersion, tag, downloadUrl, releaseUrl);
    }

    public async Task DownloadAndStartUpdateAsync(
        GitHubUpdateInfo update,
        CancellationToken cancellationToken = default)
    {
        var targetPath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(targetPath) ||
            !string.Equals(Path.GetFileName(targetPath), ExecutableName, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Could not identify the running PV LabelStudio executable.");

        var updateDirectory = Path.Combine(Path.GetTempPath(), "PV-LabelStudio-Update");
        Directory.CreateDirectory(updateDirectory);
        var downloadedPath = Path.Combine(updateDirectory, ExecutableName);
        var scriptPath = Path.Combine(updateDirectory, "install-update.ps1");

        using (var response = await Http.GetAsync(
            update.DownloadUrl,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken))
        {
            response.EnsureSuccessStatusCode();
            await using var source = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var destination = new FileStream(downloadedPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await source.CopyToAsync(destination, cancellationToken);
        }

        var script = """
            param(
                [int]$ProcessId,
                [string]$TargetPath,
                [string]$DownloadedPath
            )
            try {
                Wait-Process -Id $ProcessId -ErrorAction SilentlyContinue
                Start-Sleep -Milliseconds 800
                $targetDirectory = Split-Path -Parent $TargetPath
                $installed = $false
                for ($attempt = 0; $attempt -lt 12; $attempt++) {
                    try {
                        Copy-Item -LiteralPath $DownloadedPath -Destination $TargetPath -Force -ErrorAction Stop
                        $installed = $true
                        break
                    }
                    catch {
                        Start-Sleep -Milliseconds 750
                    }
                }
                if (-not $installed) {
                    throw "Could not replace the application file. Make sure the application folder is writable."
                }
                Start-Process -FilePath $TargetPath -WorkingDirectory $targetDirectory
            }
            catch {
                Add-Type -AssemblyName PresentationFramework
                [System.Windows.MessageBox]::Show($_.Exception.Message, "PV LabelStudio update failed", "OK", "Error") | Out-Null
                exit 1
            }
            """;

        await File.WriteAllTextAsync(scriptPath, script, new UTF8Encoding(false), cancellationToken);

        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-ExecutionPolicy");
        startInfo.ArgumentList.Add("Bypass");
        startInfo.ArgumentList.Add("-File");
        startInfo.ArgumentList.Add(scriptPath);
        startInfo.ArgumentList.Add("-ProcessId");
        startInfo.ArgumentList.Add(Environment.ProcessId.ToString());
        startInfo.ArgumentList.Add("-TargetPath");
        startInfo.ArgumentList.Add(targetPath);
        startInfo.ArgumentList.Add("-DownloadedPath");
        startInfo.ArgumentList.Add(downloadedPath);

        if (Process.Start(startInfo) is null)
            throw new InvalidOperationException("Could not start the update installer.");
    }
}
