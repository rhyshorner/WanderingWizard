# Third-party notices

Original application source and original path/star/staff artwork: © 2026 Rhys Horner, MIT (LICENSE). This does not relicense models, native engines, fonts, runtimes or framework dependencies.

| Component | Licence / provenance |
|---|---|
| Avalonia 12.2.1 and Fluent2 | MIT, AvaloniaUI Project |
| LLamaSharp 0.30.0 | MIT, SciSharp contributors; docs/licenses/LLamaSharp-MIT.txt |
| llama.cpp c0c7e147e7efa6c5858754b47259ba4880f8a906 | MIT, upstream contributors; docs/licenses/llama.cpp-MIT.txt |
| Qwen2.5-1.5B-Instruct, selected preview model | Apache-2.0, Alibaba Cloud / Qwen; quantisation by bartowski; immutable models/qwen15.json; docs/licenses/Qwen2.5-1.5B-Apache-2.0.txt |
| Qwen2.5 0.5B and Qwen3 0.6B/1.7B, evaluation candidates | Apache-2.0 base models; exact model/quantiser attribution in manifests/model card |
| Inter, bundled by Avalonia.Fonts.Inter | SIL Open Font License 1.1; preserve upstream font notice |
| .NET runtime and Microsoft managed libraries | MIT and associated third-party notices, per runtime/package distributions |
| SkiaSharp, HarfBuzzSharp and native rendering dependencies | MIT package wrappers and upstream component notices; collect package licence files and native third-party notices |
| AndroidX/Android dependencies | Apache-2.0 and other expressions/files recorded by package inventory |
| Windows app-local Visual C++ runtime | Microsoft proprietary redistributable terms, separate from source MIT; installed Visual Studio Redist/MSVC x64 release files only |

`scripts/Export-DependencyNotices.ps1` reads restored runtime package manifests, records exact versions, licences, authors, copyright, source commits and NuGet content hashes, and collects shipped licence/notice files. Packaging includes this inventory and docs/licenses. Runtime distribution includes .NET's licence/third-party files. These records must be inspected when updating dependencies; no blanket legal clearance is implied.

Tolkien-related names and settings belong to their respective rights holders. This project is unofficial and unaffiliated. No rights to third-party fictional properties or endorsement are granted by the application licence.
