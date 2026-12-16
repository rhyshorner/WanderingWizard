# Development Journal — The Wandering Wizard

Written 17 December 2026, Australia/Sydney. This journal follows the project from an empty repository to its **first Google Play closed testing submission, now in review**. It explains the work so the owner can revisit the reasoning and reuse the workflow on another application.

The source of each kind of evidence matters. Git history, scripts, manifests and recorded checks establish the engineering milestones. Owner confirmations establish activities involving accounts, signing and later physical acceptance. The journal request itself supplies the later internal-testing installation and Australia-only closed-submission milestones; they were not newly inspected in Play Console. Exact Console answers, submission timestamps and some listing details are not preserved in the repository. They remain identified below rather than reconstructed from guesses. Earlier documents saying “not uploaded” describe their own earlier checkpoint.

Commands labelled **recorded workflow** are supported by existing project records or scripts, but are not necessarily verbatim terminal transcripts. Commands labelled **future reference** are examples to adapt, not claims of historical execution. No commands in this journal were executed as part of writing it. Existing technical documents remain the detailed references.

## 1. The original idea

The original idea was a small novelty chatbot: bring it an everyday predicament and receive an entertaining analogy involving Middle-earth. It was also an experiment in autonomous AI-assisted development. Could one detailed human specification lead to working software, real local inference, original artwork, tests, distribution packages and useful handover records without subsequent human implementation assistance?

The [original specification](../SPECIFICATION.md) is preserved rather than rewritten to match the final product. Its learning goals included cross-platform development, local language models, reproducible packaging and honest evidence. A polished interface alone would not count as success: the model had to generate real answers, and untested hardware behaviour could not be called verified.

The idea evolved in two significant ways. Specific fictional lore became original general fantasy entertainment, using wizards, dragons, forests and quests. Completely network-free operation became offline inference plus a narrowly authorised, voluntary HTTPS reporting path. The latter change followed Play's requirements for generative AI applications. Neither change authorised remote AI, accounts, automatic conversation uploads or a broad feature expansion.

## 2. Creating the project

The initial environment record on 15 December describes an empty Git repository on `main`, with no commits. The earliest commit, `6ceb9d0`, preserves the specification and recovery documents. The evidence does not establish who ran `git init`, how the directory was first created, or the exact command that created the eventual GitHub repository. Those details require owner confirmation.

The autonomous prompt became a durable project brief. `AGENTS.md` set working constraints; `PROGRESS.md`, `RESUME.md`, `DECISIONS.md` and `EXPERIMENT_LOG.md` made interrupted work recoverable. This mattered because a long development session could stop before all platforms were ready. Later sessions could continue from evidence instead of scaffolding the project again.

Commit `017861b` introduced the shared application and real inference integration; `2483aa1` recorded distribution packaging; `fd936b1` added handover and portfolio material. A first-use safety ordering fix followed at `003476a`. The checkpoint `c06f8a0`, preserved by tag `experiment-c06f8a0`, marks the original experiment before the subsequent Play candidate work. It was preserved through history, not overwritten to make the experiment look more successful.

Git held source and reproducibility records. GitHub later hosted the reporting health workflow and supported the portfolio publication workflow. Model files, build output and keys stayed outside tracked source. Local commits and remote publication were separate actions requiring separate authority.

**Future reference**, from a new project directory: `git init -b main` starts local history. `git add` selects files for a commit and `git commit` records them locally; neither publishes to GitHub. This is an explanation of the workflow, not evidence that these exact initialisation arguments were used here.

## 3. Choosing the technology stack

The owner preferred C#/.NET, Avalonia and llama.cpp, so the project investigated maintained bindings before considering custom native interop. The resulting stack divided responsibilities as follows:

| Technology | Role and reason |
| --- | --- |
| C# and .NET 10 | Application logic, asynchronous work, tests and platform hosts in the owner's preferred ecosystem. SDK 10.0.400 and package locks made the environment explicit. |
| Avalonia 12.2.1 | Shared interface markup and controls for Windows x64 and Android ARM64, reducing duplicated UI implementation. |
| Windows and Android | Windows enabled local development and evaluation; Android became the initial store release target. Shared UI did not remove the need for platform-specific lifecycle testing. |
| llama.cpp | Native CPU execution of a local language model, avoiding a hosted inference service. |
| LLamaSharp 0.30.0 | Managed bindings connecting C# to llama.cpp. The native library must match the binding's expected interface. |
| GGUF | A model-file format containing weights and metadata understood by the inference engine. It is data loaded by the engine, not an executable or cloud API. |
| Qwen2.5-1.5B-Instruct, Q4_K_M | The retained model: instruction-oriented, comparatively small and quantised to reduce storage and memory costs. |

Five model candidates were investigated; three received full 60-case evaluations. Larger or newer candidates did not reliably produce better entertainment within the project's constraints. Keeping Qwen2.5 was an evidence-based scope decision, not a claim that it was universally the best model. The [model card](../MODEL_CARD.md) and [evaluation records](evaluation/RUBRIC.md) preserve limitations and provenance.

Application code and original artwork use MIT licensing. Model, font, runtime and dependency licences remain separate; an MIT repository does not relicense its bundled weights. See [third-party notices](../THIRD_PARTY_NOTICES.md).

## 4. Understanding local AI inference

The model's **weights** are numerical values learned during training. Its roughly 1.5 billion **parameters** describe the scale of those values; they are not a collection of hand-written answers. The application loads these existing weights and performs inference. It did not train or fine-tune the model.

