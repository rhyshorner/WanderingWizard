using System.Runtime.CompilerServices;
using System.Text;
using LLama;
using LLama.Common;
using LLama.Native;
using LLama.Sampling;
using WanderingWizard.Core;

namespace WanderingWizard.Inference;

/// <summary>One shared model, one active context, bounded lifetime. Callers run this off the UI thread.</summary>
public sealed class LlamaGenerator(string modelPath, ModelManifest manifest) : ITextGenerator
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private LLamaWeights? _weights;
    private FileStream? _verifiedFile;
    private bool _disposed;
    private readonly ModelParams _parameters = new(modelPath)
    {
        ContextSize = 2048,
        GpuLayerCount = 0,
        Threads = Math.Clamp(Environment.ProcessorCount / 2, 1, 4),
        BatchThreads = Math.Clamp(Environment.ProcessorCount / 2, 1, 4),
        BatchSize = 256
    };

    public static void ConfigureNative(string? androidLibraryDirectory = null)
    {
        NativeLibraryConfig.All.WithCuda(false).WithVulkan(false);
        if (androidLibraryDirectory is not null)
            NativeLibraryConfig.LLama.WithLibrary(Path.Combine(androidLibraryDirectory, "libllama.so"));
        // Suppress native diagnostics: no application prompt text is logged.
        NativeLogConfig.llama_log_set((_, _) => { });
    }

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        if (_weights is not null) return;
        // Keep a read-only handle open for the model lifetime to prevent replacement on Windows.
        var file = new FileStream(modelPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1024 * 1024, true);
        try
        {
            await manifest.VerifyStreamAsync(file, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            var weights = await LLamaWeights.LoadFromFileAsync(_parameters, cancellationToken).ConfigureAwait(false);
            _weights = weights;
            _verifiedFile = file;
        }
        catch { await file.DisposeAsync().ConfigureAwait(false); throw; }
    }

    public async IAsyncEnumerable<string> GenerateAsync(IReadOnlyList<ChatMessage> messages,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            await LoadAsync(cancellationToken).ConfigureAwait(false);
            var bounded = messages.ToList();
            var prompt = Personality.Format(bounded, manifest.Qwen3);
            // Validate exact tokenizer length before allocating context. Drop oldest whole pairs.
            var weights = _weights!;
            while (weights.Tokenize(prompt, false, true, Encoding.UTF8).Length > 1800 && bounded.Count > 2)
            {
                bounded.RemoveRange(0, 2);
                prompt = Personality.Format(bounded, manifest.Qwen3);
            }
            if (weights.Tokenize(prompt, false, true, Encoding.UTF8).Length > 1800)
                throw new ArgumentException("This message uses too much context. Please shorten it.");
            var executor = new StatelessExecutor(weights, _parameters) { ApplyTemplate = false };
            using var sampling = new DefaultSamplingPipeline { Temperature = 0.5f, TopP = 0.9f, Seed = 42 };
            var settings = new InferenceParams
            {
                MaxTokens = 160,
                AntiPrompts = ["<|im_end|>", "<|im_start|>", "<|endoftext|>"],
                SamplingPipeline = sampling
            };
            await foreach (var chunk in executor.InferAsync(prompt, settings, cancellationToken).ConfigureAwait(false))
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return chunk;
            }
        }
        finally { _gate.Release(); }
    }

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_disposed) return;
            _disposed = true;
            _weights?.Dispose();
            _weights = null;
            if (_verifiedFile is not null) await _verifiedFile.DisposeAsync().ConfigureAwait(false);
        }
        finally { _gate.Release(); }
    }
}
