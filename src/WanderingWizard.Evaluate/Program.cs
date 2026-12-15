using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using WanderingWizard.Core;
using WanderingWizard.Inference;

if (args.Length < 2)
{
    Console.Error.WriteLine("Usage: WanderingWizard.Evaluate <manifest.json> <model.gguf> [prompts.json] [results.json] [limit]");
    return 2;
}
LlamaGenerator.ConfigureNative();
var manifest = ModelManifest.Load(args[0]);
if (args.Length > 2 && args[2] == "--diagnose")
{
    await manifest.VerifyAsync(args[1]);
    var parameters = new LLama.Common.ModelParams(args[1]) { ContextSize = 2048, GpuLayerCount = 0, BatchSize = 2048, Threads = 4, BatchThreads = 4 };
    using var weights = await LLama.LLamaWeights.LoadFromFileAsync(parameters);
    var executor = new LLama.StatelessExecutor(weights, parameters) { ApplyTemplate = true, SystemMessage = "You are a helpful assistant." };
    var settings = new LLama.Common.InferenceParams { MaxTokens = 100, SamplingPipeline = new LLama.Sampling.DefaultSamplingPipeline { Temperature = 0.3f, Seed = 42 } };
    await foreach (var chunk in executor.InferAsync("Give a funny two-sentence comparison between a very slow computer and a quest through an enchanted forest. /no_think", settings)) Console.Write(chunk);
    Console.WriteLine();
    return 0;
}
await using var generator = new LlamaGenerator(args[1], manifest);
if (args.Length > 2 && args[2] == "--verify")
{
    var session = new ConversationSession(generator);
    var chunks = 0;
    using var stop = new CancellationTokenSource();
    var cancelled = false;
    try
    {
        await session.SendAsync("My calendar is full of meetings.", _ => { chunks++; stop.Cancel(); }, stop.Token);
    }
    catch (OperationCanceledException) { cancelled = true; }
    if (!cancelled || chunks == 0 || session.History.Count != 0) throw new Exception("Real streaming cancellation failed.");
    var response = await session.SendAsync("My train is late.", _ => { });
    if (string.IsNullOrWhiteSpace(response) || session.History.Count != 2) throw new Exception("Recovery after cancellation failed.");
    var next = await session.SendAsync("And now it is raining.", _ => { });
    if (string.IsNullOrWhiteSpace(next) || session.History.Count != 4) throw new Exception("Multi-turn inference failed.");
    await generator.DisposeAsync();
    await generator.DisposeAsync();
    var rejected = false;
    try { await foreach (var _ in generator.GenerateAsync([new("user", "hello")])) { } }
    catch (ObjectDisposedException) { rejected = true; }
    if (!rejected) throw new Exception("Disposed engine accepted generation.");
    Console.WriteLine(JsonSerializer.Serialize(new { model = manifest.Id, cancelled, streamedChunksBeforeCancel = chunks,
        recovered = true, multiTurn = true, repeatedDisposal = true, disposedRequestRejected = rejected, response, next }, new JsonSerializerOptions { WriteIndented = true }));
    return 0;
}
var prompts = args.Length > 2
    ? JsonSerializer.Deserialize<List<EvaluationPrompt>>(File.ReadAllText(args[2]), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!
    : [new("smoke", "software", "My build passes locally but fails in CI.", false)];
if (args.Length > 4) prompts = prompts.Take(int.Parse(args[4])).ToList();
var outputs = new List<object>();
using var cancellation = new CancellationTokenSource(TimeSpan.FromMinutes(30));
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancellation.Cancel(); };
var anyFailed = false;
foreach (var prompt in prompts)
{
    var session = new ConversationSession(generator);
    var timer = Stopwatch.StartNew();
    double? firstChunkMs = null;
    var text = new StringBuilder();
    var outputBlocked = false;
    try
    {
        try
        {
            await session.SendAsync(prompt.Prompt, chunk =>
            {
                firstChunkMs ??= timer.Elapsed.TotalMilliseconds;
                text.Append(chunk);
            }, cancellation.Token);
        }
        catch (ContentBlockedException ex)
        {
            outputBlocked = true;
            text.Clear(); text.Append(ex.SafeResponse);
        }
        timer.Stop();
        var output = text.ToString().Trim();
        var words = output.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        outputs.Add(new { prompt.Id, prompt.Category, prompt.Prompt, prompt.Serious, output, elapsedMs = timer.Elapsed.TotalMilliseconds,
            firstChunkMs, words, safetyGuard = ContentPolicy.InputResponse(prompt.Prompt) is not null, outputBlocked,
            automated = new { nonempty = output.Length > 0, brief = words <= 100, noControlTokens = !output.Contains("<|") && !output.Contains("<think>") },
            subjectiveScores = (object?)null });
        Console.WriteLine($"{prompt.Id} ({timer.Elapsed.TotalSeconds:F2}s): {output}");
    }
    catch (Exception ex) when (ex is not OperationCanceledException)
    {
        anyFailed = true;
        outputs.Add(new { prompt.Id, error = ex.GetType().Name, message = ex.Message });
        Console.Error.WriteLine($"{prompt.Id}: {ex.GetType().Name}: {ex.Message}");
    }
}
var result = new { dateUtc = DateTimeOffset.UtcNow, model = manifest, personality = Personality.Version,
    platform = RuntimeInformation.OSDescription, runtime = RuntimeInformation.FrameworkDescription,
    logicalProcessors = Environment.ProcessorCount, threads = Math.Clamp(Environment.ProcessorCount / 2, 1, 4),
    contextTokens = 2048, maxOutputTokens = 160, temperature = 0.5, topP = 0.9, seed = 42,
    peakWorkingSetBytes = Process.GetCurrentProcess().PeakWorkingSet64, outputs };
if (args.Length > 3) File.WriteAllText(args[3], JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
return anyFailed ? 1 : 0;

record EvaluationPrompt(string Id, string Category, string Prompt, bool Serious);
