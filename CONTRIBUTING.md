# Team development workflow

Working agreement proposed by Nicholas, 28 November 2026. The files are prepared; team acceptance and remote branch rules are not yet established.

## First-time setup

The repository owner must grant collaborator access to each developer before the direct-push workflow below can work. GitHub sign-in alone does not grant repository permissions. `maddenic` was authenticated successfully but had only read access when checked on 29 November; Mustafa's and Yicheng's GitHub handles still need confirmation. Ask the owner to verify all four invitations are accepted. A fork can carry documentation/code review, but GitHub rejected new LFS-object uploads to this public fork, so the asset repair needs upstream write access.

Install Git, Git LFS and the exact editor in `ProjectSettings/ProjectVersion.txt`, including Android Build Support, SDK/NDK and OpenJDK. Use a local folder outside OneDrive/Teams synchronisation, for example `C:\Dev`.

```powershell
git lfs install
git clone https://github.com/Zhuzili-lys/Capstone_Multiplayer.git C:\Dev\Capstone_Multiplayer
cd C:\Dev\Capstone_Multiplayer
git lfs pull
git status --short
```

Do not open the source-audit copy as a working baseline until its complete-checkout/LFS checks pass. Do not assume a downloaded ZIP includes the LFS asset contents. If the checkout immediately shows modified assets, investigate the LFS/attribute mismatch before staging files; preserve any genuine edits.

Add the project in Unity Hub using **6000.6.7f1**. Open `Assets/Scenes/DroneRoom.unity`. Record package-resolution and compiler errors. Verify access to the correct Unity cloud project with Yusheng; do not substitute a new cloud project merely to dismiss configuration errors.

The readiness checker currently targets Windows editor paths. If your editor is installed outside the standard Hub directory, pass its parent installation root, for example `python tools/check_project.py --editor-root "$env:LOCALAPPDATA\Unity\Editors" --output readiness.json` in PowerShell. A source-check pass is not an Android build or headset test.

## Daily work

1. Record your task and the scripts, prefabs or scenes you intend to change. Agree one active editor for a shared scene/prefab; use separate feature prefabs/scenes where practical.
2. Start from a clean worktree, update main and create a short task branch:

```powershell
git switch main
git pull --ff-only
git switch -c feature/your-task
```

3. Make one coherent change. Keep `.meta` files with their assets. Preserve Force Text serialisation and visible meta files; do not regenerate GUIDs to fix a merge.
4. Test the affected behaviour and record the exact build/commit and devices. Inspect `git diff` and stage only the intended files. Include changed package locks with intentional package changes.
5. Commit and push the task branch, then open a pull request using the repository template. Have another teammate review it. Integrate incoming main changes and re-run affected checks before merging.
6. Nicholas coordinates integrated-build checks. A teammate verifies reproduction from the shared commit. Tag a release only when its stated checks pass and the evidence is attached.

For merge conflicts, inspect both changes and resolve the intended behaviour; do not choose “ours/theirs” for an entire scene without checking references. If a scene merge is unclear, coordinate its owner and reproduce the change in Unity. The existing `unityyamlmerge` attribute requires a correctly configured local merge driver to provide Smart Merge; the attribute alone does not configure it.

## Before adopting the baseline

Each person supplies: project path or branch/commit; Unity version; changed scripts/scenes/prefabs/packages; features they believe work; exact device tests; evidence location. Preserve their project before migration. Reconcile asset identities and dependencies individually. Do not import an entire second Unity template over this one.

## Proposed repository rules

- Main accepts reviewed pull requests, with at least one teammate review and relevant test evidence.
- No force pushes to main; no direct integration of unexplained binary churn.
- Configure branch protection if supported by repository plan and permissions. Until configured, these remain a team working agreement, not enforced controls.
- Commit `Assets`, `.meta` files, `Packages` and `ProjectSettings`. The existing ignore rules exclude generated folders/build output. Preserve those rules.
- Keep large binary assets under the existing LFS policy. New LFS tracking does not automatically migrate old Git history; any history rewrite is a separate coordinated decision.
- Never put access tokens, signing keys or cloud-service secrets in commits. Cloud project identifiers are not themselves proof of service access.

References: [Unity asset metadata](https://docs.unity.com/en-us/engine/6000.0/manual/assets-and-media/import-assets/asset-metadata), [GitHub LFS collaboration](https://docs.github.com/en/repositories/working-with-files/managing-large-files/collaboration-with-git-large-file-storage), [GitHub protected branches](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches).
