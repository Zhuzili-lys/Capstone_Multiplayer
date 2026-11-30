# Nicholas's deliverables: completion and dependencies

Prepared 28 November; updated 30 November 2026. Documents and tools are prepared for review on `nicholas/team-workflow-20261129`. The separately verified asset repair remains on the local `nicholas/project-integration-20261128` branch. Creating these files does not enact repository rules or grant collaborators access.

GitHub sign-in succeeded as `maddenic`, but upstream push access was denied. GitHub also rejected new LFS-object uploads to the public fork. The review branch therefore excludes the asset repair and retains a clear maintainer handover.

The documentation/workflow branch is published as [draft pull request #1](https://github.com/Zhuzili-lys/Capstone_Multiplayer/pull/1). Upstream main is unchanged. The draft PR requests review of the proposed material; it does not mean the team has adopted it.

| Commitment | Work completed in this branch | What remains before closure |
|---|---|---|
| Consolidate feedback | Traceable feedback-response table covering 13 November and the reported 27 November meeting | Check the recording for precise new requirements |
| Motivation, boundaries and objectives | Written project definition with task/objective mapping, a research source, exclusions and conditional claims | Supervisor/team review and confirmation of intended review tasks |
| Master success criteria | Structured matrix and readable version with metric, procedure, acceptance proposal, rationale, owner and status | Reconcile Mustafa/Yusheng/Yicheng contributions; pilot and freeze open numerical limits |
| Version-control system | README, contributor workflow, PR template, read-only source checks; 279 legacy assets converted to correct LFS pointers without content changes | Publish/review branch, configure remote rules where supported, and complete 4/4 onboarding |
| Generative coordination | Interface decision record, sample requirements, compatibility criteria and end-to-end procedure | Contact external team, receive sample and agree responsibilities/dates/interface |
| Integrated build | Pinned editor/Android modules installed, matching package metadata restored, 19 readiness checks pass; baseline APK built and archive/signature/manifest verified | Reconcile team features; repeat clean-clone build; test headsets and collaboration |
| Request Quest hardware (register action 09) | Request text below | Confirm whether already requested, then send/arrange allocation if outstanding |

The criteria are a substantive draft, not a completed evaluation. No team input, approval, measured result, headset verification or external agreement has been invented.

## Exact requests to send

These messages are drafts and have not been sent.

### Team inventory and missing contributions

I’ve prepared the project definition, master criteria draft and a shared Git workflow. I’m now reconciling them with the actual implementation. Could everyone share their current project/branch, Unity version, changed scripts/scenes/prefabs and what they have tested on a headset? Please preserve your existing copy.

Mustafa: please send the feature/control rationale and proposed tests. Yusheng: please confirm the latest networking baseline, active authority/session mode and remaining networking failures. Yicheng: please send the passthrough/import changes and device procedure/results, clearly marking anything still untested. I’ll consolidate the criteria and coordinate an integration session. We need the next meeting date before committing to a delivery date.

### Generative interface

Hi, I’m coordinating integration of the generative component into our UAV XR environment. Following Xingang’s planned discussion with Tomas, could we confirm the technical contact, what the component outputs and when a representative sample is available? We need the format/schema, units/axes, model and part identifiers, supported parameters, dependencies and how we receive or invoke it. Our current model is rebuilt from parameters, so a general CAD/mesh output may need a different adapter. I’ve prepared a small end-to-end test; could we use a valid sample, a revision and an invalid sample to agree the interface and compatibility?

### Headset allocation, if still outstanding

Could we arrange access to a Meta Quest 3 and a second Meta Quest 2 for the collaborative UAV prototype? We need two simultaneous headsets for shared-state and remote-collaboration tests, and the Quest 3 for checking the proposed passthrough workflow. Please let me know availability, booking requirements and the collection/return process. I’ll confirm the test dates once access is available.

## Next closure milestone

Do not spend the next session polishing the document. Use it to agree a single baseline and get two people reproducing the same scene. The first integration record must identify the exact commit, editor, device/network conditions, what works and what fails. Use those failures to estimate the remaining work. Existing local builds remain preserved until unique changes are reconciled.
