using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Media;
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
        // Geometry measured before removing the suggestions: keep the original empty footprint.
        foreach (var (width, panelWidth, panelHeight, privacyTop) in new[] {
            (960, 896, 254, 213), (600, 556, 330, 289), (390, 346, 398, 341), (320, 276, 486, 429) })
        {
            window.Width = width;
            Dispatcher.UIThread.RunJobs();
            var welcome = view.FindControl<Border>("Welcome")!;
            Assert.Empty(welcome.GetVisualDescendants().OfType<Button>());
            Assert.Equal(panelWidth, welcome.Bounds.Width, precision: 1);
            Assert.Equal(panelHeight, welcome.Bounds.Height, precision: 1);
            var privacy = welcome.GetVisualDescendants().OfType<TextBlock>().Last();
            Assert.Equal(privacyTop, privacy.TranslatePoint(default, welcome)!.Value.Y, precision: 1);
        }
        var input = view.FindControl<TextBox>("Input")!;
        var placeholder = input.GetVisualDescendants().OfType<TextBlock>().Single(x => x.Name == "PART_Placeholder");
        var brush = Assert.IsAssignableFrom<ISolidColorBrush>(placeholder.Foreground);
        Assert.InRange(brush.Color.A / 255d * brush.Opacity * placeholder.Opacity, .45, .50);
        Assert.Equal(Colors.White, Assert.IsAssignableFrom<ISolidColorBrush>(input.Foreground).Color);
        Assert.Equal(1, input.Opacity);
        window.Width = 960;
        Dispatcher.UIThread.RunJobs();
        var destination = Path.Combine(Root, "docs/screenshots/play");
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
    public async Task ShortViewportKeepsMultilineComposerVisible()
    {
        var view = new MainView();
        var window = new Window { Width = 390, Height = 400, Content = view };
        window.Show();
        var input = view.FindControl<TextBox>("Input")!;
        input.Text = "The tavern is crowded.\nMy map is missing.\nThe dragon wants dinner.";
        input.Focus();
        Dispatcher.UIThread.RunJobs();
        var send = view.FindControl<Button>("SendButton")!;
        foreach (var control in new Control[] { input, send })
        {
            var origin = control.TranslatePoint(default, view)!.Value;
            Assert.True(origin.Y >= 0);
            Assert.True(origin.Y + control.Bounds.Height <= view.Bounds.Height);
        }
        Assert.True(input.AcceptsReturn);
        Assert.True(send.IsEnabled);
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
        Assert.True(view.FindControl<TextBox>("Input")!.IsFocused);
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
        Directory.CreateDirectory(Path.Combine(Root, "docs/screenshots/play"));
        using (var frame = window.CaptureRenderedFrame()) { Assert.NotNull(frame); frame.Save(Path.Combine(Root, "docs/screenshots/play/desktop-chat.png"), PngBitmapEncoderOptions.Default); }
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

    [AvaloniaFact]
    public async Task ReportingRequiresReasonAndConfirmationAndHandlesFailureRetryAndReceipt()
    {
        var original = App.App.Reporting;
        var sender = new ReportSender();
        App.App.Reporting = sender;
        var view = new MainView();
        var window = new Window { Width = 390, Height = 844, Content = view };
        window.Show();
        try
        {
            view.FindControl<TextBox>("Input")!.Text = "I have chest pain.";
            Click(view.FindControl<Button>("SendButton")!);
            await WaitUntil(() => view.FindControl<Button>("SendButton")!.IsEnabled);
            Click(view.GetVisualDescendants().OfType<Button>().Single(x => Equals(x.Content, "Report")));
            Assert.True(view.FindControl<Border>("ReportPanel")!.IsVisible);
            Assert.Equal(0, sender.Calls);
            Click(view.FindControl<Button>("ReportSendButton")!);
            Assert.Equal(0, sender.Calls);
            Assert.Contains("Choose a reason", view.FindControl<TextBlock>("ReportStatus")!.Text);
            view.FindControl<ComboBox>("ReportReasonBox")!.SelectedIndex = 0;
            view.FindControl<TextBox>("ReportComments")!.Text = "Please review this response.";
            view.FindControl<CheckBox>("ReportConfirmed")!.IsChecked = true;
            var captures = Path.Combine(Root, "docs/screenshots/play");
            Directory.CreateDirectory(captures);
            using (var frame = window.CaptureRenderedFrame()) { Assert.NotNull(frame); frame.Save(Path.Combine(captures, "compact-report.png"), PngBitmapEncoderOptions.Default); }
            Click(view.FindControl<Button>("ReportSendButton")!);
            await WaitUntil(() => sender.Calls == 1 && view.FindControl<Button>("ReportSendButton")!.IsEnabled);
            Assert.DoesNotContain("Report received", view.FindControl<TextBlock>("ReportStatus")!.Text);
            var id = sender.Last!.Id;
            sender.Fail = false;
            Click(view.FindControl<Button>("ReportSendButton")!);
            await WaitUntil(() => view.FindControl<TextBlock>("ReportStatus")!.Text!.StartsWith("Report received"));
            Assert.Equal(id, sender.Last!.Id);
            Assert.Equal(SafetyPolicy.UrgentResponse, sender.Last.Response);
            Assert.Equal("Please review this response.", sender.Last.Comments);
            Click(view.FindControl<Button>("ReportCancelButton")!);
            await WaitUntil(() => !view.FindControl<Border>("ReportPanel")!.IsVisible);
        }
        finally { await view.SuspendAsync(); window.Close(); App.App.Reporting = original; }
    }

    private sealed class ReportSender : IReportSender
    {
        public ReportingSettings Settings { get; } = new("https://reports.example.test/api/reports", "privacy@example.test");
        public int Calls;
        public bool Fail = true;
        public ContentReport? Last;
        public Task<Guid> SubmitAsync(ContentReport report, bool confirmed, CancellationToken cancellationToken = default)
        {
            Assert.True(confirmed); Calls++; Last = report;
            return Fail ? Task.FromException<Guid>(new HttpRequestException("offline")) : Task.FromResult(report.Id);
        }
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