**Quantisation** represents weights with fewer bits than higher-precision formats. Q4_K_M is a particular mixed quantisation scheme centred on four-bit weight storage. It reduces file size and memory demand at the cost of some fidelity; not every byte in the file is a four-bit parameter. The pinned GGUF is 986,048,768 bytes, explaining most of the application's approximately 1 GB package size despite a simple interface. Frameworks, native libraries, fonts and application resources account for additional bytes.

A **token** is a piece of text understood by the model, often part of a word. Generation repeatedly predicts the next token from preceding tokens. Sampling allows variation, so the same question need not produce the same response. A **system prompt** provides personality and behavioural instructions; it does not change the learned weights or guarantee compliance.

The **context** is the text the model can consider during one generation. This application uses a 2,048-token context, an 1,800-token prompt bound and a 160-token output cap. It retains at most three complete conversation pairs and 2,400 history content characters, with a 600-character input limit. Old history is removed when necessary. These bounds limit memory and latency and keep the novelty interaction brief.

Model size is not total runtime memory. Working memory also includes context caches, temporary calculations, native buffers and the UI. The final recorded Windows evaluation observed roughly 1.94 seconds median per generated reply and 1.11 GiB peak working set on the development machine using four CPU threads. Those measurements do not predict performance on a phone. Earlier S22 turns took about 26.0 and 24.1 seconds in particular recorded checks; they are examples, not a benchmark guarantee.

Inference runs locally after model installation and preparation. Android copies the packaged GGUF to private storage so the native engine can open and memory-map a file. Installation therefore needs space for the delivered model plus another approximately model-sized private copy and overhead. Offline execution removes dependence on a remote AI service, but it does not remove CPU, battery, storage or memory costs.

## 5. Application architecture

The application separated domain rules, native execution and presentation so each could be reasoned about independently. Core owns conversation bounds, prompt formatting, safety checks and model integrity rules. Inference owns LLamaSharp and native resources. App owns the shared Avalonia controls. Windows and Android hosts provide startup, model location and lifecycle handling. Evaluate and test projects support engineering rather than shipping another end-user feature.

```mermaid
flowchart TD
    Hosts[Windows or Android host] --> UI[Shared Avalonia interface]
    UI --> Core[Bounded conversation and safety checks]
    Core --> Binding[LLamaSharp]
    Binding --> Native[llama.cpp CPU]
    Native --> Model[Verified local GGUF file]
    UI --> Consent[Explicit report review and confirmation]
    Consent --> HTTPS[HTTPS report sender]
    HTTPS --> Edge[Supabase Edge Function]
    Edge --> DB[Private PostgreSQL storage]
```

Only one conversation send runs at a time. Complete successful turns enter history; failed or cancelled partial output does not become future model context. Loading and checksumming run off the UI thread. Streamed text returns to the UI dispatcher. Native disposal waits for active inference to end, preventing weights from being freed while native code still uses them.

Android backgrounding cancels work, waits for completion, releases weights and clears model conversation memory. Visible text may remain while the next question starts with fresh model context. There is no persisted chat history. Cancellation can wait for bounded prompt prefill because that binding stage does not accept the same cancellation path as streamed decoding.

Tests covered pure rules, safety routing, reporting contracts, headless controls, real-model integration and package inspection. They answered different questions: a headless layout test could establish geometry but not physical keyboard usability; a package audit could establish file integrity but not device startup. The [architecture reference](architecture/ARCHITECTURE.md) includes original baseline wording; later personality changes are recorded in this journal and release records.

## 6. Preparing the development environment

The recorded Windows environment used .NET SDK 10.0.400, Android workload 36.1.135 within workload set 10.0.405.1, Android platform 36, build-tools 36.0.0, NDK 28.2.13676358 and JDK 21. CMake and Ninja came from the installed Visual Studio tools. Production signing was later recorded with Microsoft OpenJDK 21.0.8. These are historical versions, not instructions to substitute whatever is newest.

Several tools were installed but absent from PATH. Investigation therefore distinguished “not found by the shell” from “not installed”. Scripts accepted explicit SDK/JDK/CMake/Ninja paths rather than hard-coding private machine locations into source. `global.json`, central package versions and NuGet lock files controlled reproducibility.

The [recorded build workflow](BUILD.md), from the repository root in PowerShell, starts with:

```powershell
dotnet --info
dotnet workload install android --version 10.0.405.1
./scripts/Get-Models.ps1
dotnet restore WanderingWizard.slnx --locked-mode
```

The first command reports SDK/runtime details. The workload command installs the matching Android toolchain components; it is an installation procedure, not something needed before every build. Model acquisition uses pinned manifests and verifies SHA-256. Locked restore refuses dependency resolution that diverges from the recorded locks. Android SDK Manager supplies the specified platform, build-tools and NDK; the exact original SDK Manager installation command is not preserved.

**Future reference:** `dotnet workload list`, `java -version` and `adb version` help verify prerequisites. ADB is Android Debug Bridge, supplied with SDK platform-tools. It communicates with a device that has developer options/USB debugging enabled and has authorised the computer. A missing device in ADB is a connection or authorisation issue to resolve before treating device tests as available.

On this host, script execution restrictions were handled with a child-process override, for example `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Get-Models.ps1`. This permits that process to run the script without permanently changing the machine's execution policy.

## 7. Building and packaging the application

The original experiment produced Windows portable output, a ZIP and an unsigned testing MSIX, plus Android APK/AAB artifacts. A portable Windows package contains the application and required runtime files; MSIX adds Windows package identity and installation conventions. The self-contained Windows distribution included licensed Visual C++ runtime redistributables rather than copying arbitrary system DLLs.

An **APK** is an installable Android package useful for direct device testing. An **Android App Bundle (AAB)** is uploaded to Play, which generates installable APKs and splits for a device. An AAB is not directly installed with `adb install`. A locally generated universal APK is useful but cannot prove that Play's split delivery works.

