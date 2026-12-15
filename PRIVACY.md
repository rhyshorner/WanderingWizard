# Privacy policy — development draft

Effective 15 December 2026. Applies to The Wandering Wizard 0.1.0 testing builds. Owner must approve this policy and provide a public contact and hosted policy URL before store submission.

The app processes your questions and generates replies entirely on your device. It has no accounts, analytics, advertisements, remote AI calls or runtime model downloads. The runtime does not transmit prompts, replies, conversation history, device identifiers or usage data. Android requests no Internet permission. Developer build/download scripts contact NuGet, GitHub and Hugging Face to obtain dependencies and models; they are not shipped as runtime features.

Conversations are held in application memory, never intentionally written to disk. New clears the conversation. Closing the application clears it; Android backgrounding cancels generation and releases the model and its conversation context. The visible chat may remain when you return until you start a new chat. The operating system can retain memory pages, crash dumps or app switcher images under its own policies. Android backup is disabled.

Copy reply writes the selected reply to the operating system clipboard. Clipboard history/synchronisation and other applications with clipboard access are controlled by your OS. The app does not upload clipboard contents. Do not enter sensitive information into this entertainment app.

The bundled model, its manifest and licence texts are application assets. Android copies the model into private app storage on first use, integrity-checks it, and reads it locally; uninstall removes that private storage. Windows portable copies keep their model inside the extracted application directory. There is no local chat-history file to export or delete.

Application diagnostics do not intentionally record chat text. Evaluation commands explicitly write their original test prompts and outputs to developer-selected result files. Those scripts are developer tools and are not the user's app experience.

The app currently has no developer reporting service. Google Play distribution is blocked pending a compliant reporting design and revised disclosure. No data-safety declaration has been submitted. The owner must re-evaluate this policy for any future reporting, model acquisition or persistence features.
