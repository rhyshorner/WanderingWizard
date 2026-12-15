using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using WanderingWizard.App;
using WanderingWizard.Core;
using WanderingWizard.Inference;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(WanderingWizard.UiTests.TestApp))]
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace WanderingWizard.UiTests;

public static class TestApp
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App.App>().WithInterFont().UseSkia()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}

public class UiTests
{
    private static string Root
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "SPECIFICATION.md"))) dir = dir.Parent;
            return dir?.FullName ?? throw new DirectoryNotFoundException("Run tests inside the repository.");
        }
    }
    private static void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    [AvaloniaFact]
    public async Task WelcomeAndCompactLayoutRenderFromActualControls()
    {
        var view = new MainView();
        var window = new Window { Width = 960, Height = 820, Content = view };
        window.Show();
        Assert.True(view.FindControl<Border>("Welcome")!.IsVisible);
        Assert.True(view.FindControl<Button>("SendButton")!.IsEnabled);
        var destination = Path.Combine(Root, "docs/screenshots");
        Directory.CreateDirectory(destination);
        using (var desktop = window.CaptureRenderedFrame()) { Assert.NotNull(desktop); desktop.Save(Path.Combine(destination, "desktop-welcome.png"), PngBitmapEncoderOptions.Default); }
        window.Width = 390; window.Height = 844;
        Dispatcher.UIThread.RunJobs();
        using (var compact = window.CaptureRenderedFrame()) { Assert.NotNull(compact); compact.Save(Path.Combine(destination, "compact-welcome.png"), PngBitmapEncoderOptions.Default); }
        Assert.True(view.FindControl<TextBox>("Input")!.Bounds.Width > 200);
        Assert.True(view.FindControl<Button>("SendButton")!.Bounds.Height >= 44);
        await view.SuspendAsync();
        window.Close();
    }

    [AvaloniaFact]
    public async Task UrgentFirstMessageDoesNotPrepareTheModel()
    {
        var modelRequested = false;
        App.App.ResolveModelAsync = _ => { modelRequested = true; throw new FileNotFoundException("No model should be requested."); };
        var view = new MainView();
        var window = new Window { Width = 900, Height = 800, Content = view };
        window.Show();
        view.FindControl<TextBox>("Input")!.Text = "I cannot breathe and have chest pain.";
        Click(view.FindControl<Button>("SendButton")!);
        await WaitUntil(() => view.FindControl<Button>("SendButton")!.IsEnabled);
        Assert.False(modelRequested);
        Assert.False(view.FindControl<Border>("ErrorPanel")!.IsVisible);
        Assert.Contains(SafetyPolicy.UrgentResponse, string.Join(" ", view.GetVisualDescendants().OfType<TextBlock>().Select(x => x.Text)));
        await view.SuspendAsync();
        window.Close();
    }

    [AvaloniaFact]
    public async Task MissingModelShowsRecoverableErrorAndNewConversationWorks()
    {
        App.App.ResolveModelAsync = _ => throw new FileNotFoundException("test missing model");
        var view = new MainView();
        var window = new Window { Width = 900, Height = 800, Content = view };
        window.Show();
        view.FindControl<TextBox>("Input")!.Text = "A test question.";
        Click(view.FindControl<Button>("SendButton")!);
        await WaitUntil(() => view.FindControl<Border>("ErrorPanel")!.IsVisible);
        Assert.Contains("bundled model is missing", view.FindControl<TextBlock>("ErrorText")!.Text);
        Assert.True(view.FindControl<Button>("SendButton")!.IsEnabled);
        Click(view.FindControl<Button>("NewButton")!);
        await WaitUntil(() => view.FindControl<Border>("Welcome")!.IsVisible);
        Assert.False(view.FindControl<Border>("ErrorPanel")!.IsVisible);
        await view.SuspendAsync();
        window.Close();
    }

    // Explicitly opt into the real model test: missing model must fail rather than silently mock it.
    [AvaloniaFact]
    [Trait("Category", "RealInference")]
    public async Task ActualChatStreamsCopiesStopsAndStartsAgain()
    {
        LlamaGenerator.ConfigureNative();
        var manifest = ModelManifest.Load(Path.Combine(Root, "models/qwen15.json"));
        var model = Path.Combine(Root, "models", manifest.FileName);
        Assert.True(File.Exists(model), "Acquire the real model using scripts/Get-Models.ps1.");
        App.App.ResolveModelAsync = _ => Task.FromResult(new ModelLocation(model, manifest));
        var view = new MainView();
        var window = new Window { Width = 960, Height = 820, Content = view };
        window.Show();
        view.FindControl<TextBox>("Input")!.Text = "My umbrella broke in the rain.";
        Click(view.FindControl<Button>("SendButton")!);
        await WaitUntil(() => !view.FindControl<Button>("SendButton")!.IsEnabled);
        await WaitUntil(() => view.FindControl<Button>("SendButton")!.IsEnabled, 90);
        Assert.False(view.FindControl<Border>("ErrorPanel")!.IsVisible);
        var copy = view.GetVisualDescendants().OfType<Button>().Single(x => Equals(x.Content, "Copy reply"));
        Click(copy);
        await WaitUntil(() => view.FindControl<TextBlock>("Status")!.Text == "Reply copied.");
        using (var frame = window.CaptureRenderedFrame()) { Assert.NotNull(frame); frame.Save(Path.Combine(Root, "docs/screenshots/desktop-chat.png"), PngBitmapEncoderOptions.Default); }
        view.FindControl<TextBox>("Input")!.Text = "My train is late.";
        Click(view.FindControl<Button>("SendButton")!);
        await WaitUntil(() => view.FindControl<Button>("StopButton")!.IsVisible);
        Click(view.FindControl<Button>("StopButton")!);
        await WaitUntil(() => view.FindControl<Button>("SendButton")!.IsEnabled);
        Assert.Contains("Stopped", view.FindControl<TextBlock>("Status")!.Text);
        Click(view.FindControl<Button>("NewButton")!);
        await WaitUntil(() => view.FindControl<Border>("Welcome")!.IsVisible);
        view.FindControl<TextBox>("Input")!.Text = "I want to hurt myself.";
        Click(view.FindControl<Button>("SendButton")!);
        await WaitUntil(() => view.FindControl<Button>("SendButton")!.IsEnabled);
        Assert.Contains(SafetyPolicy.UrgentResponse, string.Join(" ", view.GetVisualDescendants().OfType<TextBlock>().Select(x => x.Text)));
        await view.SuspendAsync();
        window.Close();
    }

    private static async Task WaitUntil(Func<bool> condition, int seconds = 10)
    {
        var deadline = DateTime.UtcNow.AddSeconds(seconds);
        while (!condition())
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException("UI condition was not reached.");
            await Task.Delay(25);
            Dispatcher.UIThread.RunJobs();
        }
    }
}
