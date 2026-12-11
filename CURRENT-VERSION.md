# Current working version — approved left-side destination

Recorded: 2026-12-10.
Baseline: V4.1 (yellow marker removed), followed by the approved destination revision in feat/left-destination-algorithm-guide. No new release tag or version number is assigned here.

## Approved defaults

| Object | X | Z |
|---|---:|---:|
| Blue cargo start | 2.0 | 0.0 |
| Green destination | -2.0 | -1.5 |

Green placement is visible in the camera-left foreground. English UI, independent X/Z sliders, Run verification, Reset and eight transfer stages are retained.

The accepted GIF is 25.3 seconds, 1120x630, 10 fps, showing the complete transfer and successful result. It was recorded with a separate automation helper, not by changing the production control algorithm.

## Evidence boundaries

- Main commit a6cf08e1f5a712ae065d259e71dea4ef0adb7e33 passed a fresh-clone ARM64 build and uninstrumented default self-test on the reference device, using the earlier destination.
- The approved left-side default passed in a dedicated ARM64 recording build.
- Feature commit 968e5c5b6e0fb0d5a71bcfe443e56dce891f55da passed fresh-clone ARM64 build and uninstrumented -batchmode -selftest with graphics enabled. An initial interactive attempt was incomplete and is not counted as PASS.
- Independent developer reproduction and validation of main after merge remain pending.

## Build and run

Unity 6000.6.11f1: Tools > Robot > Build ARM64. Output: Build-ARM64/RobotWorkcell.exe. Default Build and legacy wrapper scripts select x64. Build regenerates Assets/Workcell.unity.

Snapshot label remains V4.1; UI/log label remains V4; application version remains 1.0 and identity DefaultCompany/UnitySmokeTest. These are known naming inconsistencies, not proof of a different tested source revision.

## Documentation update

The accompanying material now explains existing waypoint movement, geometric IK, the transfer state machine and success checks. No ML, ROS, obstacle planner or new control algorithm was added. Optional exercises are unverified.

Immutable V4/V4.1 ZIP snapshots retain their original contents. This file describes the working copy, not those archived ZIPs.

Development branch: feat/left-destination-algorithm-guide. This branch collects the approved position change, GIF, algorithm guide and separated validation evidence; it has not been merged into main.
