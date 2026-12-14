# Build a pick-and-place robot simulation with Unity on Windows on Arm

A sample project for validating Unity simulation on Windows on Arm (WoA), using an interactive robot pick-and-place demonstration.

Open the supplied project, build a native ARM64 Windows Player, and run a transfer sequence that checks cargo placement, gravity, floor contact, and settling. You do not need to create the Unity project from scratch.

This repository is the standalone LP1 project, `unity_woa_robot_workcell`. Crawler and ML policy examples are outside its scope.

This is an independent personal educational project. It is not an official Unity or Arm product. The project is being prepared as a companion example for an Arm Learning Path; no published Learning Path is linked yet.

![Continuous ARM64 robot transfer recording with blue cargo placed into the visible green destination on the left.](docs/images/robot-transfer-demo.gif)

*Actual continuous ARM64 recording with the revised default destination X=-2.0, Z=-1.5, placed to the left of the base for visibility. A documentation-only helper automates start and frame capture. Its run passed; the same destination also passed a separate clean-feature ARM64 build and noninteractive self-test. The interface retains the V4 label.*

## What the demo does

- Uses analytical two-link inverse kinematics (IK) to position a visual robot arm.
- Transfers blue cargo to a green destination through eight visible stages.
- Provides independent cargo-start and destination X/Z sliders.
- Locks position controls during transfer and provides Reset.
- Releases cargo into Unity Rigidbody physics.
- Writes a JSON report with runtime architecture and verification results.

The yellow reference marker was removed in V4.1. The arm picks up the blue cargo directly.

## Requirements

- A Windows on Arm device with graphics support suitable for Unity.
- Unity Editor **6000.6.11f1**; use the ARM64 Editor for the native development workflow.
- Installed Windows ARM64 Mono Player support.
- An appropriate Unity license. Each user must install and license Unity separately; this repository's source license does not grant Unity usage rights.

Reference device: NVIDIA RTX Spark N1X, Windows 11 build 28020. Other WoA devices have not been tested. No performance or speedup claim is made.

## Open the project

1. Download or clone this repository.
2. In Unity Hub, choose **Projects > Add > Add project from disk** (wording can vary).
3. Select the repository root, which contains `Assets`, `Packages`, and `ProjectSettings`.
4. Open it using Unity **6000.6.11f1** and wait for package restoration and compilation.
5. Open `Assets/Workcell.unity` and press **Play** to explore in the Editor.

The arm, cargo and floor are created at runtime, so they do not appear in the stopped scene's Hierarchy. Stop Play Mode before building. Compilation errors must be resolved before continuing.

## Build a native ARM64 Player

Select **Tools > Robot > Build ARM64**.

The output is:

```text
Build-ARM64/RobotWorkcell.exe
```

The build explicitly sets `WindowsStandalone.UserBuildSettings.architecture` to `OSArchitecture.ARM64`. The separate **Tools > Robot > Build** entry selects **x64**. ARM64 Editor architecture alone does not determine the Player architecture.

**Scene overwrite:** Both build entries regenerate and overwrite `Assets/Workcell.unity`. Save custom scene changes under another name first.

**Legacy scripts:** `Scripts/Build.ps1` invokes the x64 entry and `Scripts/Verify.ps1` defaults to `Build/RobotWorkcell.exe`. These scripts have not been independently validated and are not the recommended ARM64 workflow. Use the ARM64 menu above.

## Run the demo

1. Launch `Build-ARM64/RobotWorkcell.exe`.
2. Leave the default positions unchanged for your first run.
3. Select **Run verification**.
4. Watch approach, lower, grip, lift, transfer, lower, release, and retract/verify.
5. Wait for the final result before closing the window.

After completing a run, adjust the X/Z sliders to explore other positions. Reset restores the cargo to its configured starting position; it preserves coordinate settings. Press **Esc** to exit.

Keep the entire output directory together when distributing a build. The EXE alone is insufficient. This source repository does not include a prebuilt Player.

## Default layout

| Object | X | Z |
|---|---:|---:|
| Blue cargo start | 2.0 | 0.0 |
| Green destination | -2.0 | -1.5 |

The green destination is to the left of the base in the default camera view, making release and placement visible.

## Understand the algorithms