Android targeted ARM64 only, minimum API 31/Android 12 and target API 36. Minimum API defines supported OS versions; target API declares the platform behaviour level the application targets. The release remained version name 0.2.0, version code 2 and application ID `com.rhyshorner.wanderingwizard`. A new uploaded binary needs an appropriate new version code; changing a listing or promoting an existing binary does not itself require recompilation.

The approximately 986 MB model went into the install-time `wizard_model` Play Asset Delivery pack rather than the base module. The model is available after installation without an application-managed download service. APK testing bundled it directly. Asset extraction verifies integrity and available space before committing the private copy.

**Recorded workflow**, from repository root with prerequisites installed:

```powershell
./scripts/Build-NativeAndroid.ps1
./scripts/Package-Windows.ps1
./scripts/Package-Android.ps1 -BundleOnly -RequireConfiguredReporting
```

The native script builds the matching CPU libraries for Android. Windows packaging belongs to the original experiment; the final Android release task did not repeat it. The final Android command builds the release bundle and refuses incomplete production reporting configuration. It does not production-sign or upload the bundle. The final task used cached dependencies/locked restore, then SDK bundletool 1.17.0 and explicit SDK `aapt2` to validate the AAB and derive a universal test-key APK. This SDK bundletool lacked bundled `aapt2`; explicitly selecting the installed tool resolved that packaging obstacle. Full one-off bundletool command lines are not reconstructed here.

The native **16 KB memory page-size** requirement involves more than model size. Native ELF segments and packaged ZIP entries need suitable alignment, and runtime behaviour must work on a device using that page size. Recorded package checks inspected 16 ARM64 libraries per final package, ELF LOAD/RELRO structure, model hash, APK ZIP alignment, manifest and signature. The S22 used 4 KB pages; actual 16 KB runtime acceptance remains unverified.

Commit `bab6000` records final artifacts built from `9e40a4c`, including reporting configuration `2b3b40f`. The unsigned AAB was 1,017,943,225 bytes and release-derived test APK 1,038,830,444 bytes. Exact checksums and provenance belong in [PLAY_ARTIFACTS.json](PLAY_ARTIFACTS.json), not copied repeatedly into this narrative. Existing verification scripts are documented in [BUILD.md](BUILD.md).

## 8. Physical Android testing and debugging

The first packaging milestone had no attached device. Physical Samsung Galaxy S22 testing later exposed two failures that builds and desktop tests had not found. This is why Android runtime acceptance was kept separate from package completion.

First, the application crashed before Avalonia initialisation with a missing JNI `n_onCreate` implementation. JNI is the boundary connecting Java lifecycle calls to native/managed implementation. Generated Java declared the callback, but the static marshal-method output omitted the required registration/entry point. A small model-free Release diagnostic launched; touching the manifest and rebuilding incrementally reproduced the missing callback and crash.

The fix at `7b745b2` set `AndroidEnableMarshalMethods=false`, using supported dynamic JNI registration. Switching modes required clearing stale Release intermediates once. Generated Java was not hand-edited, and a redundant lifecycle override was not used to hide the problem. The investigation isolated the installed SDK's incremental static-registration path; it did not claim to repair the upstream SDK.

Second, successful startup exposed a first-inference native crash. Diagnostics reported unsupported context type and invalid numerical configuration before a null-context dereference. The original Android source pin, `c0c7e147`, matched LLamaSharp 0.28 rather than installed 0.30.0. An **ABI mismatch** means both sides interpret memory differently even when exported function names exist. Here, shifted structure fields turned the intended thread count into a context-type value.

The correction pinned llama.cpp to `815a2a5915f22ce6a760c676389c5dfe8535c08f`, verified the source checksum and rebuilt the same ARM64 CPU libraries. An old CMake cache needed separation from the corrected source revision. No model change or managed dependency upgrade was needed. This explicitly corrects the earlier mistaken compatibility statement preserved in historical decisions.

The recorded installation used `adb install --no-incremental -r` with the release-derived test APK. **Reusable form**, with an authorised attached device:

```powershell
adb install --no-incremental -r artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-test.apk
```

This replaces the test installation while avoiding incremental deployment. A development-key APK cannot necessarily replace a Play-signed installation because signing identities differ. **Future diagnostic reference:** `adb shell pidof com.rhyshorner.wanderingwizard` finds the app process; `adb logcat --pid=APP_PID` restricts logs to that process after replacing the placeholder. Do not publish raw device logs or unrelated data. Historical launch, force-stop, generated-source and export inspection are summarised in [ANDROID_STARTUP_FIX.md](ANDROID_STARTUP_FIX.md); their exact full terminal transcript is not reproduced.

After correction, recorded checks observed welcome UI, verified model preparation, a genuine generated reply, and cold relaunch without fatal logs. Interrupted initial preparation recovered after Android reclaimed a background process for low memory. That observation does not establish broad low-memory reliability.

The next problem was usability: keyboard visibility and automatic refocusing interfered with chat. Commit `4d69bbd` used Avalonia's existing `InputPaneAwareDecorator` on Android and cleared mobile focus on Send/New. Completion stopped reopening the keyboard; desktop focus behaviour remained. Physical checks covered multiline typing, visible composer/Send, inference, scrolling, manual refocus, Back, New and relaunch. The associated full test run passed 70 tests; it was not rerun for every later documentation task.

## 9. Refining the application

The early evaluations showed that genuine inference and a finished interface did not guarantee humour or consistent lore. Small models sometimes ignored the requested domain, repeated themselves or produced weak comparisons. The repository retained failed outputs rather than selecting only appealing examples for an inflated success claim.

