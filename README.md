# Build a pick-and-place robot simulation with Unity on Windows on Arm

A ready-to-run Unity sample for validating robot simulation on Windows on Arm (WoA). Open the supplied project, run a pick-and-place sequence, and build a native ARM64 Windows Player.

![The robot transfers blue cargo into the green destination on the left.](docs/images/robot-transfer-demo.gif)

Adjust the blue cargo and green destination with the X/Z sliders. The arm uses visual inverse kinematics and scripted gripping, then releases the cargo into Unity physics.

The GIF is a reference recording from an earlier Unity 6.6 documentation build.

## Run the prebuilt ARM64 demo

Use a Windows on Arm device with graphics support suitable for Unity. Unity Editor is not required to run this build.

1. Download [RobotWorkcell-ARM64-preview.2.zip](https://github.com/odincodeshen/unity_woa_robot_workcell/releases/download/v0.1.0-arm64-preview.2/RobotWorkcell-ARM64-preview.2.zip) from the [Pre-release](https://github.com/odincodeshen/unity_woa_robot_workcell/releases/tag/v0.1.0-arm64-preview.2).
2. Extract the complete ZIP and open `RobotWorkcell-ARM64-preview.2/RobotWorkcell.exe`.
3. Keep the default coordinates and select **Run verification**. Wait for **Success: cargo placed in green zone**.

Keep the EXE, Data folder, runtime DLLs and MonoBleedingEdge folder together. The release includes `SHA256SUMS.txt` and launch instructions. Preview 2 packages the tested binaries from source commit `09d2183` with the source provenance, project license and exact-version Unity Player notices. GitHub's **Source code** archives contain the Unity project, not the runnable Player.

The project owner has confirmed publication following the review. See the [publication and licensing record](docs/LICENSING_STATUS.md) for attribution and component scope.

## Open the Unity project

### Development requirements

- A Windows on Arm device with graphics support suitable for Unity.
- Unity **6000.7.1f1 LTS ARM64 Editor** with Windows ARM64 Mono Player support.
- Your own appropriate Unity license; install and license Unity separately.

### Quick start in the Editor

1. Download or clone this repository.
2. In Unity Hub, select **Projects > Add > Add project from disk**, then select the folder containing `Assets`, `Packages`, and `ProjectSettings`.
3. Open with Unity **6000.7.1f1** and wait for package restoration and compilation.
4. Open `Assets/Workcell.unity` and press **Play**. The workcell is created at runtime.
5. Keep the default positions and select **Run verification**. Wait for **Success: cargo placed in green zone**.

After the first run, change the X/Z sliders and run again. Position controls are locked during transfer. **Reset** cancels an active transfer, restores cargo to its configured starting position and keeps the coordinate settings. Cancelling verification records `FAIL` with reason `Cancelled by reset`.

## Build a native ARM64 Player

Stop Play Mode and select **Tools > Robot > Build ARM64**. Launch:

```text
Build-ARM64/RobotWorkcell.exe
```

The build regenerates `Assets/Workcell.unity`; save custom scene changes under another name first. Use the ARM64 menu above; `Scripts/` contains legacy wrappers described in the [verification reference](docs/VALIDATION.md#build-notes).

The source checkout does not include build outputs; the ready-to-run Player is attached to the Pre-release linked above. Keep the entire build output directory together when sharing a Player. Press **Esc** to quit.

## Verify the result

The completed default transfer should write a fresh JSON report with `result: PASS`, `processArchitecture: Arm64`, and `released`, `fell`, `groundContact`, and `settled` all true. Confirm that `nativeHostArchitecture` reports native machine `0xAA64` and process machine `0x0000` as well; `PASS` alone does not establish native execution. A previous run's report is not evidence of a new PASS.

See the [verification reference](docs/VALIDATION.md) for the report location, field definitions, test evidence and known limitations.

## Validation and scope

The Unity 6000.7.1f1 LTS ARM64 build and default self-test passed on the reference NVIDIA RTX Spark N1X device running Windows 11 build 28020. An isolated cancellation probe also produced the expected FAIL report and exit 1. The full manual GUI walkthrough, other WoA devices and independent developer reproduction of this LTS revision remain unverified. See the [recorded result](docs/evidence/lts-validation.json).

This is a visual-arm example with scripted carrying and a physical release. It does not implement joint-motor dynamics, friction-based grasping, or ML.

A companion Learning Path is being prepared for the guided tutorial. This is an independent personal educational project, not an official Unity or Arm product.

## License

Original project contributions use the [MIT License](LICENSE). Unity and dependency licenses remain separate; see [third-party notices](THIRD_PARTY_NOTICES.md).

See [source and asset provenance](docs/SOURCE_PROVENANCE.md) for the AI-assisted project development history, generated assets, dependency origins and binary component scope.
