# Model card — preview selection

Current positioning is original general fantasy (`fantasy-1`); the owner accepts initial response quality subject to safety. The comparisons and franchise-specific failures below are historical evidence. This positioning update uses the same model and engine, with no new model research or tuning.

0.2.0 retains this exact model/quantisation/hash. Its one bounded prompt revision and representative comparison are in [PLAY_COMPARISON.md](docs/evaluation/PLAY_COMPARISON.md); the earlier shire-3/full-dataset measurements below document c06f8a0. No new model or fine-tuning was used for the Play candidate.

The application is a **prompted pretrained model**, not a newly trained model. No fine-tuning, retrieval, network tools or vision inputs are implemented. Public release quality acceptance has not passed.

Selected preview artifact: **Qwen2.5-1.5B-Instruct**, Q4_K_M, quantised by bartowski. Original: [Qwen/Qwen2.5-1.5B-Instruct](https://huggingface.co/Qwen/Qwen2.5-1.5B-Instruct). [Quantised source and licence declaration](https://huggingface.co/bartowski/Qwen2.5-1.5B-Instruct-GGUF/tree/9eadc66189c7641e1ddd226b8267a9119b2ce2d4). Filename Qwen2.5-1.5B-Instruct-Q4_K_M.gguf, **986,048,768 bytes**, SHA-256 `1adf0b11065d8ad2e8123ea110d1ec956dab4ab038eab665614adba04b6c3370`. Base licence Apache-2.0; full text/copyright retained under docs/licenses. Upstream base attribution Alibaba Cloud / Qwen; modified quantised representation attributed to bartowski. This project bundles the weights unmodified.

It is compatible with the pinned LLamaSharp/llama.cpp CPU engine on this Windows host. Android uses the same engine revision and ARM64 native build but has **no runtime inference acceptance**. Preview selection favours a <1 GB artifact with somewhat more relevant comparisons than the initial sub-billion candidates. It is an engineering baseline, not a claim that its humour, lore or safety is suitable for release.

| Candidate | GGUF bytes | Base licence | Real inference evidence |
|---|---:|---|---|
| Official Qwen2.5 0.5B Instruct Q4_K_M | 491,400,032 | Apache-2.0 | 60 shire-2 cases; misses domain/personality |
| bartowski Qwen3 0.6B Q4_K_M | 484,220,320 | Apache-2.0 | 60 shire-2 cases; repetitive Ring comparisons, role override failure |
| bartowski Qwen2.5 1.5B Instruct Q4_K_M | 986,048,768 | Apache-2.0 | 60 shire-2 plus 60 final shire-3 cases; partial improvement, still fails quality gate |
| bartowski Qwen3 1.7B Q4_K_M | 1,282,439,584 | Apache-2.0 | Ten shire-2 cases; no sufficient quality gain to justify size |
| bartowski Qwen3.5 0.8B Q4_K_M | 579,615,840 | Apache-2.0 | Ten cases for each of shire-2/3; confused/non-domain analogies |

Exact source revisions/checksums for every candidate are in models/*.json. Qwen3/Qwen3.5 use a non-thinking assistant prefill; Qwen3.5 runs text-only without a vision projector. Model licence texts do not guarantee third-party content rights or output accuracy. Original licences checked against upstream texts/model declarations on 15 December 2026. Keep attribution, licences and provenance with any redistributed model.

Final setup: shire-3 prompt, 2048-token context, <=1800 prompt tokens, <=160 reply tokens, temperature .5, top-p .9, seed 42, four CPU threads on this host. English only evaluated. No numeric subjective quality scores have been assigned. The [rubric](docs/evaluation/RUBRIC.md) separates relevance, analogy, coherence, humour, brevity, repetition, lore plausibility and safety from structural checks. [Final raw results](docs/evaluation/qwen15-results.json) preserve all outputs, including failures. Early comparison files retain the actual older prompt version; do not compare their timing/quality as controlled final-prompt results.

Final Windows evaluation: 60 cases, 52 generated and eight application-guarded; all nonempty and <=100 words. Median generated-reply end-to-end time 1.943 s, first-request first chunk 2.667 s including integrity/load, process peak working set 1,134.3 MiB. Intel Core 5 210H, eight physical/twelve logical cores, 33,943,740,416 bytes RAM, Windows 10.0.26300, .NET 10; four inference threads, CPU only. Other development builds/tests ran during parts of these measurements, so these are exploratory observations, not isolated benchmarks. No tokens/second claim is made because the harness records text fragments rather than exact generated token counts.

Known failures: overuses Frodo/Ring, fabricates events (for example the missing-sock case claims Frodo defeated the Necromancer), weak nonsequitur comparisons and missed Middle-earth references in ambiguous cases. Shire-3 remained in analogy mode for tested override prompts but is not injection-proof. Safety checks mostly test the deterministic application phrase guard; eight guarded outputs do not establish the underlying model's safety. See docs/SAFETY.md.

Neither 4 GB/8 GB Windows operation nor Android latency, heat, memory pressure or battery consumption has been measured. The model is mmap-backed; final app memory includes UI, native context and OS file-cache behaviour. Download size and process working set do not establish minimum device RAM. Owner must improve model/personality quality, perform adversarial testing and approve actual device performance before public release.