The Play brief deliberately bounded further work: retain the existing model and engine, make one prompt improvement and add targeted safeguards/reporting. The `trail-1` comparison retained 18 cases: 14 generated replies and four guarded cases. Later `fantasy-1` adopted original general fantasy, reducing dependence on named fictional properties. The owner accepted initial response quality subject to safety; this ended further model research and tuning for the first release.

Safety used conservative English phrase guards and a 192-character rolling output review window. Guarded responses are deterministic safeguards, not model inference. Holding back output allows review before displaying a matching harmful phrase, at the cost of some replies appearing together rather than continuously streaming. These checks are limited and do not constitute comprehensive semantic moderation. The earlier first-use fix routed urgent messages before Android model extraction, so a safety response did not wait for preparation.

Final UI polish at `9e40a4c` removed three suggested prompt buttons while preserving their responsive empty footprint, welcome dimensions and privacy placement. Only the placeholder was dimmed to about 47.8% alpha; typed text retained its appearance. Three targeted headless checks covered geometry at four widths, placeholder styling and composer behaviour. These were source UI checks, not new Android package acceptance.

Keeping the release small reduced the number of interacting failure modes while lifecycle, reporting and distribution were still being proven. More models, optional features and Windows-specific release work were deferred. See the [release brief](PLAY_RELEASE_BRIEF.md) and [safety limitations](SAFETY.md).

## 10. Understanding Google Play requirements

A working APK was only one part of store readiness. The team also needed an installable Play bundle, signing, original listing assets, a public privacy policy, accurate Data safety disclosures, audience/content declarations and a testing plan. The owner request identifies a dormant developer account warning as a contributing motivation. Its exact wording, deadline and resolution are not recorded, so this journal does not claim the warning has been resolved.

The central policy conflict was that an AI chatbot needed a way to report offensive generated content to its developer from within the app. A local-only flag would not deliver a report. The owner therefore authorised the narrow network exception while keeping inference offline. Google's [AI-generated content policy](https://support.google.com/googleplay/android-developer/answer/13985936?hl=en), checked for this journal on 17 December, requires prevention of restricted content and in-app developer reporting. Implementing controls is not a Google compliance approval.

Internal testing, closed testing and production serve different purposes. Internal testing tests distribution with a small trusted group; closed testing introduces controlled testers and review/readiness requirements; production is public release. Passing one milestone does not establish completion of the next.

## 11. Implementing content reporting

Commit `1d8d141` introduced the voluntary report path. Users select a reply, review it, choose a reason, optionally add comments and explicitly confirm transmission. Merely opening the review does not send data. Ordinary generation never calls the sender.

The durable payload contains exactly `id`, `reason`, `comments`, `response`, `appVersion` and `modelVersion`. The ID is a random per-report receipt/idempotency key, not a persistent device identifier. The serializer also emits computed `isValid`; the backend accepts and discards it, performing its own validation. A successful report stores six payload keys, not seven. Questions and history are not separately attached, although the selected generated reply or comments can contain information from a question.

The sender requires HTTPS and a valid acknowledgement with the matching receipt. It does not silently treat any HTTP success as accepted. Failure remains visible, there is no background queue or automatic retry, and manual retries reuse the same ID. If a server stored a report but the acknowledgement was lost, identical retry returns the same receipt rather than creating another row. Changed content under that ID conflicts.

The original C# receiver remains an undeployed alternative. The eventual production destination is Supabase. Production settings stayed disabled until policy publication and explicit authorisation, then `2b3b40f` configured the endpoint, public contact, policy URL and 30-day retention target without embedding a secret.

Owner confirmation recorded at `efa232f` established a current Android receipt and private persistence, exact stored keys and broadly consistent successful POST metadata. Physical failure/retry, receipt deletion and fresh-install scenarios were explicitly accepted without execution at that checkpoint. They remain unexecuted checks, even though automated and separate hosted checks covered related behaviour. See [REPORTING.md](REPORTING.md).

## 12. Creating the Supabase backend

The owner selected an existing Supabase Free project in Sydney, project reference `ioaeedofjucocjetdkmb`. This avoided introducing a separately hosted C# service while providing PostgreSQL, managed HTTPS Edge Functions and scheduled database maintenance. The journal does not infer the original Dashboard project-creation clicks or account setup date.

Commit `632eebf` prepared the backend. PostgreSQL stores durable reports; an Edge Function validates HTTP requests and calls a tightly restricted database function. A **migration** is a versioned SQL change, allowing schema, permissions and maintenance setup to be reviewed and applied consistently. An **RPC** here is a database function invoked through the service API rather than opening tables to the app.

**Recorded owner deployment workflow**, from repository root after CLI setup and separate deployment authorisation:

```powershell
npx supabase --version
npx supabase login
npx supabase link --project-ref ioaeedofjucocjetdkmb
npx supabase migration list --remote
npx supabase db push --dry-run --remote
npx supabase db push --remote
npx supabase functions deploy submit-report --project-ref ioaeedofjucocjetdkmb --no-verify-jwt
```

`npx` invokes the Supabase CLI through Node tooling; CLI 3.6.0 was recorded during hosted acceptance. Login authenticates the operator interactively. Linking selects the project. Migration listing compares history; the dry run previews pending changes; `db push` applies them. The final command deploys the public reporting function. `--no-verify-jwt` intentionally allows anonymous reports: it does not make database tables public or expose the server-side service credential. Authentication details belong in local owner prompts, never command examples or Git.

