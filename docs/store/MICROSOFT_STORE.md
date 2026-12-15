# Windows distribution and Microsoft Store draft

Prepared locally only. Requirements checked 15 December 2026; recheck before submission. No account, app reservation, signing, installation or store submission has been performed.

The portable ZIP is self-contained: extract all files, verify the model checksum, run WanderingWizard.exe. Delete the extracted directory to uninstall. It contains the .NET runtime and app-local Microsoft VC CRT files sourced from Visual Studio's Redist/MSVC x64 release directory. Test on a clean supported Windows x64 machine without developer tools before claiming dependency-free operation. Owner must confirm redistribution eligibility under Microsoft's terms.

The default MSIX uses a development identity and is unsigned. The packaging script adds the [special unsigned-testing publisher OID](https://learn.microsoft.com/en-us/windows/msix/package/unsigned-package) to the staging manifest. On supported Windows 11, owner testing can use an elevated PowerShell `Add-AppxPackage -Path <package.msix> -AllowUnsigned`; it affects system installation state, so it has not been run automatically. Uninstall through Settings > Apps. Do not distribute this unsigned testing identity widely. On older supported Windows, use an owner-approved trusted test certificate instead; no certificate is generated here.

`packaging/windows/AppxManifest.xml` is the Store-compatible starting configuration without the unsigned-testing OID. The owner must reserve an app in Partner Center, replace Identity Name/Publisher and version with assigned values, review the runFullTrust restricted capability and package with `scripts/Package-Windows.ps1 -StoreCandidate`. That switch omits the special OID; it does not create a trusted or signed package. Follow [MakeAppx packaging](https://learn.microsoft.com/en-us/windows/msix/package/create-app-package-with-makeappx-tool) and [signing guidance](https://learn.microsoft.com/en-us/windows/msix/package/signing-package-overview). The publisher subject must match the approved signing identity. Store certification and clean install/update/uninstall acceptance remain pending.

Draft title: **The Wandering Wizard** (provisional; trademark/owner approval required).

Short description: **Everyday predicaments, small fantasy analogies, all on your device.**

Full description draft:

> Bring a slow query, an overfull calendar or a stubborn printer to The Wandering Wizard. This original fantasy-themed novelty AI turns everyday predicaments into playful comparisons with wizards, dragons, enchanted forests, ancient kingdoms, taverns and magical quests, using a language model on your own CPU. Stream replies, stop a thought, copy an answer or start a fresh conversation. No account, remote AI or saved chat history. A local model is included for offline inference. Selected replies can be voluntarily reported after explicit confirmation. Responses may be inaccurate, repetitive or unsuitable; this is entertainment, not professional advice.

This draft describes current shared source; previous0.1 Windows artifacts are historical and were not rebuilt for the Android usability task. Initial response quality is owner-accepted subject to safety; Windows runtime/package and publication gates remain. Do not promise consistently funny or accurate replies. Installation download is roughly1GB plus framework/native assets; no validated4GB/8GB minimum RAM is claimed. CPU inference only, Windows x64; low-memory device performance remains unmeasured.

Owner submission checklist:

- Complete safety/IP/name review and Windows acceptance in docs/ACCEPTANCE.md; initial response quality is owner-accepted subject to safety.
- Confirm seller identity, ownership/contact details and appropriate distribution markets.
- Set Partner Center package identity; remove testing OID for Store/signed packages.
- Sign using owner-approved credentials outside Git; validate package with Windows App Certification Kit and clean Windows install/update/uninstall tests.
- Host approved PRIVACY.md at a real stable URL and provide support contact.
- Complete age/content rating based on generative behaviour, not just curated examples; review AI-related policies at submission.
- Use original platform icons (44/50/150/310/512 variants available). Capture actual native Windows screenshots and review model text. Existing headless captures are provenance-labelled engineering evidence, not proof of Store acceptance.
- Check feature description, model limitations, offline claim, licences and unofficial wording. Submit only after explicit owner approval.

No release URL, store rating or completed certification is claimed.
