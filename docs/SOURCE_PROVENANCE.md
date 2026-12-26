# Source and asset provenance

Reviewed on 2026-12-26 against main commit `5956ed5`, the public `feat/left-destination-algorithm-guide` branch, the `v0.1.0-arm64-preview.1` tag, and the downloadable Player ZIP. Preview 2 subsequently adds the reviewed documentation and notices to the package while retaining the same runtime binaries. Local experimental branches are outside that published set.

## Project contributions

This workcell was developed through an AI-assisted authoring workflow for this project. Its initial public source snapshot is commit `45d80d5`; subsequent changes are recorded in Git history. A Git introduction date and AI assistance do not independently establish originality, copyright ownership, or freedom from third-party claims. Contributors remain responsible for having the rights to license their contributions, including any applicable employer or commissioning-party rights.

| Material | Recorded origin and role | License scope |
|---|---|---|
| `Assets/Workcell.cs` | Project workcell controller, runtime primitive creation, two-link IK and scripted transfer | Original project contribution; MIT |
| `Assets/SimulationVerifier.cs` | Project report generation and cargo checks; uses Unity APIs and the Windows `IsWow64Process2` API | Original project contribution; MIT |
| `Assets/Editor/BuildWorkcell.cs` | Project Editor build command and generated scene setup | Original project contribution; MIT |
| `Assets/Resources/RobotSurface.shader` | Project shader wrapper using Unity's `UnityCG.cginc` include | Original wrapper is MIT; Unity include code retains Unity's terms |
| `Scripts/Build.ps1`, `Scripts/Verify.ps1` | Project automation wrappers | Original project contribution; MIT |
| `Assets/Workcell.unity`, `.meta`, `ProjectSettings/` | Unity-generated scene/configuration and asset metadata | Project configuration; does not grant rights to the Editor or Runtime |
| `docs/images/` | Actual project application captures; GIF from a documentation-instrumented build | Project documentation; embedded vendor marks retain their owners' rights |
| `docs/evidence/` | Project test reports, not training data | Project documentation |

The [validation reference](VALIDATION.md#evidence-archive) records image and report provenance. No imported robot model, trained policy, ROS/URDF project, Asset Store content, or copied Unity Robotics Hub source was found in the examined public trees/history. Unity Robotics Hub was a discussion reference, not a vendored dependency in this LP1 repository. This is an inspection finding, not an exhaustive external code-similarity search.

## Dependencies obtained from Unity

`Packages/manifest.json` and `Packages/packages-lock.json` identify restored dependencies. Their source/cache is not committed to this repository.

| Dependency | Origin and observed license | Distribution in this project |
|---|---|---|
| Unity built-in modules | Installed Unity Editor; Unity terms and component notices | Used by the project; compiled runtime components occur in the Player |
| `com.unity.ide.rider` 3.1.2 | Unity Package Registry; restored `LICENSE.md` identifies MIT and Unity/JetBrains copyright | Editor integration; package source and IDE product not bundled |
| `com.unity.ide.visualstudio` 2.0.29 | Unity Package Registry; restored `LICENSE.md` identifies MIT and Unity/Microsoft copyright | Editor integration; package source and IDE product not bundled |

No ML-Agents, Crawler sample, ONNX model or Robotics Hub package is declared in this published LP1 dependency set. Adding such material later requires a separate provenance and license review.

## Player and notices

The Pre-release is built from `09d2183` with Unity 6000.7.1f1 / Windows ARM64 / Mono. It contains Unity Runtime, Mono/.NET assemblies and Microsoft runtime components; those are not relicensed under this project's MIT License.

- Unity's exact-version [Windows Mono Player notices](licenses/Player-Windows-Mono-6000.7.1f1.pdf) were obtained through the official [6000.7.1f1 release archive](https://unity.com/releases/editor/whats-new/6000.7.1f1). The report identifies changeset `d6f3d73be958` and includes component copyrights and license texts. It is Unity's platform/backend report, not an independent per-assembly ARM64 SBOM.
- `UnityPlayer.dll`, `UnityCrashHandler64.exe`, `MonoBleedingEdge/` and Unity-managed assemblies came from the normal Unity build output.
- `D3D12/D3D12Core.dll`, `dstorage.dll` and `dstoragecore.dll` are Microsoft components in that output; consult the corresponding entries in Unity's report.
- The nine `concrt140.dll`, `msvcp140*.dll` and `vcruntime140*.dll` files match the installed Unity Windows ARM64 build-support copies byte for byte. This establishes their immediate source, not an independent redistribution entitlement. See Microsoft's [Visual C++ redistribution guidance](https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files) and the [release licensing status](LICENSING_STATUS.md).
- The script requests Microsoft JhengHei from the operating system. No standalone font file was found in the source or release archive; the project does not grant rights to Microsoft fonts.

The first preview ZIP contains the project license and an earlier scope notice. Preview 2 adds the exact-version Unity Player notice report, this provenance inventory and the [publication record](LICENSING_STATUS.md). The project owner confirmed publication on 2026-12-26.

## Maintaining provenance

Record the upstream URL, exact revision/version, license, original notices and modifications for any future imported source, model, texture, font, audio or dataset. Retain upstream notices and identify exceptions to the project MIT License. A reference link, public availability, or noncommercial intent alone does not establish permission.
