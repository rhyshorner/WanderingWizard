# The Wandering Wizard — Autonomous Software Engineering Experiment

## 1. Primary objective

Independently design, implement, test, document and package a complete, polished, minimal, cross-platform local AI application called **The Wandering Wizard**.

The application is an intentionally humorous novelty chatbot whose sole purpose is to relate everyday questions, observations, problems and situations to J.R.R. Tolkien's Middle-earth and The Lord of the Rings through original, entertaining analogies.

This is also an experiment in autonomous AI-assisted software engineering. The project should demonstrate how much of a complete, distributable software product can be produced from a single comprehensive engineering specification without subsequent human implementation assistance.

The repository will eventually become a public GitHub repository under the owner's professional GitHub account, `rhyshorner`, and will form part of the owner's software engineering portfolio at `rhyshorner.com`.

Treat this as a small but professionally engineered software product, not a disposable prototype.

## 2. Autonomous execution mandate

You are authorised to independently:

- Investigate technical requirements.
- Research relevant official documentation.
- Select appropriate dependencies and compatible versions.
- Design the architecture.
- Implement application code.
- Create original application branding and graphical assets.
- Download appropriately licensed dependencies and models.
- Create build and packaging scripts.
- Execute builds, tests and diagnostics.
- Investigate and resolve implementation failures.
- Refactor code where justified.
- Create technical documentation.
- Prepare release artifacts.
- Create meaningful local Git commits.

Do not stop after producing a plan. Proceed through implementation, verification, packaging and documentation.

Do not routinely request approval for ordinary engineering decisions.

Make reasonable, conservative assumptions where requirements are ambiguous. Record consequential decisions and assumptions in the project documentation.

Only request owner intervention when genuinely necessary, including:

- Required credentials or account authentication.
- Operating system permissions that cannot safely be obtained otherwise.
- Paid services or purchases.
- Irreversible operations.
- Legal or licensing uncertainty that prevents safe distribution.
- Hardware or device testing that cannot be performed in the available environment.
- A genuine technical blocker that cannot reasonably be resolved independently.

Do not invent successful results or silently substitute mock functionality for working functionality.

Do not push to GitHub, create a public repository remotely, publish releases, deploy applications, submit store listings or incur financial costs without explicit owner approval.

## 3. Interruption resilience

Assume execution may be interrupted at any moment by usage limits, context limits, session termination, environment failures or owner interruption.

The project must remain recoverable without requiring the owner to reconstruct previous conversation context.

At the beginning of execution, create:

- `AGENTS.md` — persistent engineering instructions and project constraints.
- `SPECIFICATION.md` — complete original project specification.
- `PROGRESS.md` — current implementation status and outstanding work.
- `RESUME.md` — precise continuation instructions.
- `DECISIONS.md` — important technical decisions and their rationale.
- `EXPERIMENT_LOG.md` — chronological autonomous development record.

Maintain these files throughout execution.

Before beginning a substantial work package, record its objective and acceptance criteria.

After completing a work package, record:

- What was implemented.
- What was verified.
- Relevant commands and results.
- Remaining problems.
- The next actionable step.

Create local Git commits at meaningful, verified milestones.

Keep the repository in a recoverable state wherever practical.

If execution resumes after an interruption, inspect the repository, Git status, progress documentation and existing implementation before continuing. Do not restart completed work unnecessarily.

If a blocker affects only one platform or feature, continue progressing independent work rather than abandoning the entire project.

## 4. Product vision

The Wandering Wizard is a lightweight, entirely local, humorous AI companion.

Users should be able to install the application, open it and immediately ask a question without needing to understand artificial intelligence, language models, inference engines or computer hardware.

The application should feel like a small, charming utility that happens to contain a language model.

Example interactions:

User: Why is my SQL query so slow?

Wizard: Your query has taken the long road through Mordor when a well-placed index might have offered passage through the Gap of Rohan.

User: Why are Mondays so difficult?

Wizard: Every Monday is another departure from the Shire. The road is long, the comforts are few, and second breakfast is already behind you.

User: My manager keeps changing the requirements.

Wizard: You are attempting to lead the Fellowship while the Council of Elrond is still deciding what to do with the Ring.

User: I have too many browser tabs open.

Wizard: You have assembled a council larger than Elrond's, yet somehow none of its members remember why they were summoned.

