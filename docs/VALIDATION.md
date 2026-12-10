# Validation and provenance

Prepared 2026-12-10. Project baseline: V4.1 (yellow marker removed). This file separates source inspection, historical runtime evidence and pending reproduction.

## Historical V4 evidence

Evidence/v4-arm64-reference.json in this docs directory records the previous V4 ARM64 run on 2026-12-10T19:59:12.8216492Z. It reports Arm64 process architecture, native host machine AA64 and PASS with released/fell/groundContact/settled true. EXE PE inspection separately found AA64. This is historical evidence, not a test of the current uncommitted repository copy.

## V4.1 status

V4.1 source built as ARM64, but the saved uninstrumented run had initialization and shutdown without a final PASS/FAIL. Clean-source end-to-end validation remains pending.

The documentation images were captured from a V4.1-based copy with temporary capture code and a LastResult field. That run logged VERIFICATION_PASS, but SendMessage also attempted to call the verifier Begin method without its required argument. This capture diagnostic is not part of canonical source. The repository includes no capture helper. Images illustrate the UI, not a clean-release validation claim.

## Known testing gaps

- Clean repository import and ARM64 rebuild on this and another WoA device.
- Fresh report collection linked to a source commit and Player checksum.
- Confirm failure, timeout, cancellation and early-close behavior.
- Test different cargo/destination coordinates.
- Repair legacy x64 wrapper defaults before promoting them for ARM64 automation.
- Align product, UI, report and source version identifiers.

The runtime has a 60-second test timeout, but interactive motion can continue after it. Contact is latched, not continuously revalidated. There is no performance comparison.