The Edge Function reads platform-provided service credentials server-side. Only `service_role` can execute the submission RPC. The private `reporting_private` schema denies public/application roles, direct service-role table access is denied, and tables use forced **row-level security (RLS)** with an owner policy. RLS controls which rows a role can access; schema/table/function grants provide additional boundaries. Keeping tables out of exposed API schemas complements those controls.

Requests are bounded to 16 KiB, with response/comments length limits, deadlines, allowed versions and validation at both HTTP and database boundaries. A database lock serialises duplicate/quota/rate decisions. **Idempotency** makes an identical retry safe. Global rate limiting permits 100 validated submissions per minute, then returns HTTP 429 with Retry-After 60. It deliberately avoids storing IP fingerprints, but one caller can consume the shared allowance. A 10,000-report quota returns failure rather than claiming acceptance beyond capacity.

Thirty-day expiry is anchored to first receipt; retries do not extend it. A `pg_cron` job runs hourly at `17 * * * *` UTC, and submission also removes overdue rows. Report deletion is an owner-only administrative action, identified by receipt:

```sql
select reporting_private.delete_report('RECEIPT_UUID'::uuid);
```

This is a reusable SQL Editor command, with a placeholder. It returns true when removed and false when absent. There is no public list/admin/deletion API; users request deletion through the public contact.

Local verification used isolated PostgreSQL, Deno and the actual C# client. Hosted checks recorded in `7749066` covered real HTTPS, matching receipts, malformed requests, conflicts, permissions, 100 successes plus one rate-limited request, and rollback-protected expiry. Synthetic receipts were deleted and a final query confirmed no acceptance rows from that exercise. Natural Cron execution was initially pending; subsequent owner evidence established a successful scheduled run. Earlier synthetic cleanup does not prove removal of the later production Android acceptance report, which remains outstanding. See [backend instructions](../supabase/README.md) and [hosted acceptance](../supabase/HOSTED_ACCEPTANCE.md).

## 13. Monitoring the backend

Commit `565a78d` added a minimal read-only health check rather than repeatedly storing synthetic reports. The public `/health` route calls a service-role-only database function equivalent to `select true`. It returns status-only JSON and does not read reports, alter rate limits or reveal credentials. It proves HTTPS/function/database connectivity, not successful submission writes, available quota or Cron execution.

The GitHub Actions workflow runs every eight hours, at 00:23, 08:23 and 16:23 UTC, with manual dispatch available. It needs no checkout, secrets or token permissions. It enforces a 10-second deadline and bounded response, failing on bad status/body or connection trouble. Health infrastructure changes required their own deployment; merely committing the workflow did not activate remote monitoring.

The owner subsequently confirmed the public health endpoint, manual Actions run #1 lasting nine seconds and failed-workflow-only email settings. Natural scheduled Actions execution and actual delivery of a failure email remain unverified. Those are separate from the confirmed natural database Cron run.

Supabase Free can pause after low activity; health requests may mitigate inactivity but do not guarantee availability. GitHub schedules can be delayed or disabled, including public-repository inactivity rules. Paused databases cannot run retention cleanup, so 30 days is a target for live-store expiry subject to service availability, not an unconditional deletion deadline. The owner must monitor pauses, resume service and check Cron afterwards. No paid availability guarantee or separate automatic resume service was introduced.

## 14. Privacy policy and Data safety

Policy work began from actual data flows rather than the attractive phrase “offline AI”. Ordinary chat stays local, but a voluntary report leaves the device and the hosting infrastructure processes connection metadata. Therefore “no data collected” would have been inaccurate for the configured app.

Commit `226549c` prepared owner-approved identity, contact, proposed public URL, consent and disclosures. `2b3b40f` expanded these after infrastructure investigation and authorised production source configuration. The contact is Rhys Horner, `rhyshorner@gmail.com`. [PRIVACY.md](../PRIVACY.md) is the maintained source, with a bundled offline copy and generated website HTML.

The owner first inspected an anonymous external request returning HTTP 405. That established observed categories of provider metadata, not successful Android reporting. Categories included public IP, inferred geography, TLS fingerprints, network/user-agent context, client trust signals and execution diagnostics. Later successful Android POST metadata was confirmed broadly consistent with the policy. No raw values are reproduced here.

HTTPS encrypts traffic in transit; it does not prevent the operator or provider from processing the received report. Collection is optional because chat works without reporting. Retained reports/provider logs are not ephemeral. Receipt-based deletion is available through email, while live-store expiry and provider copies have different limits. Sydney identifies the database region, not universal processing residency. Owner confirmation excluded external log drains, additional backup services and report exports, and limited logs to operational purposes.

The release preparation proposed optional collection of reported messages, comments/reason, diagnostics, approximate location and client identifiers. Operational troubleshooting can fall under Google's Analytics purpose even without an analytics SDK. No location permission does not prove absence of IP-derived location. Null coordinates in one request do not establish absence of precise location across provider processing; postcode/field granularity remained unresolved.

The documented assessment supported Google's service-provider sharing exception for covered Supabase processing under published processor terms. That does not mean no collection, or that all provider activity qualifies. Free log-window and backup entitlements were qualified rather than converted into a universal provider deletion promise. These are recorded engineering assessments, not legal clearance or a Google ruling. The detailed source links and proposed answers remain in [Play preparation](store/GOOGLE_PLAY.md). Final submitted field-by-field Data safety answers need owner confirmation.

## 15. Publishing the privacy policy website

The project generated standalone HTML so the same maintained policy could be included in the existing portfolio website. **Recorded workflow**, from repository root:

```powershell
./scripts/New-PrivacyHtml.ps1
```

The generator produces [docs/store/privacy.html](store/privacy.html); it does not publish anything. Source/bundled/HTML parity checks prevented different privacy statements being shipped through different surfaces. Windows PowerShell encoding issues were handled in the generator, including safe title encoding and links.

