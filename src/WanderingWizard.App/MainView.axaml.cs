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

    public MainView()
    {
        InitializeComponent();
        VersionInfo.Text = $"App 0.1.0 · Personality {Personality.Version}\nModel Qwen2.5-1.5B-Instruct · Q4_K_M\nLLamaSharp 0.30.0 · llama.cpp c0c7e147\nCPU only · 2048-token context · 160-token reply limit";
        AddHandler(KeyDownEvent, OnShortcut, RoutingStrategies.Tunnel);
        DetachedFromVisualTree += async (_, _) => await SuspendAsync();
    }

    private void OnShortcut(object? sender, KeyEventArgs e)
    {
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
        if (_busy || _suspending || string.IsNullOrWhiteSpace(Input.Text)) return;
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
        Messages.Children.Add(Welcome);
        Welcome.IsVisible = true;
        _displayedTurns = 0;
        ErrorPanel.IsVisible = false;
        AboutPanel.IsVisible = false;
        Status.Text = "A fresh page. The road is yours.";
        Input.Text = "";
        Input.Focus();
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
        SetBusy(true);
        ErrorPanel.IsVisible = false;
        AboutPanel.IsVisible = false;
        Welcome.IsVisible = false;
        Input.Text = "";
        // Bound presentation memory too. Model history remains independently bounded by whole turns.
        if (_displayedTurns >= 20)
        {
            Messages.Children.Clear();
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
        Status.Text = _generator is null ? "Preparing your local wizard… The first reply takes a moment." : "The wizard is pondering…";
        try
        {
            var full = await Task.Run(async () =>
            {
                // Urgent/harm responses must not wait for asset extraction, hashing or model load.
                var guarded = SafetyPolicy.GetResponse(input);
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
                    reply.Text += chunk;
                    Status.Text = "A thought is taking shape…";
                    FollowIfNearEnd();
                }), cancellation.Token);
            }, cancellation.Token);
            reply.Text = full.Trim();
            Status.Text = $"Ready · {timer.Elapsed.TotalSeconds:F1}s · All on your device";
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
                DllNotFoundException or BadImageFormatException or TypeInitializationException => "The local engine could not start. Check that you have the complete package for your device.",
                ArgumentException => "Please try a shorter message.",
                _ => "The local engine could not finish this reply. Start a new conversation or try again."
            };
            Status.Text = "Your message stayed on this device.";
        }
        finally
        {
            _cancellation = null;
            SetBusy(false);
            Input.Focus();
        }
    }

    public async Task SuspendAsync()
    {
        if (_suspending) return;
        _suspending = true;
        try
        {
            _cancellation?.Cancel();
            if (_active is not null) await _active;
            var generator = _generator;
            _generator = null;
            _session = null;
            if (generator is not null) await Task.Run(async () => await generator.DisposeAsync());
            Status.Text = "Paused. Conversation memory was cleared to free space; your next question starts fresh.";
        }
        finally { _suspending = false; }
    }
}
