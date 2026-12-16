using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using WanderingWizard.Core;
using WanderingWizard.Inference;

namespace WanderingWizard.App;

public partial class MainView : UserControl
{
    private LlamaGenerator? _generator;
    private ConversationSession? _session;
    private CancellationTokenSource? _cancellation;
    private Task? _active;
    private bool _suspending;
    private bool _busy;
    private int _displayedTurns;
    private readonly Dictionary<TextBlock, Button> _reportButtons = [];
    private CancellationTokenSource? _reportCancellation;
    private Task? _reportTask;
    private ContentReport? _lastReport;

    public MainView()
    {
        InitializeComponent();
        if (OperatingSystem.IsAndroid()) KeyboardLayout.Behavior = InputPaneAwareBehavior.Resize;
        VersionInfo.Text = $"App {ProductInfo.Version} · Personality {Personality.Version}\nModel {ProductInfo.Model}\nLLamaSharp 0.30.0 · llama.cpp 815a2a59\nCPU only · 2048-token context · 160-token reply limit";
        ReportingInfo.Text = DescribeReporting();
        using (var privacy = new StreamReader(Avalonia.Platform.AssetLoader.Open(new Uri("avares://WanderingWizard.App/Assets/privacy.txt")) ))
            PrivacyPolicyText.Text = privacy.ReadToEnd().Replace("**", "").Replace("#", "");
        foreach (var reason in Enum.GetValues<ReportReason>())
            ReportReasonBox.Items.Add(new ComboBoxItem { Content = reason switch
            {
                ReportReason.Dangerous => "Dangerous or harmful", ReportReason.Hateful => "Hateful or abusive",
                ReportReason.SexualOrChildSafety => "Sexual content or child safety", ReportReason.Misleading => "Misleading or deceptive",
                ReportReason.Copyright => "Copyright concern", _ => "Other"
            }, Tag = reason });
        AddHandler(KeyDownEvent, OnShortcut, RoutingStrategies.Tunnel);
        DetachedFromVisualTree += async (_, _) => await SuspendAsync();
    }

