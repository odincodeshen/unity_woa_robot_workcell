# Third-party notices and license scope

Original project contributions are intended to be MIT-licensed once the owner confirms the LICENSE file. This notice does not relicense Unity or third-party software.

## Unity

Unity Editor and Unity Runtime remain subject to Unity's terms. This repository does not redistribute the Editor, license keys or installed engine modules. Users must obtain Unity separately and satisfy their own license eligibility.

- https://unity.com/legal/editor-terms-of-service/software
- https://unity.com/legal/terms-of-service

## Package dependencies

Packages/manifest.json and packages-lock.json declare dependencies, including Unity built-in modules and Unity IDE integrations. Dependency source and installed package caches are not vendored here. Restored packages retain their own license and notice files. Consult each package before redistributing its source or binaries.

## Project assets

The arm and workcell use runtime-created Unity primitives. No separately imported Asset Store asset was observed in the prepared Assets tree. If new models, textures, fonts or other third-party assets are added, check redistribution rights and update this file.

The application requests Microsoft JhengHei from the installed operating system. No font file is included and this project's source license grants no font rights.

## Documentation images

Images included in docs/images are actual application captures created for this project from a temporary documentation build. Their provenance and limitations are recorded in docs/VALIDATION.md. Third-party product names and trademarks retain their owners' rights.