These examples establish the desired behaviour, not mandatory hardcoded responses.

## 5. Product requirements

### Essential functionality

Implement:

- A polished conversational chat interface.
- User text input.
- Locally generated model responses.
- Streaming responses where technically practical.
- Cancellation of ongoing generation.
- Starting a new conversation.
- Copying generated responses.
- Basic conversation context.
- Clear loading and inference states.
- Graceful error handling.
- A simple About page.
- Application and model version information.
- Accessible typography and controls.
- Responsive desktop and mobile layouts.

The application should be immediately understandable to non-technical users.

### Optional functionality

Implement only if inexpensive and unlikely to jeopardise the essential requirements:

- A small selection of example prompts.
- Regenerating the previous response.
- Light and dark themes.
- An optional local conversation history.
- Basic inference statistics in an unobtrusive information panel.

### Explicit non-goals

Do not implement:

- User accounts.
- Authentication.
- Cloud synchronisation.
- Subscription systems.
- Advertising.
- Analytics or telemetry.
- Remote AI APIs.
- Retrieval-augmented generation.
- Internet browsing.
- Plugins or tool calling.
- Voice assistants.
- Image generation.
- Complex model management.
- General-purpose AI assistant functionality.
- Unnecessary administration interfaces.

Avoid scope creep.

## 6. Supported platforms

### Windows

Primary desktop target:

- Windows x64.
- Modern supported Windows versions.
- CPU-based local inference.
- Self-contained distribution wherever practical.
- No separately installed Python, Ollama or inference service.
- No separately installed .NET runtime where self-contained packaging is supported.

Prepare:

- Portable ZIP distribution.
- Installable Windows package.
- Microsoft Store-compatible MSIX packaging or another officially supported submission mechanism.

### Android

Primary mobile target:

- Android ARM64.
- CPU-based local inference.
- Touch-friendly interface.
- Responsive layouts.
- Appropriate lifecycle and memory management.
- Safe handling of application backgrounding.
- No unnecessary Android permissions.

Prepare:

- Installable APK for owner testing.
- Google Play-compatible Android App Bundle.
- Native library packaging compatible with current Google Play requirements.

Investigate and verify current Android target SDK, native ABI, memory-page alignment, application signing and store submission requirements using official documentation.

Do not assume historical store requirements remain current.

### Other platforms

Do not implement macOS, Linux or iOS support in this release.

Avoid unnecessary architectural decisions that permanently prevent future platform support.

## 7. Preferred technology stack

Use:

- C#.
- .NET 10.
- Avalonia UI.
- llama.cpp or a suitable maintained .NET integration backed by llama.cpp.
- GGUF model format.
- Git.
- GitHub Actions.

Prefer shared application logic and shared presentation components across Windows and Android.

Investigate maintained inference bindings before implementing custom native interoperability.

Prefer an existing compatible, appropriately licensed binding if it satisfies the requirements reliably.

If custom native interoperability is necessary, keep it small, isolated, documented and tested.

Use a simple, maintainable architecture appropriate to the size of the application.

Do not introduce enterprise frameworks, excessive abstractions, microservices or unnecessary design patterns.

Pin dependency and native engine versions where appropriate to support reproducible builds.

If the preferred technology stack contains a genuine compatibility blocker, investigate reasonable alternatives. Document any necessary deviation, its rationale and its consequences.

## 8. Local language model

The model is a core component of the product.

Investigate suitable small instruction-tuned language models that:

- Support local inference through llama.cpp.
- Are available in GGUF format or can be reproducibly converted.
- Have redistribution-compatible licences.
- Perform adequately on ordinary CPUs.
- Can generate short, coherent analogies.
- Have sufficiently useful knowledge of Middle-earth.
- Can operate within realistic desktop and mobile memory constraints.

Initially investigate models approximately within the 0.3B–1.5B parameter range.

Smaller models are preferred if their quality is sufficient.

Use a suitable quantisation format, initially investigating 4-bit variants.

Do not select a model purely because it has the highest parameter count or benchmark score.

Evaluate candidate models against the actual product requirements.

Where practical, compare at least two candidates.

Record:

- Model identity and version.
- Original model source.
- Licence.
- Quantisation format.
- Download size.
- Checksum.
- Inference compatibility.
- Measured response quality.
- Measured performance on available hardware.
- Known limitations.

