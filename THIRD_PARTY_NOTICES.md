# Third-party notices and license scope

Original project contributions are licensed under the MIT License in LICENSE. This notice does not relicense Unity or third-party software.

## Unity

Unity Editor and Unity Runtime remain subject to Unity's terms. The source checkout does not redistribute the Editor, license keys or installed engine modules. The separately downloadable Player includes Unity Runtime and supporting libraries. Developers must obtain and license Unity separately; running the Player does not require installing the Editor.

- https://unity.com/legal/editor-terms-of-service/software
- https://unity.com/legal/terms-of-service

The project MIT License applies to original contributions, not the entire executable package. See the [source and asset inventory](docs/SOURCE_PROVENANCE.md) and [open licensing items](docs/LICENSING_STATUS.md). Personal-license activation and noncommercial intent do not independently establish all applicable use and distribution rights.

### Unity attribution

RobotWorkcell was made with Unity®. Unity is a trademark or registered trademark of Unity Technologies.

Copyright © 2005-2026 Unity Technologies. All rights reserved.

### Runtime component notices

Unity's unmodified [Windows Mono Player 6000.7.1f1 notices](docs/licenses/Player-Windows-Mono-6000.7.1f1.pdf) identify the matching release and component terms. This is a vendor report, not an MIT license grant for the engine. It covers components including Unity's Mono fork, graphics libraries and other third-party software. Preserve applicable full notices when distributing a reviewed Player package.

Microsoft Visual C++ runtime DLLs in the preview came from Unity's ARM64 build support. Their provenance is recorded separately from the unresolved redistribution entitlement in the licensing review. The initial preview ZIP has not been replaced by this source-documentation change.

## Package dependencies

Packages/manifest.json and packages-lock.json declare dependencies, including Unity built-in modules and Unity IDE integrations. Dependency source and installed package caches are not vendored here. Restored packages retain their own license and notice files. Consult each package before redistributing its source or binaries.

The restored Rider Editor 3.1.2 and Visual Studio Editor 2.0.29 integrations identify MIT terms with their own Unity/JetBrains/Microsoft notices. They are Editor integrations, not licenses to distribute the IDE products. The published Player does not include these package source trees.

## Project assets

The arm and workcell use runtime-created Unity primitives. No separately imported Asset Store asset was observed in the prepared Assets tree. If new models, textures, fonts or other third-party assets are added, check redistribution rights and update this file.

The application requests Microsoft JhengHei from the installed operating system. No font file is included and this project's source license grants no font rights.

## Documentation images

Images included in docs/images are actual application captures created for this project from a temporary documentation build. Their provenance and limitations are recorded in docs/VALIDATION.md. Third-party product names and trademarks retain their owners' rights.

