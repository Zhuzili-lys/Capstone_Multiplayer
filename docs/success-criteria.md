# Master success-criteria matrix

Version 0.3 | 2026-11-30

Proposed; no team or supervisor approval recorded. Local setup and APK build evidence are recorded separately; no final criterion acceptance is claimed.

Pilot counts find defects and assess measurement methods; they do not establish population reliability. Freeze procedures and justified thresholds before final data collection. Record all failures and timeouts. Distinguish deterministic software tolerances from human-task tolerances.

## SC-01 — O1: select and hide/show the intended component

**Owner input:** Mustafa; Yicheng tests

**Metric:** Correct selections / attempted selections; hidden-set agreement; unintended state changes (count).

**Procedure:** Use a fixed labelled model and expected part list. For each part, point and select, hide it, then show all. Repeat 10 pilot sequences per controller and device; include empty-space input and re-selection. Log selected/hidden IDs and failures.

**Acceptance:** Every scripted case selects the intended ID and produces exactly the expected hidden set; show-all restores every part; zero unrelated state changes. Human task-time and success-rate requirements remain open if usability claims are made.

**Justification:** Component identity and restoration are discrete functional requirements: a different part or persistent hidden part changes the meaning of the review. Passing the finite suite does not prove error-free use by all users.

**Evidence:** Feature/control table, labelled fixture, IDs before/after, device recording and logs.

**Status:** Draft; test not run; Mustafa's table not received.

## SC-02 — O1: rotate and restore without unintended movement

**Owner input:** Mustafa

**Metric:** Angular error from expected quaternion (degrees); pivot displacement (m); number of axis changes and unintended grabs.

**Procedure:** Record initial pose and model centre. Apply eight short presses at the configured 45-degree step on each axis; exercise holds clearly below/above the configured 0.45-second threshold, and near-boundary holds separately with frame timing logged. Repeat with two-handed grabbing available.

**Acceptance:** Correct axis cycle and one action per input; eight 45-degree steps return to the initial orientation; no unintended grab. Proposed numerical software-test tolerances: 0.01 degrees angular error and 0.0001 m pivot drift in a fixed virtual frame.

**Justification:** Eight steps should compose to a full turn. Tolerances are proposed allowances for floating-point computation, not physical tracking accuracy or a validated human perceptual threshold; verify stability in the pilot. Grip/rotation conflict is explicitly flagged in the source comments.

**Evidence:** Initial/expected/measured transforms, input duration/frame records, binding configuration.

**Status:** Draft; numerical tolerances need pilot confirmation.

## SC-03 — O1: preserve model dimensions and restore exploded layout

**Owner input:** Mustafa

**Metric:** Absolute geometry error in model-space mm; restored local-position error; valid/invalid input outcomes.

**Procedure:** For each supported dimension test minimum, midpoint and maximum; check invalid values using the supported input interface. Measure known dimensions before display scaling and after converting world dimensions back to model units. Explode, edit a parameter, restore and compare against a freshly constructed assembled reference; pilot 10 cycles.

**Acceptance:** Dimensions agree with the declared geometry formula within a proposed 0.01 mm software tolerance; restored positions agree within the same model-space tolerance. Invalid inputs follow an explicitly agreed rejection/clamp policy. No physical-design validity is inferred.

**Justification:** The test verifies unit conversion, geometric construction and reversibility. The tolerance is for deterministic numerical checks, not manufactured dimensions or headset tracking. Inspector Range attributes alone do not establish runtime input validation.

**Evidence:** Parameter/units/formula table, measured geometry, scale transform, invalid-input policy and regression logs.

**Status:** Draft; supported runtime parameter UI and invalid-input policy need confirmation.

## SC-04 — O2: consistent shared model state

**Owner input:** Yusheng; Yicheng tests

**Metric:** Discrete state mismatch count; parameter mismatch; positional and angular error in a common virtual frame; settling time (ms).

