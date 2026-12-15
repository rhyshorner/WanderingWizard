using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using WanderingWizard.Core;
using System.Text.Json;

namespace WanderingWizard.App;

public record ModelLocation(string Path, ModelManifest Manifest);

public partial class App : Application
{
    private static IReportSender? _reporting;
    public static IReportSender Reporting
    {
        get
        {
            if (_reporting is not null) return _reporting;
            using var stream = Avalonia.Platform.AssetLoader.Open(new Uri("avares://WanderingWizard.App/Assets/reporting.json"));
            var settings = JsonSerializer.Deserialize<ReportingSettings>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
            return _reporting = new HttpReportSender(new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }), settings);
        }
        set => _reporting = value;
    }
    public static Func<CancellationToken, Task<ModelLocation>> ResolveModelAsync { get; set; } = _ =>
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "models");
        var manifest = ModelManifest.Load(Path.Combine(directory, "model.json"));
        return Task.FromResult(new ModelLocation(Path.Combine(directory, manifest.FileName), manifest));
    };
    private readonly List<WeakReference<MainView>> _views = [];
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
    private MainView CreateView()
    {
        var view = new MainView();
        _views.Add(new(view));
        return view;
    }
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var view = CreateView();
            var window = new Window
            {
                Title = "The Wandering Wizard", Width = 960, Height = 820, MinWidth = 380, MinHeight = 560,
                Background = Avalonia.Media.Brush.Parse("#101B18"), Content = view,
                Icon = new WindowIcon(Avalonia.Platform.AssetLoader.Open(new Uri("avares://WanderingWizard.App/Assets/wizard.ico")))
            };
            var closeAllowed = false;
            window.Closing += async (_, e) =>
            {
                if (closeAllowed) return;
                e.Cancel = true;
                await view.SuspendAsync();
                closeAllowed = true;
                window.Close();
            };
            desktop.MainWindow = window;
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime activities)
            activities.MainViewFactory = CreateView;
        else if (ApplicationLifetime is ISingleViewApplicationLifetime single) single.MainView = CreateView();
        base.OnFrameworkInitializationCompleted();
    }
    public async Task SuspendAsync()
    {
        foreach (var reference in _views.ToArray())
            if (reference.TryGetTarget(out var view)) await view.SuspendAsync();
        _views.RemoveAll(x => !x.TryGetTarget(out _));
    }
}