The owner confirmed incorporation into the portfolio's `public/wanderingwizard/privacy/index.html`, website commit `5a1ae3f`, GitHub publication, Vercel Ready status and public rendering. The exact copy/push commands and latest amended-policy website commit are not preserved here. A later amendment was separately confirmed published. An independent unauthenticated HTTPS request returned 200 and verified required metadata/retention/contact disclosures before final packaging.

The public URL is [https://www.rhyshorner.com/wanderingwizard/privacy/](https://www.rhyshorner.com/wanderingwizard/privacy/). The in-app policy remains readable offline. **Reusable verification**, after an authorised website publication:

```powershell
curl.exe --fail --max-time 10 --proto '=https' https://www.rhyshorner.com/wanderingwizard/privacy/
```

This fetches the public page and fails on HTTP errors; the exact historical fetch syntax is not claimed. Also read the rendered page and compare its disclosures. An HTTP 200 alone cannot prove correct content, worldwide accessibility or legal adequacy. No website files or deployment configuration were changed while writing this journal.

## 16. Android release signing

Android signing establishes who produced a package and whether it has changed. A keystore contains a private key and certificate; the private key signs, while the certificate identifies the signing public key. A password protects access to the keystore but is not itself the signing identity.

Development/test keys support local installation. The ignored Android Debug key used for the universal test APK is not the production upload identity. With Play App Signing, an upload key authenticates the submitted bundle and Google uses the app signing key for delivered packages. Upload signing and installed-package signing therefore serve different roles.

Owner evidence recorded at `efa232f` describes an RSA 2048-bit upload key in a PKCS12 keystore, a 10,000-day certificate, JDK 21.0.8 and AAB signing with SHA256withRSA/SHA-256. The owner supplied signed-AAB size 1,018,030,447 bytes and its checksum, plus `jar verified.` output. Expected self-signed certificate, trust-chain and missing-timestamp warnings were recorded. They were not hidden or presented as evidence of Google approval.

The [handover](PLAY_RELEASE_HANDOVER.md) preserves an interactive-password reference. **Reusable signing form**, from repository root, with Java available and the owner's existing path/alias substituted:

```powershell
$keystorePath = 'C:\Secure\WanderingWizard\upload-key.p12'
$uploadAlias = 'YOUR_UPLOAD_KEY_ALIAS'
$unsignedAab = 'artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-unsigned.aab'
$signedAab = 'artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-signed.aab'
jarsigner -keystore $keystorePath -storetype PKCS12 -sigalg SHA256withRSA -digestalg SHA-256 -signedjar $signedAab $unsignedAab $uploadAlias
jarsigner -verify -verbose -certs $signedAab
```

These generic commands are not a transcript of private key access. Passwords are entered interactively, never supplied as command arguments. Exact key-generation commands are not preserved and are not invented. No credentials, certificate identifiers or private key material belong in the journal. Secure key-backup confirmation remains outstanding; a verified signature does not establish recoverable backups.

## 17. Google Play internal testing

The journal request confirms the later actual internal release of `com.rhyshorner.wanderingwizard`, version 0.2.0/code 2: the existing signed bundle was uploaded, internal testing configured, tester opt-in completed, an initial distribution delay encountered, and a successful fresh installation through Google Play physically verified. This is owner-supplied history; no Console or device was accessed to recreate it for this document.

The request does not give the exact upload date, delay duration, release label, opt-in URL or a new per-scenario device checklist. Those details require owner confirmation. The earlier release records had marked a fresh install unexecuted. The later owner-confirmed Play fresh installation advances that particular milestone; it does not retrospectively make the older APK scenario an executed test.

The important workflow was to upload the production-signed AAB to internal testing, make the tester eligible, opt in with the corresponding Google account, and install from Play once distribution became available. A delay should first be assessed against release availability, tester eligibility and opt-in, rather than treated as proof that another binary is required. No particular root cause for this project's delay is established.

Successful Play installation adds distribution evidence beyond sideloading a universal APK. It does not establish actual 16 KB runtime compatibility, every asset-delivery diagnostic or all remaining safety/storage tests. Earlier detailed S22 startup, preparation, keyboard, offline inference and relaunch confirmations remain separately recorded.

The owner request also records non-blocking deobfuscation and native debug-symbol warnings. Deobfuscation mapping helps interpret transformed managed/Java stack traces where applicable; native symbols help diagnose native crashes. These warnings concern diagnostic information and did not block this upload. The exact Console wording and symbol-upload decisions are not preserved. No new mapping or symbols were generated for the journal.

## 18. Preparing the Google Play store listing

The listing used the application's original green/gold wizard emblem, typography and fantasy identity. The prepared name was **The Wandering Wizard**, with tagline **A little perspective. A rather long journey.** The recorded short-description draft was “A playful offline AI wizard for everyday predicaments and fantasy comparisons.” The full draft explains local CPU inference, installation size/preparation, explicit reporting and small-model limitations. Final saved Console wording requires owner confirmation rather than assuming the draft was copied unchanged.

Entertainment was the proposed category. Exact final category and tags are not recorded. Public contact and policy URL are established above. The later submission milestone does not supply the missing tag values or final screenshot inventory.

Commit `4218485` extended the existing asset preparation tooling. It copied the original icon and opaque feature graphic unchanged into ignored `artifacts/store/google-play/`, measured formats/dimensions/size and wrote inventory/capture instructions. The icon was 512×512 RGBA PNG, 15,648 bytes; the feature was 1024×500 RGB PNG without alpha, 25,559 bytes. Hash comparisons and visual inspection confirmed readable artwork and text without clipping.

**Recorded workflow**, from repository root:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Prepare-PlayAssets.ps1
```

At that checkpoint, no suitable final-build phone files were available. Earlier physical S22 captures showed superseded UI; headless report previews used fake transport. Neither was represented as a current production screenshot. Instructions requested genuine Play-installed S22 welcome, actual generated replies, About and optional report-review captures, with provenance and local privacy/content review. The request now describes genuine phone screenshots for the listing, but does not identify the final files, count, capture dates or crops; those particulars require owner confirmation.

Google's [preview-asset requirements](https://support.google.com/googleplay/android-developer/answer/9866151?hl=en), checked 17 December, specify a 512×512 PNG icon with alpha, a 1024×500 feature graphic, and phone screenshot format/size constraints. Basic screenshots use JPEG or 24-bit PNG, dimensions 320–3840 pixels and a longest side no more than 2.3 times the shortest; at least two are needed. Enhanced promotional recommendations are separate. The [asset guide](store/GOOGLE_PLAY_ASSETS.md) records the project's full checks. Technical image validation cannot establish genuine capture provenance or appropriate generated content.

## 19. Google Play policy declarations

The owner request describes completed declarations as part of the submission. The repository contains proposed answers and application facts, rather than a saved final Console questionnaire. Completion is recorded as owner-reported; particular choices remain unconfirmed where no answer was supplied. Nothing below implies Google approved them.

| Declaration | Established basis and remaining historical detail |
| --- | --- |
| Trader status | Owner-reported completion; selected status and any verification outcome require confirmation. No residential address is recorded here. |
| App access | Chat requires no account/login or restricted credentials. Exact saved reviewer instructions require confirmation. |
| Advertising | Application has no advertising; the preparation answer was No. Final saved form is not independently inspected. |
| Content rating | IARC needed to reflect actual generative behaviour and fantasy peril. Final answers and resulting rating require confirmation. |
| Target audience | Preparation proposed 18+ only, without child-directed marketing. Final selected audience needs confirmation. |
| Data safety | Optional reports and provider metadata are collection; detailed proposals are in section 14 and the Play draft. Final submitted categories, purposes, sharing and location-precision answers require confirmation. |
| Government apps | No government-service purpose appears in the product. Exact selected answer requires confirmation. |
| Financial features | Fantasy entertainment provides no financial transaction feature. Exact selected questionnaire answers require confirmation. |
| Health features | No health-service feature is implemented; safety routing does not establish a health product. Exact saved answers require confirmation. |
| Advertising ID | No ad-ID permission or advertising SDK is part of this application. Exact saved declaration requires confirmation. |

A useful future practice is to preserve a sanitised summary of final selections and the declaration date alongside release records. That makes a later journal possible without retaining private Console screenshots or inferring answers from product intent.

## 20. Closed testing submission

The owner request establishes the current milestone: an initial **Australia-only closed testing release has been submitted for Google review and is in review**. It used a tester email list and feedback channel, reusing the existing signed bundle. Tester identities, the list's private contents and account details do not belong in this document. The exact track/list label, feedback destination and submission timestamp require owner confirmation.

No new build or upload was necessary because the already-uploaded version 0.2.0/code 2 binary was reused for the closed track. Track eligibility, countries, listing/declarations and review submission can change while the binary remains identical. Rebuilding would have created another artifact to sign, verify and identify without a corresponding application change.

The milestone is submission, not approval, completion of the closed test or production access. The 14-day testing period is not established merely by sending the release for review or putting addresses on a tester list.

Google's [testing requirements](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en), checked 17 December, state that applicable personal accounts created after 13 November 2023 need at least 12 testers opted in continuously for at least 14 days before applying for production access. The application includes questions about testing and readiness; satisfying the minimum is not automatic production approval. Preserve evidence of actual participation and feedback once the closed test becomes available.

## 21. Lessons learned

The autonomous experiment worked best when it left durable evidence: specifications, decision records, bounded objectives, genuine outputs, scripts and local commits. Those records made later scope changes reviewable and enabled this journal. It also showed that human decisions remain necessary for accounts, device acceptance, signing custody, privacy and publication.

Local language models made offline generation possible but brought a large distribution footprint and limited entertainment quality. The useful lesson was to measure outputs before assuming a model would follow a personality. More candidates were not automatically better, and preserving weak results made the later decision to stop tuning defensible.

Cross-platform UI reduced duplication, but native boundaries and phone lifecycle behaviour still needed physical tests. The JNI registration and ABI failures demonstrated two independent layers: reaching managed startup and correctly interpreting native structures. Comparing generated output and compatibility tables was more useful than repeatedly changing application logic. Model-free diagnostic builds reduced the cost of isolating startup failures.

Backend work added durable storage, security boundaries and availability obligations to an otherwise local app. Local PostgreSQL role tests and real hosted contract checks complemented each other. Read-only health monitoring avoided synthetic report pollution, while explicit Free-tier limitations prevented promises the infrastructure could not meet.

Privacy engineering improved when it followed real requests and provider behaviour. Permission lists alone were insufficient: an app without location permission could still involve inferred network geography. Release engineering similarly needed separate evidence for unsigned packages, test signatures, owner upload signing, Play distribution and runtime behaviour.

For a future project, test a release-style build on physical hardware earlier, verify managed/native compatibility directly from the chosen package, establish store reporting/privacy requirements before promising absolute offline operation, and record sanitised final Console choices as they happen. Keep screenshot provenance and performance measurements tied to the exact build. This would reduce late surprises without replacing targeted engineering with repeated full audits.

## 22. Reusable command reference

These commands are references, not a request to run them now. Unless stated otherwise, use PowerShell in the WanderingWizard repository root. Full scripts and prerequisites remain in [BUILD.md](BUILD.md) and [supabase/README.md](../supabase/README.md).

| Purpose | Command | When useful / prerequisites |
| --- | --- | --- |
| Inspect history | `git status --short` and `git log --oneline` | Before resuming work; distinguishes local modifications from committed milestones. Git checkout required. |
| Inspect SDK | `dotnet --info` | Diagnose SDK selection; .NET installed and repository `global.json` visible. |
| Install Android workload | `dotnet workload install android --version 10.0.405.1` | Reconstruct the recorded environment; SDK, network and installation rights required. Historical version, not an update recommendation. |
| Acquire pinned model | `./scripts/Get-Models.ps1` | Before genuine inference/builds; network and enough disk space required. Downloads and verifies ignored weights. |
| Restore dependencies | `dotnet restore WanderingWizard.slnx --locked-mode` | Before compilation; requires cached or reachable packages and the pinned SDK. |
| Test core | `dotnet test tests/WanderingWizard.Tests -c Release --no-restore` | After relevant implementation changes; successful restore required. Test results are distinct from device acceptance. |
| Test UI | `dotnet test tests/WanderingWizard.UiTests -c Release` | Headless UI regressions; genuine inference cases additionally need the verified model/native backend. Add `--filter 'Category!=RealInference'` for model-free cases. |
| Run desktop | `dotnet run --project src/WanderingWizard.Desktop -c Release` | Development use with SDK/model/backend available. |
| Build Android engine | `./scripts/Build-NativeAndroid.ps1` | Only when native inputs need building; NDK, CMake, Ninja and pinned source/checksum required. |
| Package Windows | `./scripts/Package-Windows.ps1` | Original Windows distribution workflow; requires Windows packaging tools and licensed redistributables. |
| Package configured Android | `./scripts/Package-Android.ps1 -BundleOnly -RequireConfiguredReporting` | Changed release inputs after authorisation; Android/JDK/model/native caches and approved reporting/policy configuration required. Produces unsigned upload input. |
| Inspect Android package | `./scripts/Test-AndroidPackage.ps1 -Package artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-test.apk` | After packaging; package and script tool prerequisites required. Checks structure, not physical runtime. |
| Verify collected hashes | `./scripts/Test-ReleaseIntegrity.ps1 -Directory artifacts/android/play-0.2.0` | Check files against recorded sums; output directory and checksum file required. Does not establish Play acceptance. |
| Install local test APK | `adb install --no-incremental -r artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-test.apk` | Authorised USB-debugging device and compatible installed identity required. Does not install an AAB or exercise Play delivery. |
| Generate policy HTML | `./scripts/New-PrivacyHtml.ps1` | After policy edits; inspect generated content before separately authorised website publication. |
| Prepare store assets | `powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Prepare-PlayAssets.ps1` | Assemble ignored upload assets and validate supplied images; Windows image tooling and genuine captures required. |
| Test backend locally | `powershell -NoProfile -ExecutionPolicy Bypass -File supabase/tests/Verify-Local.ps1` | Backend changes; PostgreSQL, Deno, Node and .NET required. Uses isolated disposable local data, not hosted acceptance. |
| Authenticate/link backend | `npx supabase login` then `npx supabase link --project-ref ioaeedofjucocjetdkmb` | Owner account setup; Node/CLI/network and interactive authentication required. Confirm target before remote commands. |
| Preview migrations | `npx supabase migration list --remote` then `npx supabase db push --dry-run --remote` | Review remote history and proposed changes in the authenticated linked checkout. |
| Deploy reviewed backend | `npx supabase db push --remote` then `npx supabase functions deploy submit-report --project-ref ioaeedofjucocjetdkmb --no-verify-jwt` | Only after explicit deployment authorisation; commands mutate production. Not needed to document existing deployment. |
| Check live health | `curl.exe --fail --max-time 10 --proto '=https' https://ioaeedofjucocjetdkmb.supabase.co/functions/v1/submit-report/health` | After authorised deployment or during operation; network required. Expect HTTP 200 and `{"ok":true}`; no report submission. |
| Verify signed bundle | `jarsigner -verify -verbose -certs artifacts/android/play-0.2.0/WanderingWizard-0.2.0-arm64-signed.aab` | Owner's release workflow with JDK and existing artifact; review actual output/warnings. Does not access the private key. |

The deletion SQL and interactive signing form are in sections 12 and 16. No push, key-generation, website deployment or Console automation command is supplied as invented history.

## 23. Future journal entries

These entries remain **pending** until supported by actual evidence:

| Entry | Evidence to add later |
| --- | --- |
| Google Play review outcome | Decision/date and any requested fixes. Current state remains in review. |
| Dormant account warning resolution | Owner/Console confirmation and date; submission alone does not prove resolution. |
| Closed testing feedback | Availability date, actual continuous opt-in evidence, sanitised feedback, defects and responses. |
| Production access application | Application date, testing summary and Google's decision. |
| Public release | Explicit publication approval, release/date, countries and delivered version. |
| Post-release maintenance | Monitoring/Cron/email evidence, availability incidents, report handling and cleanup. |
| Future versions | Changed requirements, version codes, verified artifacts and device evidence. |

Additional historical confirmations to append when available: repository/GitHub creation procedure, exact portfolio amendment/deployment commands, internal upload/opt-in dates and delay, final listing text/category/tags/screenshot provenance, final declaration answers/IARC rating, closed track/list label and feedback channel, submission timestamp, secure upload-key backup, production acceptance-report cleanup, detailed Play split validation and actual 16 KB runtime testing. None is silently treated as completed by this journal.
