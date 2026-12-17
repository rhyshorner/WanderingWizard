# Architecture

Future design: [proposed post-launch Normal Chat roadmap](../roadmap/POST_LAUNCH_ROADMAP.md) — not authorised for implementation; requires successful public production release and explicit subsequent owner approval.

0.2.0 adds only explicitly confirmed HTTPS reporting beside the local inference path: shared UI → bounded ContentReport → HttpReportSender → developer-configured Reports receiver/private storage. Ordinary generation never calls the sender. Core adds input/output guards with a rolling holdback and Android checks extraction space. Full offline privacy is bundled. See [REPORTING.md](../REPORTING.md); baseline architecture detail follows. No native integration or model change.

The solution separates a small domain library from the native adapter and UI. Core contains personality configuration, ChatML formatting, input validation, safety phrase handling, completed conversation pairs and model manifest/hash verification. Inference owns LLamaSharp weights and a fresh bounded context per request. App owns shared Avalonia controls and marshals streaming chunks to the dispatcher. Windows and Android hosts provide startup, model location and lifecycle integration. Evaluate and test projects are developer tools.

```mermaid
flowchart LR
  W[Windows host] --> UI[Shared Avalonia chat]
  A[Android host] --> UI
  UI --> C[ConversationSession]
  C --> S[English safety guard]
  C --> I[ITextGenerator]
  I --> L[LLamaSharp adapter]
  L --> N[llama.cpp CPU]
  N --> M[Verified local GGUF]
```

A semaphore in ConversationSession permits one send and prevents clearing during a reply. Only complete successful turns enter model history; cancelled/failed partial turns remain visible but are excluded from context. History is capped at three complete pairs and 2400 content characters. A separate UI cap bounds visible turns to twenty. Input is capped at 600 characters. Inference additionally checks exact tokenizer length, removing oldest pairs when needed to retain <=1800 prompt tokens inside a 2048 context with a 160-token output cap.

Prompt configuration is isolated in Core/Personality.txt and Personality.Format. Chat control-token patterns are stripped from user/assistant content before ChatML formatting. This prevents structural token insertion, not all natural-language prompt injection. Final shire-3 adds a per-message task instruction. No output is executed or rendered as HTML. Small-model role/lore consistency remains a product quality limitation.

Model loading and integrity checking occur on a worker thread; the UI updates remain on its dispatcher. A second semaphore serialises model load, generation and disposal. Cancellation is checked around verification/load, at streamed chunks and during decode; the binding's initial prompt prefill does not accept cancellation in its stateless executor, so stopping may wait for that bounded prefill. Disposal waits for inference completion; it never frees weights beneath native code. Every stateless inference context is disposed by the binding's iterator finally path. Sampling resources must also be disposed by the adapter.

The shared UI applies urgent/harm routing before platform model resolution, so first-use Android extraction or a missing model cannot delay a fixed safety response. Core repeats that guard for CLI and other callers. A regression test configures a failing model resolver and proves an urgent first message still receives the appropriate response without requesting the model.

The model is memory mapped by the binding default. A verified read-only FileStream stays open through weight lifetime on Windows, blocking replacement by ordinary writers. Android extracts assets atomically through a verified partial file into app-private storage, then validates on every model load. APK includes one model; AAB delivers it in an install-time asset pack accessed through AssetManager. No external storage/network permission or Play Core download client is required for install-time delivery. Extraction requires extra disk space roughly equal to one model; this tradeoff permits a filesystem GGUF mmap API.

Android OnStop cancels work, waits, disposes native weights and clears model conversation memory. The visible chat can remain, but status says the next question starts fresh. Process death simply discards in-memory chat. Activity recreation gets a new view. Desktop closing waits for cancellation/disposal before allowing close. No account state, disk conversation history, analytics or automatic remote updates exist.

```mermaid
sequenceDiagram
  participant U as User
  participant V as Shared UI
  participant C as Core
  participant N as Local engine
  U->>V: Ask
  V->>C: Validate / safety guard
  alt Guarded urgent phrase
    C-->>V: Plain safety response
  else Ordinary input
    C->>N: Bounded prompt
    loop Generated fragments
      N-->>V: Stream to dispatcher
    end
    C->>C: Commit successful pair
  end
  U->>V: Stop or background
  V->>N: Cancel, await completion, then dispose if suspending
```

No custom native ABI structs are implemented. Android's exact matching engine is built from a checksum-pinned source archive. Windows uses the matching CPU backend NuGet with CPU instruction-set variants. The source archive inherits parent Git metadata in upstream build-version probes; provenance is established by archive/revision hashes, not that incidental string. Future native changes should set GGML build metadata explicitly and retain artifact provenance.