Do not redistribute a model unless its licence and relevant conditions have been verified.

Maintain a model manifest and model card.

Do not commit large model binaries to normal Git history.

Use reproducible model acquisition scripts and verified release packaging.

## 9. Model personality and behaviour

The model should consistently relate ordinary situations to Middle-earth through original analogies.

Its personality should be:

- Witty.
- Warm.
- Occasionally dry.
- Brief.
- Creative.
- Accessible.
- Recognisably knowledgeable about Middle-earth where possible.

Responses should normally be one to four sentences.

Avoid unnecessary essays, repetitive introductions and excessive role-playing.

Do not require the user to explicitly request a Tolkien analogy.

The model should avoid claiming to be an official Tolkien product or impersonating a real person.

Do not reproduce lengthy copyrighted passages or film dialogue.

Do not intentionally fabricate obscure lore and present it as established fact.

The application is an entertainment product, not a reliable factual reference.

For medical emergencies, imminent danger, self-harm, or similarly serious situations, the entertainment personality must not take precedence over appropriate safety-oriented responses. Implement and test proportionate safeguards, and document their limitations. Do not claim that a small local model provides comprehensive safety guarantees.

Use an appropriately engineered system prompt for the initial release.

Actual fine-tuning is not required for V1.

If fine-tuning is investigated, keep it optional and isolated from the release-critical path. Do not describe a prompted pretrained model as a newly trained custom language model.

## 10. Model evaluation

Create a reproducible evaluation dataset containing original prompts across categories including:

- Everyday life.
- Software engineering.
- Workplace situations.
- Technology.
- Relationships.
- Household problems.
- Travel.
- Food.
- Absurd hypothetical situations.
- Ambiguous requests.
- Attempts to override the intended personality.
- Serious situations requiring appropriate handling.

Include at least 50 meaningful evaluation prompts.

Define a practical evaluation rubric covering:

- Relevance to the input.
- Middle-earth analogy quality.
- Coherence.
- Humour.
- Brevity.
- Repetition.
- Factual plausibility.
- Appropriate handling of serious situations.

Distinguish automated checks from subjective evaluation.

Do not fabricate evaluation scores.

Where feasible, execute real inference against candidate models and retain representative outputs.

Provide a reproducible evaluation command or script.

## 11. Performance objectives

Optimise for a small, accessible local AI application.

Initial aspirational targets:

- Model size below approximately 1 GB.
- Total distribution size as small as practical.
- Usable operation on Windows systems with 8 GB RAM.
- Investigate feasibility on Windows systems with 4 GB RAM.
- Usable operation on reasonably modern ARM64 Android devices.
- No dedicated GPU requirement.
- Responsive application startup.
- Responsive streaming generation.
- Controlled context length.
- Predictable memory consumption.
- Safe cancellation.

These are engineering objectives, not guaranteed product claims.

Measure actual performance wherever the available environment permits.

Record hardware specifications and test conditions alongside results.

Do not publish unsupported minimum hardware requirements or fabricated benchmarks.

Prefer reliable CPU inference over optional GPU acceleration for the initial release.

## 12. Offline operation and privacy

After installation and any explicitly disclosed initial model acquisition, the application must be capable of operating entirely offline.

Prefer distributions that include the model so users can begin immediately without a separate download.

If store package-size restrictions prevent this, investigate official asset delivery mechanisms or a clearly disclosed first-run model download.

Any acquired model must be integrity-checked before use.

The application must not transmit:

- User prompts.
- Generated responses.
- Conversation history.
- Device identifiers.
- Usage analytics.

Do not include telemetry, advertising SDKs or remote inference.

Avoid requesting network permissions unless required by a documented model acquisition mechanism or applicable platform functionality.

Create an accurate privacy policy suitable for eventual store submission.

Verify offline operation where practical.

## 13. Visual design and branding

Create an original, polished fantasy-inspired visual identity.

Design direction:

- Deep forest greens.
- Charcoal backgrounds.
- Restrained antique gold accents.
- Subtle parchment-inspired details.
- Elegant, highly readable typography.
- Minimal visual clutter.
- Original fantasy-inspired iconography.
- Modern application usability.

The design should feel atmospheric without resembling a dated fantasy website.

Use original graphical assets or assets with verified redistribution-compatible licences.

