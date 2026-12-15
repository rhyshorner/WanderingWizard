using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace WanderingWizard.Core;

public sealed record ModelManifest(string Id, string FileName, string Repository, string Revision,
    string Sha256, long SizeBytes, string License, string Quantization, bool Qwen3)
{
    public static ModelManifest Load(string path)
    {
        var model = JsonSerializer.Deserialize<ModelManifest>(File.ReadAllText(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("Model manifest is empty.");
        model.Validate();
        return model;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(FileName) || FileName != Path.GetFileName(FileName)
            || FileName.Contains('/') || FileName.Contains('\\') || !FileName.EndsWith(".gguf", StringComparison.OrdinalIgnoreCase)
            || !Regex.IsMatch(Sha256 ?? "", "\\A[0-9a-f]{64}\\z")
            || !Regex.IsMatch(Revision ?? "", "\\A[0-9a-f]{40}\\z") || SizeBytes <= 0
            || !Regex.IsMatch(Repository ?? "", @"\A[\w.-]+/[\w.-]+\z")
            || License != "Apache-2.0" || Quantization != "Q4_K_M")
            throw new InvalidDataException("Model manifest contains invalid or unapproved values.");
    }

    public async Task VerifyAsync(string path, CancellationToken cancellationToken = default)
    {
        Validate();
        await using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, true);
        await VerifyStreamAsync(file, cancellationToken).ConfigureAwait(false);
    }

    public async Task VerifyStreamAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        Validate();
        if (stream.Length != SizeBytes) throw new InvalidDataException("The bundled model has the wrong size. Reinstall the complete application.");
        var hash = Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false));
        if (hash != Sha256) throw new InvalidDataException("Model integrity check failed. Reinstall the complete application.");
    }
}
