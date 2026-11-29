# Baseline readiness — 28 November 2026

Candidate application source: `414958f6f14767f2504a58b15b6c543fe6d8e851`.
LFS correction: `40bae4e` on the integration branch. No application code or asset content changed in that correction.

**Publication boundary, 29 November:** the results below were measured on the full local integration checkout containing `40bae4e`. That repair is not part of the fork's documentation/workflow review branch. GitHub refused new LFS objects on the public fork, and the authenticated account does not have upstream push rights. The upstream baseline therefore retains the original LFS mismatch until a maintainer publishes the repair.

## Verified

- Full checkout and LFS pull completed.
- 279 files were matched by LFS attributes but stored as ordinary Git blobs. They were converted in a new commit, without rewriting history.
- SHA-256 validation compared every original Git blob with its working asset and new local LFS object, and checked the staged pointer OID/size. **279/279 matched**, totalling 113,015,942 bytes of original content.
- `git lfs fsck --pointers HEAD` passed after the repair.
- Required scene/configuration files exist; enabled scene files are present.
- Package manifest and lock parse as JSON (package resolution has not been run).
- Force Text and Visible Meta Files are configured.
- No unresolved LFS pointers were found in working-tree Assets.
- Asset files have metadata; metadata GUIDs are valid and no duplicates were found.
- Eight validator tests passed, covering missing editor, unresolved pointer, duplicate GUID, missing metadata, invalid package JSON, missing scene, sparse checkout and a valid fixture.

## Not ready for a build on the inspected machine

The pinned editor **6000.6.7f1** and its Android support directory were not found in the standard Unity Hub editor location. Installed versions inspected were 6000.3.25f1 and 6000.6.1f1. Supply a different installation root to the checker if the exact editor is installed elsewhere. Do not silently change ProjectVersion.txt to make this check pass.

The readiness run returned **16 passes and 2 failures**, both concerning that editor installation and Android support. This is a source/setup result, not compilation success. The checker does not verify SDK completeness, cloud access, generated Android permissions, Unity event bindings or runtime behaviour.

## Remaining build evidence

Install/locate the exact editor and Android modules, resolve packages, compile, record the active session mode and reconcile the missing team changes. Then build and test the APK according to the integration procedure. Passthrough/import updates, generative samples and a team-wide inventory are still missing from this baseline.

No Unity compile, APK build, physical headset test or remote collaboration test was completed in this audit. Remote branch publication and branch-protection configuration are separate from these local results.
