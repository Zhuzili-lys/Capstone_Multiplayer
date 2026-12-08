# Project definition and feedback response

Nicholas Madden | 28 November 2026 | Draft for team and supervisor review

## Motivation and user problem

The project concerns UAV designers reviewing shape and component layout together. During a review, users need to identify the same part, inspect relationships between components and understand what another person has changed. When the review is remote, a shared screen can restrict participants to the presenter's viewpoint. This motivates an environment where users can inspect the same model and see relevant changes in a shared three-dimensional space.

Garcia Rivera et al. (2024) investigated remote CAD/CAE reviews using observations and an industry workshop. Their work identifies communication difficulties associated with existing review workflows and considers where XR and collaboration features could help [1]. This supports investigating a task-specific shared environment. Their industrial-workstation context differs from our UAV project, so it does not establish that our prototype is more effective than desktop CAD.

Our proposed contribution is a Unity headset prototype that combines UAV inspection, shared model interaction and an interface to externally generated designs. The purpose of evaluation is first to establish whether these functions behave correctly and consistently. A claim that the system makes review faster or clearer requires a separate comparison against a defined desktop review workflow. We should not describe all CAD tools as two-dimensional or claim that immersive viewing is inherently better.

## Intended users and tasks

The intended users are two collaborators carrying out an early UAV shape/layout review. This is a proposed use case to confirm with the supervisor and sponsor, not a completed user-needs study.

| Task | Required capability | Objective |
|---|---|---|
| Identify and inspect a component | Select/highlight, rotate, hide/show and restore | O1 |
| Explore an agreed design parameter | Update supported dimensions without confusing display scale with physical size | O1 |
| Explain component arrangement | Explode and restore separate components | O1 |
| Review the same design together | Shared state, collaborator representation and defined authority | O2 |
| Review an externally generated result | Validate and load the agreed output; preserve supported interactions | O3 |
| Use the environment on target headsets | Repeatable launch, input and performance checks; assess passthrough | O4 |
| Continue development as a team | Reproduce, review and integrate the same source baseline | O5 (process objective) |

## Scope and objectives

**O1 — Model interaction.** Provide and evaluate inspection and parameter controls for a defined UAV model. The current code constructs a parametric quadcopter. The final model type remains a project decision based on review tasks, rather than an assumed permanent commitment to a quadcopter.

**O2 — Collaboration.** Support two users inspecting/manipulating shared model state with an explicit authority and conflict policy. Evaluate same-network operation and physically separate-network operation independently. Record which head, hand, identity and interaction cues are shared and which remain local.

**O3 — Generative integration.** Receive the other team's agreed output, validate it and make it usable in this environment. Confirm whether the output is parameters, a mesh/CAD assembly or both before selecting an adapter. The team is not responsible for developing or training the generative system. A possible CAD–Unity link mentioned in the meeting summary is an option to clarify, not an agreed implementation.

**O4 — Headset operation.** Establish a repeatable target-device test and performance record. Passthrough has been reported as configured but untested; include it as an integration candidate until the implementation and device evidence are supplied. Physical-part tracking/registration is not implied by enabling passthrough.

**O5 — Reproducibility.** Establish one versioned source baseline, a shared contribution workflow and a build/test record. Each member must be able to reproduce the project; a shared repository alone does not demonstrate this.

**Conditional O6 — Review benefit.** Only claim improvements in review time, errors or clarity if an appropriate comparative evaluation is completed. Otherwise the conclusion remains a proof-of-concept feasibility result with measured technical limitations.

Outside the stated scope are a physical UAV, flightworthiness/manufacturability certification, a complete CAD authoring replacement, and development of the external generative algorithm. More complex models and extra controls may progress in parallel, but enter the integrated build only after their compatibility is checked.

## Consolidated feedback and response

| Evidence | Required response | Deliverable and closure condition |
|---|---|---|
| 13 November minutes: success judged too informally | Define metrics, procedures and justified acceptance criteria | Master matrix plus measured records; final thresholds approved before final evaluation |
| 13 November: motivation and feature rationale unclear | Link user task → objective → control → rationale → test | This definition and Mustafa's feature table; remaining evidence/alternatives reconciled |
| 13 November: insufficient technical detail | Show actual components and interfaces | Integration architecture, data ownership and generative contract, checked against source |
| 13 November: local versus remote collaboration | Separate test conditions | Distinct local and remote result records; no substitution of local success |
| 27 November attendee chat summary: show combined work and how the team collaborates | Produce one integrated demonstration and shared development workflow | Reviewed baseline, clean-clone build and device demonstration from the same commit |
| 27 November summary: asked about two or three weeks | Estimate after integration inventory and initial build | Agreed milestone/date; no deadline inferred from the question |
| 27 November summary: Xingang to discuss GD with Tomas | Clarify external deliverable and interface | Named contact, representative sample, confirmed contract and end-to-end test |

The 27 November entries are second-hand meeting reports supplied in chat. The recording has not been reviewed here. They should not be presented as verbatim instructions or confirmed minutes.

## Sources and remaining input

1. Garcia Rivera et al. (2024), *How Can XR Enhance Collaboration with CAD/CAE Tools in Remote Design Reviews?*, Advances in Transdisciplinary Engineering 52, 383–394. [DOI](https://doi.org/10.3233/ATDE240182), [author manuscript](https://research.chalmers.se/publication/540998/file/540998_Fulltext.pdf).
2. Team meeting minutes, 13 November 2026, supplied/shared project record. Existing minutes have not been revised by this deliverable.
3. Attendee messages about 27 November, supplied by Nicholas on 28 November; reported status only.
4. Repository source at `414958f6f14767f2504a58b15b6c543fe6d8e851`: four UAV scripts, editor/packages and build settings.

Mustafa's completed rationale table, Yusheng's actual authority/session diagram, Yicheng's pilot measurements and the external team's sample/interface have not been supplied in the material inspected. Their absence is recorded rather than replaced by invented consensus.
