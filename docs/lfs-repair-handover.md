# Unity asset storage verification, 18 December 2026

Commit `2e2ed0a` on `fix/unity-lfs-storage` changes only the storage of 279 asset paths relative to `67f5e3a`. Git now holds pointers for those files. GitHub LFS holds 259 distinct objects totalling 110,498,678 bytes. Some paths contain identical bytes.

## Independent checkout

A new clone with an empty LFS cache downloaded all objects from the team repository. We compared every affected file with the original Git content and checked the pointer SHA-256, size and cached object. All 279 matched. Git LFS fsck passed and git status showed no changes.

## Reproduce in a new folder

```powershell
git lfs install
git clone --branch fix/unity-lfs-storage https://github.com/Zhuzili-lys/Capstone_Multiplayer.git Capstone_LFS_check
cd Capstone_LFS_check
git lfs pull
git lfs fsck
git status --short
```

Expect a successful integrity check and no status entries. This verifies asset delivery only. Preserve local edits by using a new folder if an older checkout reports unexpected modifications.

## Merge order

Review the storage branch against main first. The simulator branch includes the same commit. After merging the storage change, review the simulator branch separately. Earlier commits retain the original binary blobs.
