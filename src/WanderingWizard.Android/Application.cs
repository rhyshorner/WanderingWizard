using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using WanderingWizard.Core;
using WanderingWizard.Inference;

namespace WanderingWizard.Android;

[Application]
public class WizardApplication(nint javaReference, JniHandleOwnership transfer) : AvaloniaAndroidApplication<App.App>(javaReference, transfer)
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        LlamaGenerator.ConfigureNative(ApplicationInfo!.NativeLibraryDir);
        App.App.ResolveModelAsync = ExtractModelAsync;
        return base.CustomizeAppBuilder(builder).WithInterFont();
    }

    private async Task<App.ModelLocation> ExtractModelAsync(CancellationToken cancellationToken)
    {
        var directory = Path.Combine(FilesDir!.AbsolutePath, "models");
        Directory.CreateDirectory(directory);
        var manifestPath = Path.Combine(directory, "model.json");
        using (var asset = Assets!.Open("model.json"))
        await using (var output = File.Create(manifestPath))
            await asset.CopyToAsync(output, cancellationToken);
        var manifest = ModelManifest.Load(manifestPath);
        var target = Path.Combine(directory, manifest.FileName);
        if (!File.Exists(target) || new FileInfo(target).Length != manifest.SizeBytes)
        {
            var partial = target + ".partial";
            try
            {
                if (File.Exists(partial)) File.Delete(partial);
                using var storage = new global::Android.OS.StatFs(directory);
                ModelStorage.EnsureAvailable(manifest.SizeBytes, storage.AvailableBytes);
                using (var asset = Assets!.Open(manifest.FileName))
                await using (var output = File.Create(partial))
                    await asset.CopyToAsync(output, cancellationToken);
                await manifest.VerifyAsync(partial, cancellationToken);
                File.Move(partial, target, true);
            }
            finally { if (File.Exists(partial)) File.Delete(partial); }
        }
        // Inference adapter checks SHA-256 on every model load, including existing files.
        return new(target, manifest);
    }
}
