# Verification reference

This document records the test contract, evidence and limitations for the supplied project. Guided explanations and exercises belong in the companion Learning Path.

## Owner-confirmed GUI workflow

The project owner confirmed that the Learning Path content had been validated and requested removal of draft/checkpoint wording. This confirmation is recorded on **2026-12-29**; it is the record date, not an asserted test date.

The confirmation covers the reader workflow described for **Unity 6000.7.1f1 LTS**: opening `Assets/Workcell.unity`, running the default transfer in the Editor, building and running the ARM64 Player, and using **Reset** during a transfer to inspect cancellation. The source revision under discussion is `2f7c81faa8206083d75037162c432f1d2f240592`; the packaged runtime was built from `09d2183b2be685f241f99006d55740a9866361ad`.

| Evidence source | What it establishes |
|---|---|
| Owner confirmation | Owner-reported validation of the tutorial's GUI workflow |
| Recorded automated success test | Default transfer, report fields and process exit for that recorded run |
| Recorded Reset probe | Cancellation through the existing handler; it does not exercise mouse input |

No new GUI recording, per-step JSON reports, exact test date or independently identified GUI build was supplied with the confirmation. The Editor version above identifies the tutorial procedure being confirmed, not a separately captured version observation. Preserve that distinction when assessing evidence: owner confirmation is not an assistant-observed GUI replay or another developer's independent reproduction. The earlier probe and its raw results remain unchanged.

The owner confirmation does not establish that Preview 2's separate command-line shutdown issue has been fixed. Two later self-tests generated transfer PASS reports but exited with `0xC0000005`, with Windows identifying `UnityPlayer.dll` as the faulting module. Transfer outcome and process shutdown are separate results.

## Unity 6.7.1f1 LTS revision

The candidate version is Unity **6000.7.1f1 LTS**, using its native Windows ARM64 Editor and the existing Mono Player backend. The Editor was installed alongside 6000.6.11f1; the earlier baseline was retained.

Three source files were reformatted with explanatory comments. Their C# token sequences, excluding whitespace and comments, were checked against the preceding source. Default-transfer and cancellation tests passed both before and after formatting on 6000.6.11f1. No control constants or algorithms changed.

The same tests then passed with 6000.7.1f1: the normal transfer produced PASS and exit 0; an isolated author-only probe called the existing ResetDemo handler after two realtime seconds, producing FAIL, Cancelled by reset and exit 1. This is handler-level fault injection, not mouse-input verification. The probe is excluded from the canonical Assets tree.

The final canonical project is also built and tested separately without that probe. See [LTS validation](evidence/lts-validation.json), [canonical success report](evidence/lts-pass-report.json) and [cancellation report](evidence/lts-cancel-report.json) for exact results and provenance.

### Report lifecycle

Begin initializes an in-memory record and its utc start timestamp. Complete writes the same verification-report.json on success, failure, Reset cancellation or timeout, replacing any earlier file. A run closed before Complete may leave a previous report unchanged. duration is elapsed realtime, not a performance benchmark.

### What is checked

Before pickup the cargo is dynamic. Carrying sets it kinematic and assigns its position by script. Release restores dynamic physics, after which the verifier checks downward movement, a floor-collision callback and low-speed settling, together with destination placement.

result=PASS expresses these transfer checks. Native ARM64 execution is a separate check of processArchitecture and nativeHostArchitecture. Floor contact remains latched and interactive timeout does not necessarily stop arm motion.

The 6.7 import updates dependency manifests to the Editor's compatible IDE integration and built-in module versions. It does not introduce an ML dependency. GUI validation is recorded separately in the owner-confirmation section. Compatibility with other devices and independent developer reproduction are not established by these automated tests. The legacy wrappers remain outside the recommended ARM64 workflow described below.

## Earlier Unity 6.6 reference

| Item | Recorded condition or result |
|---|---|
| Date | 2026-12-14 |
| Runtime source | `b4da872a3e2a09e4230f86fb377974f937cd16cd` |
| Unity | 6000.6.11f1, native ARM64 Editor |
| Reference device | NVIDIA RTX Spark N1X, Windows 11 build 28020 |
| Build | Fresh worktree without Library cache; `BuildWorkcell.RunArm64`; exit 0 |
| Player | PE AA64, running process Arm64, Windows native machine AA64 |
| Self-test | Fresh report PASS, all four physical flags true, completion marker present, exit 0 |

The test used default blue cargo X=2.0, Z=0.0 and green destination X=-2.0, Z=-1.5. The uninstrumented Player ran with `-batchmode -selftest -screen-fullscreen 0` and a separate log file. Graphics remained enabled.

