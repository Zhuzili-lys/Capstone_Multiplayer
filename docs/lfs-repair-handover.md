# Maintainer handover: legacy LFS storage

## Problem and verified local repair

At application baseline `414958f6f14767f2504a58b15b6c543fe6d8e851`, 279 binary assets match the repository's LFS attributes but are stored as ordinary Git blobs. A full checkout reports that they should have been pointers. The new local commit `40bae4e` stores correct LFS pointers without rewriting history. SHA-256 comparison verified all 279 original Git blobs, working assets and local LFS objects, including pointer size/OID; no asset content changed.

## Why this repair is not in the review PR

The authenticated `maddenic` account has read-only upstream access. GitHub rejected new LFS uploads to `maddenic/Capstone_Multiplayer` because it is a public fork. Publishing pointer commits without their objects would produce an incomplete checkout, so the review PR contains only documentation/workflow/tooling changes. The local repair branch and objects are preserved.

## Preferred next step

Yusheng grants `maddenic` collaborator write access to `Zhuzili-lys/Capstone_Multiplayer`. Nicholas can then push the already verified repair branch and its LFS objects upstream for review. Keep this separate from a claim that the Unity build or hardware tests pass.

## Maintainer alternative

A maintainer with upstream/LFS upload rights can reproduce the repair in a **fresh full clone**, preserving all existing development copies:

```powershell
git lfs install
git clone https://github.com/Zhuzili-lys/Capstone_Multiplayer.git C:\Dev\Capstone_LFS_Repair
cd C:\Dev\Capstone_LFS_Repair
git switch -c fix/lfs-storage 414958f6f14767f2504a58b15b6c543fe6d8e851
git lfs pull
git add --renormalize -- Assets
git diff --cached --stat
```

For this baseline the expected staged repair is exactly 279 assets. Confirm the staged data consists of LFS pointers to the original asset SHA-256 and size; stop if any genuine content changes or unexpected files appear. Do not run this indiscriminately on a teammate's dirty worktree. Commit the verified correction, run `git lfs fsck`, and push the branch normally so the pre-push hook uploads the objects. Do not use `GIT_LFS_SKIP_PUSH` for publication.

After publication, reproduce the project in another full clone and verify asset availability. There is no need for a force push or history rewrite to make future checkouts consistent. Old raw blobs remain in historical commits.
