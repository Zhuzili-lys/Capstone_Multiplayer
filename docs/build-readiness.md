# Baseline validation — updated 30 November 2026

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
- Nine validator tests passed, covering missing editor, unresolved pointer, duplicate GUID, missing metadata, invalid package JSON, missing scene, sparse checkout, missing bundled render-pipeline metadata and a valid fixture.

## Editor installation and compilation

The first check found no pinned editor or Android support. Unity **6000.6.7f1**, Android Build Support, SDK/NDK, CMake and OpenJDK have since been installed under `%LOCALAPPDATA%\Unity\Editors` and registered with Unity Hub. The original default installation path was restored; existing 6000.3.25f1 and 6000.6.1f1 editors were retained.

The first real compile failed with CS0246 for `MaterialReferenceChanger`. Four render-pipeline source files lacked `.meta` files in the new installation/cache; the two core metadata paths were exactly 260 characters long. This is consistent with the [installer/path-length issue described by Unity](https://discussions.unity.com/t/errors-when-creating-a-new-unity-6-3-urp-project-the-type-or-namespace-name-materialreferencechanger-could-not-be-found/1701487/31).

The existing 6000.6.1f1 installation contained the same render-pipeline package version (17.6.0), byte-identical source files and their original metadata. Only those four matching metadata files were restored to both the new installation and project cache (eight metadata writes). Source hashes and paths were recorded locally. No application C# code or package versions changed. Do not invent new package GUIDs or copy metadata from unrelated source versions.

After repair, editor compilation completed sufficiently to create `Assets/Settings/Build Profiles/Android.asset`; the profile-creation command exited successfully. The Android build has started and accepted the numeric Android-target fallback, but the generated profile's empty platform GUID produces a warning. Existing XR sample deprecation warnings are also recorded.

The updated readiness checker returns **19 passes, zero failures** on the full repaired checkout, including the new bundled-metadata check. This source/setup check does not establish cloud access, generated Android permissions, Unity event bindings or runtime behaviour.

## Remaining build evidence

Finish and inspect the APK build, record the active session mode and reconcile missing team changes. Then test the APK according to the integration procedure. Passthrough/import updates, generative samples and a team-wide inventory are still missing from this baseline.

The APK build is in progress at this update; no packaging pass is claimed yet. No physical headset or remote-collaboration test has been completed, and ADB reported no connected devices. Remote publication of the LFS correction and branch-protection configuration remain separate access-dependent tasks.