**Procedure:** Perform 20 pilot changes from each endpoint: parameters, rotation, hidden parts and exploded state. Associate events with IDs and compare both clients after each change. Repeat under local and separate-network conditions. Record transient and settled errors separately.

**Acceptance:** Every completed case converges to the same parameter values, hidden set, axis and exploded state. Numerical pose error and settling deadline must be frozen from review-task tolerances and pilot measurement resolution before a final pass can be claimed.

**Justification:** Different discrete states mean participants are reviewing different designs. A task-derived pose/time budget is needed; an arbitrary latency or tracking threshold would not demonstrate suitability.

**Evidence:** Paired state logs, common-frame definition, event IDs, timestamps, failures and network conditions.

**Status:** Functional criterion drafted; performance acceptance blocked on task/pilot inputs.

## SC-05 — O2: defined ownership and conflict handling

**Owner input:** Yusheng

**Metric:** Authoritative owners per object; unresolved conflicts; divergent final states; recovery time (s).

**Procedure:** Confirm active session/authority topology. Pilot 10 simultaneous-grab/edit conflicts, reverse actor order, release and disconnect the owner. Log authority transitions and accepted/rejected actions; repeat local and remote.

**Acceptance:** Exactly one authority outcome for each object at a time; all completed trials reach a common state; no permanent lock after the specified recovery procedure. Policy and recovery deadline must be agreed before final acceptance.

**Justification:** A shared edit requires a deterministic authority policy. The source's client ChangeOwnership call must be assessed against the active topology, rather than assumed correct from a comment.

**Evidence:** Authority state diagram, configuration, ownership logs, conflict winner/rejection and recovery outcomes.

**Status:** Policy/topology and recovery limit pending Yusheng's confirmation.

## SC-06 — O2: late join and collaborator representation

**Owner input:** Yusheng

**Metric:** State-field agreement on join; duplicate/missing identities; join-to-ready time; head/hand representation presence.

**Procedure:** Change the model before the second client joins. Pilot five joins and five reconnects if reconnect is in scope. Check model/version, parameters, pose, hidden/exploded state and identity; move head/hands and verify the corresponding remote representation.

**Acceptance:** All agreed state fields match once ready; exactly one representation per connected participant; head/hand cues correspond to the correct person. Freeze join-time limit from task requirements before final acceptance.

**Justification:** A joining collaborator must receive current state rather than a default design, and identity must remain unambiguous. Presence is a functional criterion; accuracy/latency require separate measurement.

**Evidence:** Before/after state snapshots, connection/identity logs, two views and representation specification.

**Status:** Draft; representation specification and join-time limit pending.

## SC-07 — O2: physically remote collaborative task

**Owner input:** Yusheng and Yicheng

**Metric:** Completed task sequences / attempted sequences; disconnect count; action-to-visible-update delay median/p95/max, timeout count and measurement uncertainty.

**Procedure:** Run one agreed inspect/change/explain sequence from two physically separate locations and networks, with device, transport and locations recorded. Repeat five pilot sessions. For remote one-way timing calibrate clocks and uncertainty; otherwise report RTT or a separately validated observation method, not uncalibrated timestamp subtraction.

**Acceptance:** All pilot task sequences complete with the agreed shared outcomes and no unrecovered disconnection. This is a feasibility gate. No acceptable-latency or final reliability claim until a task-based limit and final trial plan are approved.

**Justification:** Physically remote operation is an explicit project requirement distinct from LAN operation. Small pilot counts are appropriate for finding faults, not establishing a population-level reliability percentage.

**Evidence:** Separate LAN/remote records, endpoint configuration, raw timing data, uncertainty analysis and failures.

**Status:** Draft; remote test not performed and latency limit not justified yet.

## SC-08 — O3: usable external generative output

**Owner input:** Nicholas + external technical contact

**Metric:** Valid sample import success; reference-dimension error; supported-feature pass count; model/version agreement; load time (s); invalid-input outcome.

**Procedure:** Execute the nine-step procedure in the integration document using a real valid sample, revised sample and invalid sample. Check both clients and late join; compare declared dimensions/orientation and part IDs. Test every promised feature individually.