- [Validation summary and binary hashes](evidence/lp1-standalone-validation.json)
- [Runtime report](evidence/lp1-standalone-report.json)

Subsequent publication and documentation changes do not change the tested runtime scripts, shader or dependency manifests. The build tool regenerates the scene. Build outputs and raw author logs are not included in this source repository.

This is a same-device author test, not another developer's independent reproduction. It establishes neither performance superiority nor compatibility with every WoA device. Learning Path site publication is a separate step.

## Report location and freshness

The verifier writes `verification-report.json` under `Application.persistentDataPath`. With the current application identity, its Windows location is:

```text
%USERPROFILE%\AppData\LocalLow\DefaultCompany\UnitySmokeTest\verification-report.json
```

Each completed verification overwrites that file. Check its `utc` timestamp against the run you just started; save a copy if you need to retain it. Early exit may leave an old report or no report.

The Player log prints `VERIFICATION_PASS report=...` or `VERIFICATION_FAIL report=...`. In `-selftest` mode, PASS requests exit 0 and FAIL requests exit 1. The author test required a fresh report, matching completion marker and exit status together. Exit 0 alone is insufficient.

## Report fields and checks

| Field | Meaning |
|---|---|
| `utc` | UTC timestamp when this verification began |
| `processArchitecture` | Running process architecture; `Arm64` for the native Player |
| `nativeHostArchitecture` | Windows native-machine query; native machine `0xAA64` identifies ARM64 |
| `osArchitecture` | Runtime OS view; insufficient by itself to identify the native host |
| `released` | Cargo release was invoked |
| `fell` | Cargo moved downward by more than 0.015 world units after release |
| `groundContact` | A collision callback with Floor occurred after release |
| `settled` | Speed stayed below 0.08 world units/second for more than 0.3 seconds after contact was recorded |
| `result`, `reason` | Overall PASS/FAIL and diagnostic text |

PASS also requires horizontal distance from the destination below 0.4 world units and cargo height strictly between 0.1 and 0.4. Contact is latched once observed; it is not a continuous-contact check. The verifier has a 60-second realtime timeout, which does not cover failures before initialization and may leave interactive arm movement running after report collection ends.

## Build notes

Use **Tools > Robot > Build ARM64** for the reader workflow. It selects `OSArchitecture.ARM64` and regenerates `Assets/Workcell.unity`. Save custom scenes under another name before building.

The separate **Tools > Robot > Build** entry and `Scripts/Build.ps1` select x64. `Scripts/Verify.ps1` defaults to the legacy `Build/RobotWorkcell.exe` and checks exit status only. These wrappers are not validated ARM64 verification tools; do not treat their output as evidence of native execution.

The current UI/log label is V4 and application version is 1.0. Use the source commit and evidence hashes to identify a tested build.

## Evidence archive

These files retain results from distinct runs; they are not interchangeable evidence for the current default layout.

| Evidence | Provenance |
|---|---|
| [Clean-main report](evidence/clean-main-arm64.json) | Author clean-clone ARM64 test at `a6cf08e`, with the earlier green destination X=-1.5, Z=1.5 |
| [Left-default summary](evidence/left-default-clean-validation.json) and [report](evidence/left-default-clean-report.json) | Author clean-clone test at `968e5c5`, with the current left-side destination |
| [Recording report](evidence/left-destination-recording.json) | Separate ARM64 documentation build using a start/frame-capture helper; source of the GIF |
| [Earlier V4 report](evidence/v4-arm64-reference.json) | Historical runtime evidence; not the latest source validation |

The [demo GIF](images/robot-transfer-demo.gif) is an actual continuous recording: 25.3 seconds, 1120x630, 10 fps. The documentation capture helper is not included in the runtime source. Earlier static captures used a separate helper that emitted a SendMessage argument diagnostic; they are not the latest clean-runtime validation.

### Injected failure tests

Isolated ARM64 probe builds based on `40bd607` exercised grasp failure, Reset cancellation and the real 60-second timeout. Runtime control and verifier sources were unchanged; an additional probe injected the conditions. Every case produced the expected FAIL report and exit 1.

- [Suite results and injection conditions](evidence/negative-paths/suite-results.json)
- [Grasp failure](evidence/negative-paths/grasp_failure-report.json)
- [Reset cancellation](evidence/negative-paths/cancel-report.json)
- [Timeout](evidence/negative-paths/timeout-report.json)

These checks validate injected report/exit behavior, not mouse interaction or all failure scenarios. The separate owner confirmation covers the tutorial GUI workflow; broader coordinate coverage and independent developer reproduction are not established by these probe tests. Full joint dynamics, friction-based gripping and collision-aware planning are outside this example.