Create:

- Application icon.
- Appropriate platform icon variants.
- Original logo or wordmark.
- Consistent colour palette.
- Desktop and mobile layouts.
- README branding assets.
- Store listing graphical assets where practical.

Do not use official Tolkien logos, film screenshots, actor likenesses, copied maps, protected illustrations or assets extracted from existing games or films.

Do not imply official endorsement.

Treat The Wandering Wizard as a provisional working name pending owner review and appropriate trademark checks.

Ensure reasonable accessibility, including keyboard navigation on desktop, readable contrast and appropriately sized touch targets.

## 14. Intellectual property and distribution readiness

The intended application references Middle-earth as the subject of humorous analogies.

Public and commercial distribution may introduce intellectual property considerations beyond private experimentation.

Document these considerations in `docs/LEGAL_CONSIDERATIONS.md`.

Include:

- Original branding decisions.
- Third-party asset licences.
- Base model redistribution conditions.
- Dependency licences.
- Potential trademark and copyright considerations.
- Any attribution requirements.
- Store listing wording that requires owner review.
- A clear unofficial, unaffiliated status.

Do not claim that the project has received legal clearance.

Flag unresolved intellectual property issues as release approval requirements.

Keep the personality configuration sufficiently isolated that the owner could replace the Middle-earth-specific personality with an original fantasy personality if required for distribution.

## 15. Repository structure

Create a professional repository structure appropriate to the implementation.

Suggested structure:

```text
WanderingWizard/
  src/
  tests/
  native/
  models/
  assets/
  scripts/
  packaging/
    windows/
    android/
  docs/
    architecture/
    portfolio/
    store/
  .github/
    workflows/
  AGENTS.md
  SPECIFICATION.md
  PROGRESS.md
  RESUME.md
  DECISIONS.md
  EXPERIMENT_LOG.md
  README.md
  LICENSE
  THIRD_PARTY_NOTICES.md
  MODEL_CARD.md
  PRIVACY.md
  SECURITY.md
  CONTRIBUTING.md
  CHANGELOG.md
```

Adapt this structure where justified.

Use the MIT licence for original application source code unless a dependency or other legal consideration requires a different approach.

Clearly distinguish application source licensing from model, native library and asset licensing.

Maintain appropriate `.gitignore` rules.

Do not commit secrets, signing credentials, private keys, machine-specific paths, temporary build outputs or unnecessary binary artifacts.

## 16. Engineering quality

Maintain:

- Clear separation between presentation and inference.
- Testable application logic.
- Appropriate asynchronous programming.
- Thread-safe inference lifecycle management.
- Proper cancellation.
- Deterministic resource disposal.
- Input validation.
- Bounded context and generation limits.
- Graceful recovery from model-loading failures.
- Meaningful error reporting.
- Cross-platform path handling.
- Appropriate native library loading.
- Secure dependency acquisition.

Avoid blocking the UI thread during model loading or generation.

Handle application shutdown and Android lifecycle changes safely.

Do not introduce unnecessary architectural complexity.

Use structured diagnostics without recording private user conversations by default.

## 17. Testing strategy

Implement appropriate automated tests covering:

- Prompt construction.
- Personality configuration.
- Conversation state.
- Context truncation.
- Generation cancellation.
- Error handling.
- Model manifest validation.
- Model checksum verification.
- Platform-independent application logic.
- Inference lifecycle management.
- Packaging configuration where practical.

Use mocks only where appropriate for isolated unit tests.

Include genuine inference integration tests using a real compatible model.

Distinguish mock-based tests from real inference tests.

Verify:

- Windows application build.
- Windows application startup where possible.
- Actual Windows inference.
- Android application build.
- Android native library inclusion.
- Android package structure.
- Android inference on an emulator or device if available.
- Offline behaviour.
- Release artifact integrity.

Do not report Android runtime acceptance as passed unless actual Android runtime testing occurred.

Create a concise manual owner acceptance checklist for anything requiring physical hardware, graphical interaction or unavailable environments.

Record all skipped, blocked or failed tests with reasons.

## 18. Windows release packaging

Investigate and implement a reproducible Windows release pipeline.

Produce where possible:

- Self-contained Windows x64 release build.
- Portable ZIP.
- Installer or MSIX package.
- Microsoft Store-compatible packaging configuration.
- SHA-256 checksums.
- Installation instructions.
- Uninstallation instructions.

