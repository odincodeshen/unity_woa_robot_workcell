# Validation and provenance

Updated 2026-12-14. Current working source: V4.1 baseline plus the approved left-side destination revision. This is not a new numbered release; UI/log identifiers still say V4 and the embedded application version is 1.0.

## Standalone LP1 publication check (2026-12-14)

Runtime source `b4da872a3e2a09e4230f86fb377974f937cd16cd` was checked out into a new worktree with no Library cache. Unity 6000.6.11f1 built it using `BuildWorkcell.RunArm64`; build exit was 0. No Crawler or ML policy assets are included in this standalone LP1 source.

The uninstrumented Player ran with `-batchmode -selftest -screen-fullscreen 0` and a separate log file. Graphics remained enabled. Editor and Player PE headers were AA64; the running Player reported Arm64 and Windows native machine AA64. Player exit was 0, the report timestamp was fresh, the log contained the completion marker, and released, fell, groundContact and settled were all true.

See the [validation summary and binary hashes](evidence/lp1-standalone-validation.json) and [runtime report](evidence/lp1-standalone-report.json). Build outputs and raw author logs are not distributed in this source repository. Release preparation changes documentation and adds these reports; runtime scripts, shader and package manifests remain unchanged from the tested commit. The build tool regenerates the scene as documented in README.

This is a same-device author check. Another developer's independent reproduction, manual UI regression and Learning Path site publication remain separate, pending checks. The legacy PowerShell wrappers remain unvalidated; the documented ARM64 menu is the reader build workflow.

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

The recording copy only exposed the existing Begin method for automation and added a start/frame-capture helper. Canonical source contains no capture helper. A subsequent clean-feature test of the revised default passed; its evidence is recorded below. Recording and clean-test reports remain separate.

## Earlier evidence

[The V4 report](evidence/v4-arm64-reference.json) is retained as historical evidence. An early V4.1 run ended without a final result; the later clean-main test supersedes that incomplete default-run evidence for its exact commit.

An earlier static-image capture used a helper that produced a SendMessage argument diagnostic. That helper is not used by the current GIF and is not included in the source repository.

## Remaining work

- Independent developer reproduction and testing on other WoA hardware.
- Manual GUI failure/Reset/timeout checks, early-close handling and broader coordinate regression; injected CLI cases are documented below.
- Validate the optional algorithm exercises before presenting their outcomes as tested.
- Repair legacy x64 wrapper defaults before promoting them for ARM64 automation.
- Align product, UI, report and source version identifiers.

Contact is latched rather than continuously revalidated. A verifier timeout does not necessarily stop interactive motion. This project makes no benchmark or speedup claim.

## Clean feature-branch test

Feature commit 968e5c5b6e0fb0d5a71bcfe443e56dce891f55da was cloned into a fresh directory and built without source edits or capture instrumentation. The ARM64 build exited 0; the new Player has PE AA64.

The first interactive run returned 0 without a fresh report or completion marker. It is an incomplete attempt, not PASS; the reason is unknown. The same EXE then passed with -batchmode -selftest and graphics enabled (no -nographics). Player exit 0, runtime Arm64, fresh JSON PASS and all four physical flags true. Direct3D 12 initialized on NVIDIA RTX Spark N1X.

See [clean-feature validation summary](evidence/left-default-clean-validation.json) and [runtime report](evidence/left-default-clean-report.json). The summary includes hashes of the EXE, UnityPlayer.dll and Assembly-CSharp.dll; the EXE stub alone does not identify the project code. The report timestamp records the actual UTC test time.

This closes the same-device author clean-build/default-run gap for the tested feature commit. It does not establish manual UI behavior, negative-path coverage, independent reproduction or main-after-merge success.

## Injected negative-path tests (2026-12-11)

A fresh feature clone at 40bd607cfa9561b6401531f16914772a96a9acde was built with one additional NegativeCaseProbe component in an isolated workspace. Original Workcell.cs, SimulationVerifier.cs, shader and Editor build sources were unchanged. The probe is not included in production Assets.

Each case used a separate ARM64 Player with -batchmode -selftest and graphics enabled. The expected simulation outcome is FAIL and native exit 1; testPass=true means that expected failure was correctly detected.

| Injected case | Method | Observed report | Exit | Test expectation |
|---|---|---|---:|---|
| Grasp failure | Move cargo away from fixed pickup waypoint | Failed: cargo outside grasp range | 1 | Met |
| Cancel | Call existing ResetDemo after two realtime seconds | Cancelled by reset | 1 | Met |
| Timeout | Set timeScale=0 and wait for real watchdog | Timeout after 60 seconds, report duration 60.005 s | 1 | Met |

See [suite results](evidence/negative-paths/suite-results.json), [grasp report](evidence/negative-paths/grasp_failure-report.json), [cancel report](evidence/negative-paths/cancel-report.json) and [timeout report](evidence/negative-paths/timeout-report.json).

All reports were fresh, runtime architecture was Arm64, injected conditions were confirmed, and verifierRunning was false at exit. Grasp/cancel also returned the movement step to -1. Timeout left movement step 0 before the CLI exited. This confirms report/exit behavior but does not show that an interactive timeout stops movement; that remains a known source limitation.

These are instrumented method/fault-injection tests. They do not validate mouse clicks, the legacy Verify.ps1 wrapper, independent reproduction or every failure scenario. Durations are functional timing observations, not platform performance comparisons.
