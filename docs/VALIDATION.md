# Validation and provenance

Updated 2026-12-10. Current working source: V4.1 baseline plus the approved left-side destination revision. This is not a new numbered release; UI/log identifiers still say V4 and the embedded application version is 1.0.

## Clean GitHub main experiment

The author cloned main at `a6cf08e1f5a712ae065d259e71dea4ef0adb7e33` into a new directory with no Library cache, imported and built using Unity 6000.6.11f1, then ran the native ARM64 Player without capture instrumentation.

- Build exit 0; EXE PE AA64; Editor PE AA64.
- Player exit 0; runtime process Arm64; native Windows machine AA64.
- Fresh report PASS with released, fell, groundContact and settled true.
- [Report](evidence/clean-main-arm64.json).

The tested destination was the previous default X=-1.5,Z=1.5. This is same-device author clean-clone reproduction, not another developer's independent reproduction.

The initial author collector mishandled PowerShell automatic JSON DateTime conversion and falsely rejected the fresh report. Saved timestamps and raw evidence were subsequently checked using invariant string-date parsing. The simulation itself passed. The corrected whole wrapper was not rerun.

## Approved left-side destination

The user approved green destination X=-2.0,Z=-1.5 with blue cargo X=2.0,Z=0.0, leaving placement visible to the left of the base.

A separate ARM64 recording copy used this revised default and passed the same transfer/physical checks. See [recording-run report](evidence/left-destination-recording.json). The GIF at images/robot-transfer-demo.gif contains actual continuous rendered frames from this run: 25.3 seconds, 1120x630, 10 fps.

The recording copy only exposed the existing Begin method for automation and added a start/frame-capture helper. Canonical source contains no capture helper. This pass does not replace a clean GitHub-source test after committing and publishing the new default.

## Earlier evidence

[The V4 report](evidence/v4-arm64-reference.json) is retained as historical evidence. An early V4.1 run ended without a final result; the later clean-main test supersedes that incomplete default-run evidence for its exact commit.

An earlier static-image capture used a helper that produced a SendMessage argument diagnostic. That helper is not used by the current GIF and is not included in the source repository.

## Remaining work

- Clean-clone/build/run the feature branch before merge, then validate updated main after merge.
- Independent developer reproduction and testing on other WoA hardware.
- Failure, timeout, cancellation, early-close and coordinate regression tests.
- Validate the optional algorithm exercises before presenting their outcomes as tested.
- Repair legacy x64 wrapper defaults before promoting them for ARM64 automation.
- Align product, UI, report and source version identifiers.

Contact is latched rather than continuously revalidated. A verifier timeout does not necessarily stop interactive motion. This project makes no benchmark or speedup claim.