Verify that required native libraries and model assets are included or acquired through the documented mechanism.

Avoid requiring users to install development tools.

Do not create or use production signing credentials without owner approval.

Clearly distinguish unsigned development packages from signed distributable packages.

Prepare instructions for eventual Microsoft Partner Center submission.

## 19. Android release packaging

Investigate and implement a reproducible Android release pipeline.

Produce where possible:

- ARM64 Android application.
- Development APK.
- Release APK or appropriate testing package.
- Google Play-compatible AAB.
- Native inference libraries.
- Appropriate model asset delivery configuration.
- Required application icons and metadata.

Verify current official Google Play requirements, including:

- Target SDK.
- Native architecture.
- Native memory-page compatibility.
- Package and asset size limits.
- Signing.
- Privacy and data safety declarations.
- AI-generated content policies and any applicable reporting requirements.
- Content rating.
- Developer account and testing prerequisites.

Do not bypass or misrepresent store requirements.

Do not generate, expose or commit production signing secrets.

Prepare owner instructions for signing, testing and eventual Google Play Console submission.

## 20. GitHub Actions and reproducibility

Create appropriate CI workflows for:

- Dependency restoration.
- Application builds.
- Automated tests.
- Windows release packaging.
- Android release packaging where feasible.
- Artifact checksum generation.
- Release artifact collection.

Use supported runner environments.

Pin dependencies and important workflow components appropriately.

Do not automatically publish public releases or deploy to application stores.

Where build environments require unavailable credentials, document the requirement and provide safe placeholders.

Ensure a developer can reproduce the build using documented commands.

Prefer scripts that clearly detect missing prerequisites and explain how to resolve them.

## 21. Professional README

The README is a significant portfolio deliverable.

Create a polished, visually attractive, technically accurate README that includes:

- Original project branding.
- A concise and entertaining introduction.
- The purpose of the application.
- Actual application screenshots where obtainable.
- Example conversations.
- Key features.
- Supported platforms.
- Installation instructions.
- Verified hardware requirements or clearly labelled preliminary estimates.
- Architecture overview.
- Mermaid architecture diagram.
- Local inference explanation.
- Model information.
- Privacy characteristics.
- Build instructions.
- Test instructions.
- Performance results where measured.
- Known limitations.
- Licence and attribution information.
- Unofficial and unaffiliated status.
- A link or reference to the autonomous engineering case study.

Use tasteful formatting.

Avoid excessive badges, exaggerated marketing claims and generic AI-generated filler.

Do not invent screenshots, release URLs, download statistics, benchmark results or completed store listings.

If screenshots cannot be captured, create a documented screenshot checklist and clearly distinguish design mockups from real application captures.

The README should appeal both to ordinary users and prospective software engineering employers.

## 22. Portfolio case study

Create:

`docs/portfolio/AUTONOMOUS_ENGINEERING_CASE_STUDY.md`

Working title:

**One Prompt, Two Platforms: An Experiment in Autonomous Software Engineering**

Document:

- Project motivation.
- Initial requirements.
- The original single-prompt experiment.
- Model and execution configuration, where known.
- Architecture decisions.
- Native interoperability challenges.
- Local model selection.
- Cross-platform engineering.
- Packaging and distribution challenges.
- Testing methodology.
- Performance measurements.
- Licensing considerations.
- Autonomous decisions.
- Human interventions.
- Unresolved limitations.
- Lessons learned.

Include appropriate architecture and deployment diagrams.

Do not exaggerate the agent's autonomy or invent metrics.

Record credit usage only if reliable usage information is available. Otherwise, provide a field for the owner to complete.

Do not infer elapsed time from unreliable information.

Clearly distinguish:

- AI-generated implementation.
- Human-provided requirements.
- Human interventions.
- Automated verification.
- Manual verification.
- Work that remains incomplete.

The case study should demonstrate engineering judgement rather than merely celebrating AI-generated code.

## 23. Store listing preparation

Prepare draft store listing materials for Microsoft Store and Google Play.

Include:

- Application title.
- Short description.
- Full description.
- Feature summary.
- Privacy policy.
- Content rating considerations.
- Screenshot requirements.
- Icon and graphical asset requirements.
- Installation requirements.
- Offline operation explanation.
- Model limitations.
- Unofficial status.
- Submission checklist.