**Acceptance:** Every agreed valid fixture loads with correct identity, units, orientation and supported operations; both clients obtain the same model/version. Invalid input preserves the prior valid model and reports an error. Geometry tolerance, supported operations and load-time budget must be set in the interface contract.

**Justification:** Displaying a mesh alone does not establish compatibility with parameter editing, exploded parts or multiplayer replication. Acceptance must follow the actual external output contract.

**Evidence:** Versioned real samples, confirmed interface, dimension checks, feature compatibility table and paired logs.

**Status:** Draft; external sample/contract not received.

## SC-09 — O4: target-headset operation and passthrough

**Owner input:** Yicheng; Nicholas integrated build

**Metric:** Launch/task success, crash count, CPU/GPU frame-time distributions (ms), dropped/reprojected frames; passthrough activation/visibility and retained interaction state.

**Procedure:** Use the same APK on each target headset; record OS, refresh rate and mode. Pilot a 10-minute fixed feature sequence with profiling. If supplied, toggle passthrough and repeat interactions; test on each supported device. Record thermal/runtime conditions and all interruptions.

**Acceptance:** No crash during the finite pilot, successful launch and correct scripted controls. Passthrough, if included, shows the real environment while retaining the agreed virtual interactions/state. Freeze sustained frame-time/missed-frame limits and final duration after pilot; at 72 Hz the nominal frame interval is 13.89 ms.

**Justification:** The frame interval follows 1000/refresh-rate, not an arbitrary FPS claim. A ten-minute pilot exposes basic faults but cannot establish long-session stability. Passthrough does not prove physical-object alignment/tracking.

**Evidence:** APK hash, commit, device/OS/refresh, profiler export, task logs and passthrough evidence.

**Status:** Baseline APK built and integrity/signature verified on 30 November; headset operation and passthrough remain untested.

## SC-10 — O5: four-person reproducible development

**Owner input:** Nicholas; all four members

**Metric:** Successful clean-clone editor setups / four members; clean-clone Android build outcome; reviewed changes; device smoke-test outcome.

**Procedure:** Each member clones the same agreed commit with LFS, uses the pinned editor and opens DroneRoom. Record import/compile results. A second machine builds the APK; run the defined two-device smoke sequence. Exercise one small task-branch/PR/review cycle per member.

**Acceptance:** 4/4 members reproduce the editor baseline and demonstrate the workflow; clean-clone Android build and device smoke test pass at the recorded commit. No unresolved asset pointers or missing metadata; no unique local work silently overwritten.

**Justification:** The four-member count comes directly from the team requirement. Reproduction verifies shared source completeness; it is not a scientific claim that the interface improves design review.

**Evidence:** Four onboarding records, pull requests/reviews, source checks, build log, APK hash and hardware test.

**Status:** Workflow and draft PR prepared; local baseline APK built and verified. Four-person onboarding, clean-clone build and headset acceptance remain incomplete.

## SC-11 — Conditional O6: improved design-review outcome

**Owner input:** Nicholas; team

**Metric:** Correct identified issues/errors, completion time and pre-specified clarity rating; effect estimate and uncertainty relative to baseline.

**Procedure:** Define equivalent review tasks in XR and a specified desktop workflow. Counterbalance order and record familiarisation. Before final collection define participants, task scoring, practically meaningful effect, analysis and sample-size rationale with the supervisor. Pilot separately.

**Acceptance:** Claim superiority only if the pre-specified effect/uncertainty criterion is met without violating the agreed error criterion. Until that criterion and study design are approved, restrict conclusions to technical feasibility and exploratory observations.

**Justification:** The project motivation is a hypothesis. Faster performance at the cost of more missed issues may not be beneficial; a comparative test must measure the actual review outcome.

**Evidence:** Approved protocol, baseline, task scores, participant-level data, effect/uncertainty analysis and applicable study requirements.

**Status:** Conditional; no comparative study approved or completed.
