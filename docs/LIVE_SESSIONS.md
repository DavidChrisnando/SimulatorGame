# Live sessions with Scene Fusion

A live session lets David and his partner edit the same Unity scene at the same time.

## Live session or branch?
| Use | When |
|---|---|
| **Live session** | You are both free and want to arrange one scene together: placing furniture, trying a layout, choosing lighting |
| **Your own branch** | Everything else: models, prefabs, scripts, text, prices, and any work done alone |

When unsure, use your own branch. A live session is not a backup. Only Git keeps your work.

## Before
1. Make and commit any new models, materials or prefabs first.
2. Both tell your own Claude: **"Prepare a live session."** Agree on the branch and the scene.
3. Both open the project and that scene. The Console should show no red errors.

## During
1. **David starts:** **Window > Scene Fusion**, then start a session. Wait for `Connected to Scene Fusion session` in the Console and green ticks on the objects.
2. **Partner joins** and waits for the same signs. David stays in, because an empty session closes after about 20 seconds.
3. Both must also see `[SceneFusionUdpWorkaround] UDP client frames turned off`. If it's missing, leave and tell Claude.
4. Move, add and arrange objects in the scene. Don't edit scripts or prefabs, rename or delete assets, or run a tool from the **Hotel Juragan** menu.
5. If the connection drops, stop editing until the ticks are green again. Changes made while reconnecting can be lost.

## After
1. **Partner leaves first.**
2. **David** saves the scene with **File > Save**, then leaves. Only David commits and pushes it.
3. **Partner** doesn't commit the scene. Close Unity and tell Claude: **"The live session is finished, get David's version."**

## If something goes wrong
| Problem | Do this |
|---|---|
| Stuck on "Loading sessions..." | Log out in the Scene Fusion window, sign in again |
| "Connection failed" or a timeout when David starts or rejoins | David starts a new session, and the partner joins that one |
| Red errors keep repeating | Both leave. Take a screenshot of the first red error before reopening Unity |
| The two screens don't match | David's version counts. Partner leaves and joins again |

## For Claude
- **Prepare:** ask them to save and close Unity. Commit their own work on their own branch, then switch to the agreed branch and pull. Confirm that both laptops show the same `git log -1 --oneline` and no uncommitted changes. Never switch to or from a branch without Scene Fusion while Unity is open.
- **David's side, after:** commit only the scene and files that belong to the session, then push the branch.
- **Partner's side, after:** check with `git status` what changed. If it is only the shared scene, run `git stash -u`, then `git pull`. If there is anything else, ask her first. Then return to her own branch.
- Scene Fusion adds an object called `Scene Fusion Guids` to each shared scene. Leave it there.
- The workaround and its reason are B-01 in [BUGS.md](BUGS.md).
