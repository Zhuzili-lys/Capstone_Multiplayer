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
- Package manifest and lock parse as JSON; subsequent Unity compilation and Android build succeeded.
- Force Text and Visible Meta Files are configured.
- No unresolved LFS pointers were found in working-tree Assets.
- Asset files have metadata; metadata GUIDs are valid and no duplicates were found.
- Nine validator tests passed, covering missing editor, unresolved pointer, duplicate GUID, missing metadata, invalid package JSON, missing scene, sparse checkout, missing bundled render-pipeline metadata and a valid fixture.

## Editor installation and compilation

The first check found no pinned editor or Android support. Unity **6000.6.7f1**, Android Build Support, SDK/NDK, CMake and OpenJDK have since been installed under `%LOCALAPPDATA%\Unity\Editors` and registered with Unity Hub. The original default installation path was restored; existing 6000.3.25f1 and 6000.6.1f1 editors were retained.

The first real compile failed with CS0246 for `MaterialReferenceChanger`. Four render-pipeline source files lacked `.meta` files in the new installation/cache; the two core metadata paths were exactly 260 characters long. This is consistent with the [installer/path-length issue described by Unity](https://discussions.unity.com/t/errors-when-creating-a-new-unity-6-3-urp-project-the-type-or-namespace-name-materialreferencechanger-could-not-be-found/1701487/31).

The existing 6000.6.1f1 installation contained the same render-pipeline package version (17.6.0), byte-identical source files and their original metadata. Only those four matching metadata files were restored to both the new installation and project cache (eight metadata writes). Source hashes and paths were recorded locally. No application C# code or package versions changed. Do not invent new package GUIDs or copy metadata from unrelated source versions.

After repair, editor compilation and Android profile creation completed successfully. The Android build then succeeded using `Assets/Settings/Build Profiles/Android.asset`. The profile's empty platform GUID produces a warning, with Unity accepting the numeric Android-target fallback. Existing XR sample deprecation warnings and non-fatal licensing entitlement messages remain in the log.

The updated readiness checker returns **19 passes, zero failures** on the full repaired checkout, including the new bundled-metadata check. This source/setup check does not establish cloud access, generated Android permissions, Unity event bindings or runtime behaviour.

## Verified Android artefact

- Build result: **Success**, Unity CLI and Editor exit code 0.
- APK: `Builds/Capstone-baseline.apk`, **98,766,601 bytes**.
- SHA-256: `34a9d231192ddee2577e73b062672a01d9fee3686e09bef62c566f3d7285ab70`.
- Package: `com.DefaultCompany.VRMultiplayer`; label: `My project`; version 0.0.1 (code 1).
- Architecture: `arm64-v8a`; minimum Android API **34**, target API **36**.
- Manifest contains `android.permission.INTERNET`.
- ZIP CRC check passed (409 entries); Android APK signature verification passed using v2 signing.

This is a baseline build candidate, not a release validated on a Quest. The existing application identifier/label were retained. Device OS compatibility must be checked against the minimum API before installation.

The build used the full local checkout at `c4fc513` plus the generated profile. Unity automatically reserialised rendering settings and added a scripting define/cloud-enabled setting during the build. The resulting six-file settings diff was retained locally as `post-build-settings.patch`; those generated updates are not part of this PR. No application C# code or package manifest/lock versions were changed. The APK is therefore **not evidence of a clean-clone acceptance run of the PR branch**. Logs, profile hash, metadata-repair report and APK metadata are retained in the local build record.

## Build command

With the pinned editor installed and registered, run from a full project checkout:

```powershell
unity build . --profile "Assets/Settings/Build Profiles/Android.asset" --output-path "Builds/Capstone-baseline.apk" --log-file "Logs/android-build.log" --no-tail --non-interactive
```

If the editor is not registered, add `--editor-path` with its full `Unity.exe` path. Inspect generated settings changes and preserve the log. Run the readiness checker before building, including the bundled-metadata check.

## Remaining integration evidence

Record the active session mode and reconcile missing team changes. Then test the APK according to the integration procedure, including same-network and physically remote conditions. Passthrough/import updates, generative samples and a team-wide inventory are still missing from this baseline.

No physical headset or remote-collaboration test has been completed, and ADB reported no connected devices. Remote publication of the LFS correction and branch-protection configuration remain separate access-dependent tasks. The four-member clean-clone/onboarding criterion remains open.