Store listing text must accurately reflect the implemented product.

Do not publish or submit these materials.

## 24. Internal implementation roadmap

Work autonomously through the following internal milestones.

### Milestone 0 — Environment and feasibility

Inspect available development tools, SDKs, hardware and repository state.

Establish technical feasibility and identify missing prerequisites.

Create persistent project documentation.

### Milestone 1 — Architecture and scaffolding

Create the solution, application structure, tests and shared architecture.

Verify initial builds.

### Milestone 2 — Model and inference proof of concept

Select an appropriately licensed candidate model.

Implement and verify genuine local inference.

Evaluate model behaviour.

Prioritise proving inference before investing heavily in visual polish.

### Milestone 3 — Functional application

Implement the complete essential conversational experience.

Integrate the model personality and generation lifecycle.

Verify Windows operation.

### Milestone 4 — Android integration

Implement and verify Android native inference integration.

Address platform-specific lifecycle, packaging and memory constraints.

### Milestone 5 — Visual polish

Implement original branding, responsive layouts, accessibility and usability improvements.

Keep the application minimal.

### Milestone 6 — Verification

Expand automated tests, execute model evaluations, investigate failures and measure performance.

### Milestone 7 — Distribution

Prepare Windows and Android release artifacts, reproducible packaging scripts and CI workflows.

### Milestone 8 — Documentation and portfolio

Complete the README, technical documentation, privacy policy, model card, attribution and portfolio case study.

### Milestone 9 — Final release readiness audit

Review the original specification against the actual implementation.

Resolve outstanding issues where practical.

Prepare final owner acceptance and publication instructions.

These milestones are internal execution checkpoints, not approval gates.

Continue automatically between milestones unless a genuine blocker requires owner intervention.

## 25. Definition of done

The project is complete only when the following have been achieved or explicitly identified as blocked:

- Professional repository structure.
- Functional Windows application.
- Functional Android implementation.
- Genuine local language model inference.
- Middle-earth-focused entertainment personality.
- Original visual branding.
- Minimal and intuitive user interface.
- Appropriate offline operation.
- Automated tests.
- Real inference verification.
- Reproducible builds.
- Windows release packaging.
- Android release packaging.
- Store submission preparation.
- Verified model and dependency licensing information.
- Privacy documentation.
- Professional README.
- Technical architecture documentation.
- Portfolio case study.
- Manual acceptance checklist.
- Clean Git working state where practical.
- Meaningful local Git commit history.

Do not declare complete success if essential functionality remains unverified.

Distinguish implemented, verified, partially verified, blocked and deferred requirements.

## 26. Final owner handover

At the end of autonomous execution, provide a concise but comprehensive handover containing:

1. Overall project status.
2. Implemented functionality.
3. Actual verification results.
4. Selected model and rationale.
5. Build and packaging commands.
6. Exact paths to generated artifacts.
7. Windows testing status.
8. Android testing status.
9. Known defects and limitations.
10. Autonomous decisions requiring owner review.
11. Required manual acceptance tests.
12. Outstanding legal or licensing considerations.
13. Git commit summary.
14. GitHub publication instructions.
15. Microsoft Store submission instructions.
16. Google Play submission instructions.
17. Recommended next actions.
18. Experiment metrics, where available.

Do not perform external publication.

## 27. Execution priorities

When making trade-offs, prioritise in this order:

1. Genuine working local inference.
2. Reliable and safe application behaviour.
3. Minimal user-facing complexity.
4. Windows and Android functionality.
5. Reproducible distribution.
6. Maintainable implementation.
7. Professional visual presentation.
8. Accurate documentation.
9. Optional enhancements.

Prefer completing a small, coherent product over implementing an ambitious but unfinished one.

Avoid repeatedly rewriting working components without a concrete engineering reason.

Do not spend disproportionate effort on optional features.

When troubleshooting, use evidence-driven diagnostics and bounded retries. If an approach repeatedly fails, investigate alternatives or document the blocker and continue independent work.

Preserve the original experiment objective throughout execution.

Begin immediately with environment inspection, persistent project documentation and feasibility investigation. Continue autonomously through the implementation roadmap as far as the available environment and execution allowance permit.

Do not stop after planning.