See [How the control algorithms work](docs/ALGORITHMS.md) for the waypoint movement rule, two-link IK geometry, eight-state transfer sequence and verification logic. It includes a worked geometric example and optional exercises marked as unverified. These explanations describe existing code; they add no ML, motion planner or new control feature.

## Read the result report

The verifier writes `verification-report.json` under `Application.persistentDataPath`. Its full path is printed in the Player log as `VERIFICATION_PASS report=...` or `VERIFICATION_FAIL report=...`.

The current application identity is still `DefaultCompany/UnitySmokeTest`, so on the reference Windows installation the report is under:

```text
%USERPROFILE%\AppData\LocalLow\DefaultCompany\UnitySmokeTest\verification-report.json
```

Each run overwrites the previous report. Save a copy before starting another run. A report left by a previous run is not evidence that a new run passed.

| Report field | What it records |
|---|---|
| `processArchitecture` | Running process architecture; expect `Arm64` for the native Player |
| `nativeHostArchitecture` | Windows native-machine query; `0xAA64` identifies ARM64 |
| `osArchitecture` | Runtime OS view; do not use this field alone to identify the native host |
| `released` | Cargo release was invoked |
| `fell` | Downward displacement exceeded 0.015 after release |
| `groundContact` | A collision callback with the object named Floor occurred after release |
| `settled` | Speed remained below 0.08 for more than 0.3 seconds after contact had been recorded |
| `result` | Overall PASS or FAIL |

Placement requires horizontal distance from the destination below 0.4 and cargo height between 0.1 and 0.4 in the example's world coordinates. Contact is latched once observed; this is not a continuous-ground-contact check.

The Player supports `-selftest` to run the default transfer and request exit 0 for PASS or 1 for FAIL. A 60-second verifier timeout is implemented, but it does not cover failures before initialization. Require a fresh matching PASS report as well as exit status; closing the Player early can leave no new result. Injected CLI grasp failure, Reset cancellation and actual 60-second timeout were checked in an isolated probe build; manual UI and broader failure coverage remain pending.

## Validation status

| Artifact or workflow | Status |
|---|---|
| Main commit a6cf08e1f5a712ae065d259e71dea4ef0adb7e33 | Fresh clone, ARM64 build and default self-test PASS on the reference device |
| Revised left-side default, feature commit 968e5c5b6e0fb0d5a71bcfe443e56dce891f55da | Fresh clone, ARM64 build and -batchmode -selftest PASS; graphics enabled |
| Standalone LP1 runtime, source b4da872 (2026-12-14) | Clean-worktree ARM64 build, fresh default self-test report, physical checks and native architecture PASS |
| Another developer's independent reproduction | Pending |
| Injected grasp failure, cancellation and 60-second timeout | Expected FAIL reports and exit 1 confirmed in isolated ARM64 probe builds |
| Manual failure UI and legacy PowerShell wrappers | Not independently tested |

See [validation notes](docs/VALIDATION.md) for separate reports and their provenance, including the latest [standalone LP1 validation](docs/evidence/lp1-standalone-validation.json). The clean-main test used the previous destination; the later clean-feature test and GIF use the revised left-side destination. No performance comparison was performed.

## Limitations

- Kinematic visual links and scripted gripping, not ArticulationBody dynamics or friction-based grasping.
- No ML, ROS, URDF import, obstacle avoidance or collision-aware path planning.
- Coordinate combinations, base overlap and failure paths are not fully tested.
- Interactive timeout ends report collection but may leave the movement state machine running.
- Snapshot version V4.1, interface/log label V4 and embedded application version 1.0 are not aligned yet.

## Repository layout

```text
Assets/                   # Runtime scripts, shader, scene and Editor build tool
Packages/                 # Dependency manifests; dependencies are restored by Unity
ProjectSettings/          # Unity project configuration
Scripts/                  # Legacy x64-oriented wrappers; see warning above
docs/                     # Screenshots and validation notes
```

`Library`, `Temp`, user settings and build outputs are excluded from version control.

## License

Original project contributions are licensed under the [MIT License](LICENSE). The license covers only original project contributions for which the contributors can grant rights. Unity software, packages and third-party components retain their respective terms; see [third-party notices](THIRD_PARTY_NOTICES.md).
