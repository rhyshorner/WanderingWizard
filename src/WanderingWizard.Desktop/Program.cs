using Avalonia;
using WanderingWizard.Inference;

namespace WanderingWizard.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        LlamaGenerator.ConfigureNative();
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App.App>().UsePlatformDetect().WithInterFont();
}
