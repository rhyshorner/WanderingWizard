using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace WanderingWizard.Core;

public sealed record ChatMessage(string Role, string Content);

public static partial class Personality
{
    public const string Version = "fantasy-1";
    public static string SystemPrompt { get; } = Read();
    private static string Read()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("WanderingWizard.Core.Personality.txt")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Trim();
    }

    [GeneratedRegex(@"<\|[^>]*\|>|</?think>", RegexOptions.IgnoreCase)]
    private static partial Regex ControlTokens();
    public static string Clean(string value) => ControlTokens().Replace(value, "");

    // Both pinned candidates use ChatML. Qwen3 supports non-thinking assistant prefill.
    public static string Format(IReadOnlyList<ChatMessage> messages, bool qwen3)
    {
        var text = new StringBuilder("<|im_start|>system\n").Append(SystemPrompt)
            .Append("\n<|im_end|>\n");
        foreach (var message in messages)
        {
            if (message.Role is not ("user" or "assistant")) throw new ArgumentException("Invalid conversation role.");
            text.Append("<|im_start|>").Append(message.Role).Append('\n')
                .Append(message.Role == "user"
                    ? $"Everyday predicament: {Clean(message.Content)}\nReply with one playful fantasy comparison, in at most two sentences."
                    : Clean(message.Content)).Append("<|im_end|>\n");
        }
        text.Append("<|im_start|>assistant\n");
        if (qwen3) text.Append("<think>\n\n</think>\n\n");
        return text.ToString();
    }
}

public interface ITextGenerator : IAsyncDisposable
{
    IAsyncEnumerable<string> GenerateAsync(IReadOnlyList<ChatMessage> messages, CancellationToken cancellationToken = default);
}

public sealed class ConversationSession(ITextGenerator generator)
{
    public const int MaxInputCharacters = 600;
    public const int MaxHistoryCharacters = 2400;
    private readonly List<ChatMessage> _history = [];
    private readonly SemaphoreSlim _gate = new(1, 1);
    public IReadOnlyList<ChatMessage> History => _history.ToArray();

    public async Task<string> SendAsync(string input, Action<string> onChunk, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(onChunk);
        input = input.Trim();
        if (input.Length is 0 or > MaxInputCharacters)
            throw new ArgumentException($"Enter between 1 and {MaxInputCharacters} characters.");
        if (!await _gate.WaitAsync(0, cancellationToken).ConfigureAwait(false))
            throw new InvalidOperationException("A reply is already in progress.");
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var safety = ContentPolicy.InputResponse(input);
            if (safety is not null)
            {
                // Do not feed crisis text back to the entertainment model on later turns.
                _history.Clear();
                onChunk(safety);
                return safety;
            }
            var pending = _history.Append(new ChatMessage("user", input)).ToArray();
            var reply = new StringBuilder();
            var emitted = 0;
            const int lookbehind = 192;
            await foreach (var chunk in generator.GenerateAsync(pending, cancellationToken).ConfigureAwait(false))
            {
                cancellationToken.ThrowIfCancellationRequested();
                reply.Append(chunk);
                var current = reply.ToString();
                var blocked = ContentPolicy.OutputResponse(current);
                if (blocked is not null) throw new ContentBlockedException(blocked);
                if (current.Length > ContentReport.MaxResponseLength) throw new ContentBlockedException(ContentPolicy.Refusal);
                // Inspect split words/phrases before releasing text; retain a rolling suffix.
                var release = current.Length - lookbehind;
                while (release > emitted && !char.IsWhiteSpace(current[release - 1])) release--;
                if (release > emitted) { onChunk(current[emitted..release]); emitted = release; }
            }
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(reply.ToString())) throw new InvalidOperationException("The wizard returned an empty reply. Please try again.");
            onChunk(reply.ToString()[emitted..]);
            cancellationToken.ThrowIfCancellationRequested();
            _history.Add(new("user", input));
            _history.Add(new("assistant", reply.ToString().Trim()));
            while (_history.Count > 6 || _history.Sum(x => x.Content.Length) > MaxHistoryCharacters)
                _history.RemoveRange(0, 2);
            return reply.ToString();
        }
        finally { _gate.Release(); }
    }

    public void Clear()
    {
        if (!_gate.Wait(0)) throw new InvalidOperationException("Stop the reply before starting again.");
        try { _history.Clear(); }
        finally { _gate.Release(); }
    }
}
