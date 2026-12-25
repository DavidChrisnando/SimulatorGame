# Setup

How to prepare a laptop for this project. Steps not yet tested on both laptops are marked *untested*.

## 1. Install the tools
1. **Unity Hub**, then Unity [6000.3.31f1](https://unity.com/releases/editor/whats-new/6000.3.31f1). Both laptops need this exact version. On an M1 Mac choose the Apple silicon build.
   - The editor needs about 14 GB free during installation. Android Build Support adds at least 7 GB, so leave it out until T-09 unless you have 35 GB or more free.
2. **Git and Git LFS.**
   - Mac, with [Homebrew](https://brew.sh): `brew install git git-lfs`
   - Windows: install [Git for Windows](https://git-scm.com/download/win), which includes Git LFS.
3. Run `git lfs install` once on each laptop, **before** cloning. Without it, models and images arrive as tiny text files.

## 2. Get the project (*untested* from a fresh clone)
```
git clone https://github.com/DavidChrisnando/SimulatorGame.git
cd SimulatorGame
git lfs pull
```
In Unity Hub choose **Add > Add project from disk** and select this folder. The first opening is slow because Unity rebuilds its cache.

If Unity Hub offers to upgrade the project, cancel. It means the wrong Unity version is installed.

**Check:** the scene `Assets/_Game/Scenes/Neighbourhood` opens, the Console shows no errors, and `git status` lists no changes.

## 3. Connect Claude Code to Unity (tested on David's Mac)
From Unity's guides for the [plugin](https://docs.unity.com/en-us/ai/unity-plugin/claude-code) and the [Pipeline package](https://docs.unity.com/en-us/unity-cli/unity-pipeline/unity-pipeline-package).

The Pipeline package is already in the project, so `unity pipeline install` is only needed if `unity status` can't find it. With the project open in Unity, run this in a terminal in the project folder:
```
unity auth login
unity status
```
Then in Claude Code:
```
/plugin marketplace add Unity-Technologies/unity-agent-plugin
/plugin install unity@unity-agent-plugin
```

## 4. Prepare for scene conflicts (*untested*)
Run this once in the project folder, in Terminal on a Mac or Git Bash on Windows.

Mac:
```
git config merge.tool unityyamlmerge
git config mergetool.unityyamlmerge.trustExitCode false
git config mergetool.unityyamlmerge.cmd "'/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/Helpers/UnityYAMLMerge' merge -p \"\$BASE\" \"\$REMOTE\" \"\$LOCAL\" \"\$MERGED\""
```
On Windows, use the same commands with this path: `C:/Program Files/Unity/Hub/Editor/6000.3.31f1/Editor/Data/Tools/UnityYAMLMerge.exe`

### Scene conflicts
Git stops on purpose when two people changed the same scene or prefab.
- To cancel and return to where you were: `git merge --abort`
- To combine both versions with Unity's tool: `git mergetool`, then open the scene and check it before committing

If you're unsure, cancel and ask Claude.

## GitHub storage
GitHub's free plan includes [10 GiB of Git LFS storage and 10 GiB of downloads a month](https://docs.github.com/en/billing/concepts/product-billing/git-lfs). Every saved version of a large file counts, so commit finished models and textures instead of every small change.