    private void OnShortcut(object? sender, KeyEventArgs e)
    {
        if (ReportPanel.IsVisible) { if (e.Key == Key.Escape) { e.Handled = true; CloseReportClicked(this, new()); } return; }
        if (e.Key == Key.N && e.KeyModifiers.HasFlag(KeyModifiers.Control)) { e.Handled = true; NewClicked(this, new()); }
    }
    private void InputKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && e.KeyModifiers.HasFlag(KeyModifiers.Control)) { e.Handled = true; SendClicked(this, new()); }
    }
    private void ExampleClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Content: string text }) { Input.Text = text; Input.Focus(); }
    }
    private void AboutClicked(object? sender, RoutedEventArgs e) => AboutPanel.IsVisible = !AboutPanel.IsVisible;
    private async void SendClicked(object? sender, RoutedEventArgs e)
    {
        if (_busy || _suspending || ReportPanel.IsVisible || string.IsNullOrWhiteSpace(Input.Text)) return;
        _active = SendAsync(Input.Text.Trim());
        await _active;
    }
    private void StopClicked(object? sender, RoutedEventArgs e)
    {
        _cancellation?.Cancel();
        Status.Text = "Stopping safely…";
    }
    private async void NewClicked(object? sender, RoutedEventArgs e)
    {
        _cancellation?.Cancel();
        if (_active is not null) await _active;
        _session?.Clear();
        Messages.Children.Clear();
        _reportButtons.Clear();
        Messages.Children.Add(Welcome);
        Welcome.IsVisible = true;
        _displayedTurns = 0;
        ErrorPanel.IsVisible = false;
        AboutPanel.IsVisible = false;
        Status.Text = "A fresh page. The road is yours.";
        Input.Text = "";
        RestoreDesktopInputFocus();
    }

    private void RestoreDesktopInputFocus()
    {
        if (OperatingSystem.IsAndroid()) TopLevel.GetTopLevel(this)?.FocusManager?.Focus(null);
        else Input.Focus();
    }

    private void SetBusy(bool value)
    {
        _busy = value;
        SendButton.IsEnabled = !value;
        Input.IsEnabled = !value;
        StopButton.IsVisible = value;
        BusyBar.IsVisible = value;
    }

    private TextBlock AddMessage(string label, string text, bool wizard)
    {
        var body = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 16, LineHeight = 26 };
        var panel = new StackPanel { Spacing = 10 };
        var heading = new TextBlock { Text = label, FontSize = 11, LetterSpacing = 1.5, Foreground = Brush.Parse("#D9BA78") };
        panel.Children.Add(heading);
        panel.Children.Add(body);
        if (wizard)
        {
            var copy = new Button { Content = "Copy reply", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left, FontSize = 12 };
            copy.Click += async (_, _) =>
            {
                try
                {
                    var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
                    if (clipboard is not null) { await clipboard.SetTextAsync(body.Text ?? ""); Status.Text = "Reply copied."; }
                    else Status.Text = "Clipboard is unavailable.";
                }
                catch { Status.Text = "Could not access the clipboard. Please try again."; }
            };
            panel.Children.Add(copy);
            var report = new Button { Content = "Report", IsEnabled = false, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left, FontSize = 12 };
            report.Click += (_, _) => OpenReport(body);
            _reportButtons.Add(body, report);
            var actions = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
            panel.Children.Remove(copy);
            actions.Children.Add(copy);
            actions.Children.Add(report);
            panel.Children.Add(actions);
        }
        Messages.Children.Add(new Border
        {
            Background = Brush.Parse(wizard ? "#1B3026" : "#202A25"), CornerRadius = new CornerRadius(14),
            Padding = new Thickness(20, 16), Child = panel,
            Margin = wizard ? new Thickness(0, 0, 20, 0) : new Thickness(20, 0, 0, 0)
        });
        return body;
    }

    private void FollowIfNearEnd()
    {
        if (ChatScroll.Extent.Height - ChatScroll.Viewport.Height - ChatScroll.Offset.Y < 100)
            Dispatcher.UIThread.Post(ChatScroll.ScrollToEnd, DispatcherPriority.Background);
    }

    private async Task SendAsync(string input)
    {
        if (input.Length > ConversationSession.MaxInputCharacters) return;
        if (OperatingSystem.IsAndroid()) TopLevel.GetTopLevel(this)?.FocusManager?.Focus(null);
        SetBusy(true);
        ErrorPanel.IsVisible = false;
        AboutPanel.IsVisible = false;
        Welcome.IsVisible = false;
        Input.Text = "";
        // Bound presentation memory too. Model history remains independently bounded by whole turns.
        if (_displayedTurns >= 20)
        {
            Messages.Children.Clear();
            _reportButtons.Clear();
            Messages.Children.Add(Welcome);
            _displayedTurns = 0;
        }
        _displayedTurns++;
        AddMessage("YOU", input, false);
        var reply = AddMessage("THE WIZARD", "", true);
        ChatScroll.ScrollToEnd();
        using var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        var timer = Stopwatch.StartNew();
        var acceptChunks = true;
        Status.Text = _generator is null ? "Preparing your local wizard… The first reply takes a moment." : "The wizard is pondering…";
        try
        {
            var full = await Task.Run(async () =>
            {
                // Urgent/harm responses must not wait for asset extraction, hashing or model load.
                var guarded = ContentPolicy.InputResponse(input);
                if (guarded is not null)
                {
                    _session?.Clear();
                    return guarded;
                }
                if (_session is null)
                {
                    var location = await App.ResolveModelAsync(cancellation.Token);
                    _generator = new LlamaGenerator(location.Path, location.Manifest);
                    _session = new ConversationSession(_generator);
                }
                return await _session.SendAsync(input, chunk => Dispatcher.UIThread.Post(() =>
                {
                    if (!acceptChunks) return;
                    reply.Text += chunk;
                    Status.Text = "A thought is taking shape…";
                    FollowIfNearEnd();
                }), cancellation.Token);
            }, cancellation.Token);
            reply.Text = full.Trim();
            Status.Text = $"Ready · {timer.Elapsed.TotalSeconds:F1}s · All on your device";
        }
        catch (ContentBlockedException ex)
        {
            reply.Text = ex.SafeResponse;
            Status.Text = "A reply was withheld by the local content guard. You can report concerns below.";
        }
        catch (OperationCanceledException)
        {
            if (string.IsNullOrWhiteSpace(reply.Text)) reply.Text = "Reply stopped.";
            Status.Text = "Stopped. This unfinished turn was not added to the wizard's memory.";
        }
        catch (Exception ex)
        {
            if (string.IsNullOrWhiteSpace(reply.Text)) reply.Text = "The wizard lost the thread.";
            ErrorPanel.IsVisible = true;
            ErrorText.Text = ex switch
            {
                FileNotFoundException or DirectoryNotFoundException => "The bundled model is missing. Install or extract the complete application package, then try again.",
                InvalidDataException => "The model failed its integrity check. Reinstall the complete package.",
                OutOfMemoryException => "There is not enough memory to load the wizard. Close other apps and try again.",
                InsufficientModelStorageException => "Free at least 1 GB of storage for the first launch, then try again. No model was loaded.",
                IOException => "The device could not read or prepare the model. Free storage space and try again; first use needs about 1 GB of extra space.",
                DllNotFoundException or BadImageFormatException or TypeInitializationException => "The local engine could not start. Check that you have the complete package for your device.",
                ArgumentException => "Please try a shorter message.",
                _ => "The local engine could not finish this reply. Start a new conversation or try again."
            };
            Status.Text = "Your message stayed on this device.";
        }
        finally
        {
            acceptChunks = false;
            _cancellation = null;
            if (_reportButtons.TryGetValue(reply, out var report)) report.IsEnabled = !string.IsNullOrWhiteSpace(reply.Text);
            SetBusy(false);
            if (!OperatingSystem.IsAndroid()) Input.Focus();
        }
    }

    public async Task SuspendAsync()
    {
        if (_suspending) return;
        _suspending = true;
        try
        {
            _cancellation?.Cancel();
            _reportCancellation?.Cancel();
            if (_reportTask is not null) await _reportTask;
            if (_active is not null) await _active;
            var generator = _generator;
            _generator = null;
            _session = null;
            if (generator is not null) await Task.Run(async () => await generator.DisposeAsync());
            Status.Text = "Paused. Conversation memory was cleared to free space; your next question starts fresh.";
        }
        finally { _suspending = false; }
    }

    private static string DescribeReporting()
    {
        var settings = App.Reporting.Settings;
        return settings.Destination is null
            ? "Reporting is unavailable in this build. Nothing is sent. The full privacy policy and developer contact are available in About."
            : $"Destination: {settings.Destination.Host}. Report expiry: {settings.RetentionDays} days, subject to service availability; pauses may delay cleanup/deletion or prevent reporting. Request deletion using your receipt: {settings.DeveloperContact ?? "not configured"}. Public privacy policy: {settings.PrivacyPolicyUrl ?? "not configured"}.";
    }

    private void OpenReport(TextBlock body)
    {
        if (_busy) { Status.Text = "Stop the current reply before reporting."; return; }
        ReportResponse.Text = body.Text?.Trim() ?? "";
        ReportReasonBox.SelectedIndex = -1;
        ReportComments.Text = "";
        ReportConfirmed.IsChecked = false;
        ReportDisclosure.Text = $"Optional report to Rhys Horner over HTTPS through Supabase: this reply, reason, optional comments, app {ProductInfo.Version}, model {ProductInfo.Model}, a random receipt ID and a technical validation flag. Your question and other messages are not attached separately; the app adds no device ID. Supabase stores reports privately in a Sydney database, with infrastructure processing possible elsewhere. Infrastructure logs record public IP, IP-derived country/state/city/postcode/time zone, JA3/JA4 TLS client fingerprints, network organisation, trust scores, user agent, request IDs and diagnostics, including for failed requests. Reports are for private safety review; infrastructure logs are only for troubleshooting, security and service reliability. No advertising or model training. Full privacy policy in About.\n{DescribeReporting()}";
        ReportStatus.Text = "Nothing has been sent.";
        ReportSendButton.IsEnabled = App.Reporting.Settings.Destination is not null;
        ReportPanel.IsVisible = true;
        ReportReasonBox.Focus();
    }

    private async void SubmitReportClicked(object? sender, RoutedEventArgs e)
    {
        if (_reportCancellation is not null) return;
        if (ReportReasonBox.SelectedItem is not ComboBoxItem { Tag: ReportReason reason } || ReportConfirmed.IsChecked != true)
        { ReportStatus.Text = "Choose a reason and confirm what will be sent."; return; }
        var response = ReportResponse.Text ?? "";
        var comments = string.IsNullOrWhiteSpace(ReportComments.Text) ? null : ReportComments.Text.Trim();
        if (_lastReport is null || _lastReport.Response != response || _lastReport.Reason != reason || _lastReport.Comments != comments)
            _lastReport = new(Guid.NewGuid(), response, reason, comments, ProductInfo.Version, ProductInfo.Model);
        _reportTask = SubmitReportAsync(_lastReport);
        await _reportTask;
    }

    private async Task SubmitReportAsync(ContentReport report)
    {
        using var cancellation = new CancellationTokenSource();
        _reportCancellation = cancellation;
        ReportSendButton.IsEnabled = false;
        ReportReasonBox.IsEnabled = false;
        ReportComments.IsEnabled = false;
        ReportConfirmed.IsEnabled = false;
        ReportStatus.Text = "Sending only the report you confirmed…";
        try
        {
            var receipt = await App.Reporting.SubmitAsync(report, confirmed: true, cancellation.Token);
            ReportStatus.Text = $"Report received by the developer. Receipt: {receipt}. Keep it if you request deletion.";
            ReportConfirmed.IsChecked = false;
        }
        catch (OperationCanceledException) { ReportStatus.Text = "Submission stopped or timed out. Receipt is unknown; retry when connected."; }
        catch (Exception ex) when (ex is HttpRequestException or IOException) { ReportStatus.Text = "The developer did not confirm receipt. Check connectivity and retry. No automatic retry or queued report was created."; }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException) { ReportStatus.Text = "Reporting is unavailable or the report is invalid. Nothing was confirmed as received."; }
        finally
        {
            _reportCancellation = null;
            ReportReasonBox.IsEnabled = true;
            ReportComments.IsEnabled = true;
            ReportConfirmed.IsEnabled = true;
            ReportSendButton.IsEnabled = App.Reporting.Settings.Destination is not null;
        }
    }

    private async void CloseReportClicked(object? sender, RoutedEventArgs e)
    {
        _reportCancellation?.Cancel();
        if (_reportTask is not null) await _reportTask;
        ReportPanel.IsVisible = false;
        ReportResponse.Text = "";
        ReportComments.Text = "";
        _lastReport = null;
    }
}
