# Publication and licensing record

Updated: 2026-12-26.

## Publication decision

On 2026-12-26, the project owner confirmed that the review raised no remaining publication blocker and authorized public release. This records the owner's confirmation and publication decision; no separate Unity approval letter or legal opinion is attached to this repository.

The earlier review identified questions about Unity use classification, Runtime distribution, end-user terms and accompanying notices. The owner's subsequent confirmation supersedes the earlier pending-publication status. Contributors and downstream distributors remain responsible for their applicable rights and obligations.

## License scope and provenance

- Original project contributions use the [MIT License](../LICENSE).
- Unity Runtime, Mono/.NET libraries and Microsoft runtime components retain their own terms. The project MIT License does not relicense those components.
- [Source and asset provenance](SOURCE_PROVENANCE.md) records the AI-assisted project workflow, generated assets, dependencies and component origins.
- [Third-party notices](../THIRD_PARTY_NOTICES.md) identify the applicable attribution and component documentation.

## Preview 2 packaging

`v0.1.0-arm64-preview.2` carries the same tested EXE and runtime files built from `09d2183`, with updated publication documentation. The release tag identifies the documentation/packaging revision; `PACKAGE-INFO.json` inside the ZIP identifies the runtime source revision and packaging commit separately.

The complete ZIP includes the project MIT License, third-party scope notice, provenance and publication record, and Unity's unmodified [Windows Mono Player 6000.7.1f1 notice report](licenses/Player-Windows-Mono-6000.7.1f1.pdf). The report is Unity's platform/backend component list, not an independent per-assembly ARM64 SBOM. `SHA256SUMS.txt` accompanies the download.

Preview 1 remains a historical package. Its original ZIP does not contain the complete notice documentation included in Preview 2; use Preview 2 for the current download.

## Reference terms and component information

- [Unity Editor Software Terms](https://unity.com/legal/editor-terms-of-service/software).
- [Unity licensing compliance guidance](https://unity.com/pages/license-compliance).
- [Unity Industry/Entertainment FAQ](https://unity.com/legal/editor-terms-of-service/software/faq).
- [Unity FOSS compliance guidance](https://support.unity.com/hc/en-us/articles/17460868237588-How-can-my-app-comply-with-FOSS-licenses).
- [Exact-version Unity Player notice report](licenses/Player-Windows-Mono-6000.7.1f1.pdf).
- [Microsoft Visual C++ redistribution guidance](https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files).
