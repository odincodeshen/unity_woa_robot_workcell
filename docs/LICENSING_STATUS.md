# Licensing review status

Reviewed: 2026-12-26. This is a technical inventory and licensing issue list, not a legal opinion or an assurance of zero legal risk.

## Source repository

The [MIT License](../LICENSE) and [source provenance inventory](SOURCE_PROVENANCE.md) identify the original project contribution scope. The inspected public refs contain the LP1 workcell and do not vendor Crawler/ML-Agents assets, a trained policy, Unity Editor, or package caches. Contributor ownership and any employer/client permissions remain the publisher's responsibility.

## Binary release: clearance remains open

The functional ARM64 tests establish application behavior, not legal permission. Review these items before relying on or further distributing the preview:

| Item | Finding and next action |
|---|---|
| Unity plan and use classification | Personal/noncommercial status is the author's stated context, not an account eligibility audit. Ask Unity to confirm the applicable plan and use classification for this robotics teaching sample. |
| Runtime distribution | Unity Editor Software Terms sections 2.2 and 2.2.1, together with the Industry Customer definition, require review for this non-game use. Obtain Unity confirmation of the applicable distribution rights and end-user agreement requirements. |
| Component notices | The original preview ZIP has only the project MIT license and a generic scope notice. Include the exact-version Windows Mono Player notices and applicable additional component notices in a reviewed release package. A PDF in this source repository does not update an already downloaded ZIP. |
| Microsoft VC runtime | The app-local DLLs came from Unity build support. Confirm redistribution entitlement under the applicable Unity/Microsoft terms; matching files alone does not establish it. |

Relevant primary sources:

- [Unity Editor Software Terms](https://unity.com/legal/editor-terms-of-service/software), reviewed version dated 2026-11-16. The applicable accepted terms or documented prior-terms entitlement must also be established.
- [Unity licensing compliance guidance](https://unity.com/pages/license-compliance).
- [Unity Industry/Entertainment FAQ](https://unity.com/legal/editor-terms-of-service/software/faq).
- [Unity FOSS compliance guidance](https://support.unity.com/hc/en-us/articles/17460868237588-How-can-my-app-comply-with-FOSS-licenses).
- [Exact-version Unity Player notice report](licenses/Player-Windows-Mono-6000.7.1f1.pdf).
- [Microsoft Visual C++ redistribution guidance](https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files).

No Unity confirmation, legal clearance or replacement binary release is represented by this document. The source MIT grant does not extend to bundled engine/runtime components. Correcting attribution text does not resolve license eligibility or Runtime distribution rights.
