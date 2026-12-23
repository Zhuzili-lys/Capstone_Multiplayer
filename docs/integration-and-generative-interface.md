# Integrated build and generative handover

Nicholas coordinates integration. Yusheng supplies networking/authority details, Mustafa supplies feature behaviour, and Yicheng supplies headset procedure/pilot evidence. These responsibilities need team confirmation where they differ from the old register.

## Architecture to confirm

```mermaid
flowchart LR
  A[User A: headset input] --> C[Shared UAV state and authority]
  B[User B: headset input] --> C
  C --> D[Client A: rebuild and display]
  C --> E[Client B: rebuild and display]
  G[External generative component] -. agreed output .-> V[Validation and model adapter]
  V -. agreed state or asset identity .-> C
```

Solid paths represent the intended role of existing networked scripts, not a completed runtime test. Dashed paths are the proposed generative interface. The checked manager prefab serialises `m_SessionType: 0`; the old handover identifies that as Distributed Authority. Scene/runtime overrides and the effective authority model still require verification. Do not describe this unconditionally as host-authoritative.

Existing state includes design parameters in `ParametricDrone`, axis state/RPCs in `DroneRotator`, hidden parts in `DronePartSelector`, and exploded state in `ExplodedView`. Generated mesh geometry cannot be assumed to follow the current parameter-rebuild path. The scripts' comments about generic imported models are not compatibility test evidence.

## Generative interface decision record

| Field | Proposed requirement / question | Current state |
|---|---|---|
| External owner and delivery | Named technical contact; sample date; component delivery date | Not confirmed; Xingang–Tomas discussion reported |
| Output type | Parameters, mesh/assembly, CAD file, or both? | Open |
| Invocation | File import, API or other; request/response identifiers | Open |
| Geometry conventions | Units, handedness, axes, origin, display scale, reference dimension | Must be declared and tested |
| Identity | Model/version ID and stable part IDs/hierarchy | Must be agreed for selection, hiding and late join |
| Parameter semantics | Names, units, ranges, dependencies and whether edits can be exported | Open |
| Runtime constraints | Tool/runtime dependencies, licences, compute location, authentication, sizes and load times | Open |
| Completion/failure | Valid response, timeout, malformed response, unsupported format, replacement | Define before implementation |
| Multi-user delivery | Parameters for deterministic rebuild OR versioned asset distribution and caching | Depends on output type |
| Compatibility | Rotate; select; hide; explode; design parameter edits; shared state | Test individually; unsupported operations must be explicit |

### Concrete acceptance fixture

Request three sample artefacts: a valid representative model, a revised version of the same model, and an intentionally invalid/unsupported sample with expected rejection. For each valid sample obtain the expected dimensions, orientation, model/part identifiers and supported operations.

Numbered integration procedure:

1. Start from the recorded commit on two devices and save the current state.
2. Request or import the valid sample; log its ID/version and source.
3. Validate declared units/schema and reject unsupported content before replacing the current model.
4. Compare the displayed reference dimension and orientation with the fixture expectations.
5. Exercise each declared supported feature and compare both users' states.
6. Join/rejoin a second client and verify that it receives the same model/version and state.
7. Apply the revised sample; verify that stale geometry/part IDs are not retained.
8. Attempt the invalid sample; require an explicit error and preservation of the prior valid state.
9. Record load time, failures, unsupported controls and evidence. A hand-created placeholder validates only the adapter path, not external-team integration.

## Integrated build sequence

1. **Inventory:** each member identifies their project/commit, editor, unique changes and tests. Preserve originals. Do not pick a project by folder timestamp.
2. **Candidate:** use a full clone of the agreed baseline; resolve source/LFS checks, install the pinned editor and verify cloud-service access.
3. **Import/compile:** open DroneRoom, resolve packages and record console errors. Keep a log of each fix; do not mass-update packages as a shortcut.
4. **Offline regression:** select/rotate/hide/show/explode/restore and supported dimensions on the agreed model.
5. **Two-user smoke test:** connect, confirm representation, apply changes from both endpoints, conflict, release, late join. Record session topology and both views.
6. **Team features:** integrate passthrough/import work individually, preserve `.meta` files and re-run affected tests. Those changes have not been supplied in this branch.
7. **Android:** build with the pinned editor and Android modules; record build log and APK hash. Inspect the resulting manifest/network behaviour rather than inferring permission from a single editor setting.
8. **Hardware:** install the same APK on target headsets; execute the numbered smoke test and record device/OS/refresh/network. Repeat local and physically remote conditions separately.
9. **Release:** tag the tested commit only after evidence is attached; unresolved failures remain visible. Prepare meeting slides from that evidence, including remaining external dependencies.

## Demonstration script for the next meeting

Show the shared commit/build ID and team branch/PR workflow. Launch two clients, identify each collaborator, manipulate the same UAV from each endpoint, demonstrate a conflict outcome and a late join. Show passthrough/import only at the tested maturity level. Finish with the criteria/results table and remaining integration decisions. Confirm the meeting date and realistic delivery estimate with the team; the reported two-or-three-week question is not an agreed deadline.
