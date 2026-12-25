# Jelly’s afternoon at Hotel Juragan

**Thursday 24 December 2026 · ART-01 · @jellyjiwi**

By the end of the afternoon, David should be able to see what a first-time player found confusing and tell which bed costs more without reading a label. One convincing room is enough.

**Start here.** In GitHub Desktop, open SimulatorGame, choose **Fetch origin → Current Branch → partner/art-01-kamar-1** and **Pull origin** if offered. Keep unfinished work in its own checkout. Open the updated project root in Claude Code and type **Hi**. David can be offline. Leave Scene Fusion off.

[Resume or record progress](notes.md) · [Optional fan experiment](higgsfield.md) · [Other partner tasks](../../PARTNER_TASKS.md#how-to-work)

## For Claude when Jelly says hi

Read [notes.md](notes.md) first. Use the first unfinished step and the last handoff. Tell Jelly in plain English what you found, what you can do locally and her next action. Give one step at a time. Run the safe technical steps yourself. Let Jelly play without hints and choose the look. Record progress as you go so a new session can continue. A GitHub connection alone does not give you control of her Mac, Blender or Unity.

For the first session, start with something like “Hi Jelly! Today we’ll try the game as a new player, then make one bedroom upgrade easy to spot. I’ll check the game copy and save first.” Only report access or test results you have actually verified. If Unity is unavailable, mark the playtest pending and start Blender. If Blender is unavailable, prepare the room sketch and an editable Blender Python script outside the game project. Ask only for actions or decisions you genuinely need.

## This afternoon

Use these Melbourne times as a flexible example. Shift them to suit her start time. If time is short, prioritise first impressions and two matching bed previews.

| Time | Activity | Evidence to keep |
|---|---|---|
| 1.00–1.20 pm | Prepare the separate game copy and protect saves. Check Blender access while Unity imports. | Version, save status and tool access |
| 1.20–2.00 pm | Play the opening blind for 10 minutes. Then check the early upgrade and later floors if test saves exist. | Best moment, up to three problems and one upgrade she wanted |
| 2.00–2.25 pm | Pick colours from Jelly’s existing palette. Frame the room from the gameplay camera. | A plain first view with the doorway and walking space visible |
| 2.25–3.30 pm | Model one wooden frame, a thin mattress and a clearly improved bed. | Starter and upgraded previews from the same angle |
| 3.30–4.15 pm | Add the messy state, a few local details and a material pass. Review at 640 px and revise. | Three states if time allows, plus one before-and-after comparison |
| 4.15–4.45 pm | Check scale and mobile budgets. Try the fan in Blender. Only compare Higgsfield if already approved. | Asset counts, time and optional comparison |
| 4.45–5.00 pm | Update the handoff and check the files. | [Notes](notes.md), previews, next action and any checks still pending |

## Play the eight-room build safely

1. Keep the art checkout separate from gameplay. Check `git status`, `git worktree list` and `git fetch origin` first. Preserve all existing work. Check [PR #1](https://github.com/DavidChrisnando/SimulatorGame/pull/1) and its latest handoff for a newer build explicitly cleared for play with its matching scene. Use that exact tested commit if available and note its SHA. If checks are still running or the scene is uncertain, use the fallback here. Read the [playtest guide](https://github.com/DavidChrisnando/SimulatorGame/blob/5f71cffbdb192f15e1642d16b47dc95b0961ec37/docs/PLAYTEST.md) for the reviewed build. The fallback uses the tested game at `5a514d5` with scene `7f6efd7`, included in the documentation snapshot below. Newer changes on PR #1 may still need verification.
2. For a newer cleared version substitute its verified snapshot SHA in the command. Reuse an existing matching playtest copy, or create a detached copy in an **unused** sibling folder from the repo root. Use a different name if the folder already exists.

   ```sh
   git worktree add --detach ../HotelJuragan-Playtest 5f71cffbdb192f15e1642d16b47dc95b0961ec37
   ```

3. In Unity Hub add that folder from disk with **Unity 6000.3.31f1**. In the Project window open **Assets → _Game → Scenes → Neighbourhood**. This is the playable scene for ART-01. Leave HotelMain, the scene generator, packages and settings alone. Keep your art checkout open in Claude Code. Leave David’s running Unity tests and saves alone. If anyone is already testing on this same machine, wait for that run to stop before playing, and work on Blender meanwhile.
4. **Before Main Baru**, check where this build saves progress and back up any existing local save outside Git. Two folders can share one save. If the save is uncertain, use Lanjutkan or start Blender. Keep saves private.
5. Press Play. Let Jelly explore for 10 minutes without clues. Then try serving a guest, cleaning, buying an upgrade and opening HP. This build may still sell you the starting plot. The revised opening gives the family land up front. Record the version you actually saw. After the blind test, check whether the first payment was obvious, when the first room felt too small and whether shorter cleaning feels better. On the revised build check the two goal choices, room icons on both floors and whether the phone covers a label or the goal covers the hotel name. Skip features absent from your build. Keep actual play times separate from automated runs.
6. If four- or eight-room test saves are available, stop Play and protect the current run before loading one. Check stairs, camera obstruction, overlapping labels, finding an urgent room and the restaurant. Otherwise use screenshots for a separate visual review or skip ahead to art. There is no need to play for hours.
7. For each issue record what you expected, what happened, the in-game day, how to repeat it and a cropped screenshot if useful. Flag stiff Indonesian wording. Distinguish first-hand play from screenshot feedback. Leave gameplay fixes to David.

**Controls when needed** — WASD or arrows to walk, E to interact, H for HP, Esc to go back, right-drag to turn, scroll to zoom and click dialogue answers.

## First Blender session

1. **Protect work in progress.** Follow [the project startup steps](../../../CLAUDE.md). Use the prepared `partner/art-01-kamar-1` branch. Keep palette and dialogue changes on their own branches. If you opened these notes from PR #5, use the partner branch for artwork. Keep any unfinished work in its original folder.
2. **Use your existing colours.** Read `docs/art/mood-board.md`. If it has yet to reach main, see [your starting palette in PR #2](https://github.com/DavidChrisnando/SimulatorGame/blob/f48728933418b9fb88d949811fe5ebfa83791297/docs/art/mood-board.md) or read it with `git show origin/partner/t-11-colours:docs/art/mood-board.md` after fetching. Reuse the work already there. Start with Krem Kapur walls, Semen flooring, Kayu Tua furniture, white bedding and a Hijau Botol throw. Try a blue plastic chair for contrast.
3. **Make a first preview.** Claude, check Blender access. Use Blender Python in a fresh file to generate editable meshes. Keep helper scripts outside Unity. Reopen existing work for review and use a new version for experiments. Keep any open artwork safe. For the first version, use `ArtSource/Rooms/Kamar_01.blend`. If you cannot run Blender, prepare a script for the partner to run in Blender's Scripting workspace and tell her which step remains unverified.
4. **Ask for one visual decision.** Show both beds at phone size. Ask which detail makes the upgrade easiest to spot. Revise the preview before making more furniture. Defer additional rooms, characters and interface work until the first comparison is clear.

### Palette for the first pass

| Detail | Use |
|---|---|
| Plaster and floor | Krem Kapur `#EBDCB5` and Semen `#BDB7AB` |
| Wood and roof tiles | Kayu Tua `#8A5E3C` and Genteng `#B5573A` |
| Chair and throw | Kursi Biru `#2F7FB8` and Hijau Botol `#3F7D5E` |
| Small accent | Kuning Papan `#F0C64A` |

### What to model

Use the [room layout and camera](../../V0_1_SPEC.md) and [art limits and export settings](../../ART_STYLE.md). The current reference is [BuildRoom in PR #1](https://github.com/DavidChrisnando/SimulatorGame/blob/5f71cffbdb192f15e1642d16b47dc95b0961ec37/Assets/_Game/Scripts/Editor/NeighbourhoodGenerator.cs). Check the latest dimensions there before integration if David changes the layout. You can start with the measurements below without switching to his branch.

| Part | How it fits |
|---|---|
| Room | A 4 × 4 m module with a 3.9 m square floor. The south-facing door is 1 m wide and 2.1 m high. Keep the approach clear. Hide the front wall and roof independently for the cutaway. |
| Bed frame | One low wooden frame on the left, 1.50 m wide × 2.10 m long × 0.35 m high. Keep the right edge clear for the seated guest. |
| Two mattresses | Use the same base-centre pivot. Old is 1.40 × 2.00 × 0.12 m, upgraded is 1.48 × 2.08 × 0.30 m (width × length × height). Show the higher edge and a neat folded cover. Check that the pillow sits on top in both versions. |
| Everyday details | A standing fan at the back right, ventilation blocks over the door and sandals on the terrace. Keep the fan separate so an AC can replace it. |
| Cleaning | Group the rumpled blanket and litter separately. Hide the group to show the clean room. Leave the door marker readable. |

## A small version of the Foreman workflow

Borrow the review process from [the walkthrough at 10m32s](https://www.youtube.com/watch?v=QaIkIWzN0Pg&t=632s), [the split of responsibilities at 13m52s](https://www.youtube.com/watch?v=QaIkIWzN0Pg&t=832s) and [the Blender work at 15m10s](https://www.youtube.com/watch?v=QaIkIWzN0Pg&t=910s). [Underglass](https://github.com/mattvideoproductions/Underglass) and [Foreman](https://github.com/mattvideoproductions/MVP-Prompts/tree/main/skills/foreman) are background reading only. Keep our Unity project, original designs and existing tools. No downloaded agent scripts or engine switch are needed.

1. **Jelly directs the look.** She decides which details feel like a modest Indonesian kos. Keep the opening affordable and lived-in. Save marble, gold trim and elaborate lighting for later upgrades.
2. **One Claude leads.** Use the available model. If Jelly already has Opus it can plan and review. Only the lead assembles the scene, writes the master Blender file and records the handoff. Start with one room, one camera and the mattress comparison.
3. **Split the work only when useful.** Run these passes in order on a small laptop. If Jelly wants helpers and her account supports them, Sonnet or another available model can prepare independent work in separate scratch files. No two workers should write to the same file or control the same Blender session. No extra subscription required for the solo approach.
   - Geometry pass — frame, mattresses, doorway and clearances. Add a small bevel where light catches the bed edge.
   - Materials pass — use simple Blender nodes or Python to try subtle wood grain, a fabric fold, slightly worn edges and different roughness. Keep the palette restrained. Bake or simplify procedural detail for mobile and verify it in Unity when available.
   - Props pass — after the bed reads well, add one local detail such as sandals, a vent or an inexpensive fan. Avoid filling the walkway.
   - Review pass — examine the actual saved previews. Check the silhouette, dirty state, upgrade, player visibility, door and label space. If you cannot see the render, say so.
4. **Iterate from pictures.** Render a rough pass, shrink it to 640 px wide and let Jelly choose the biggest problem. Change one thing and render again with the same framing. If the upgrade is hard to spot, exaggerate mattress thickness or the fold before adding texture detail. Keep the best pair. Label concept images separately from Blender and Unity output.
5. **Stop when Jelly can read all three states at gameplay distance.** A beautiful close-up is optional. Check how shadows fall in the game before judging final colour. Leave mobile performance marked pending until tested on a device.

For the asset limits and cleanup checklist, use [Prepare for Unity](higgsfield.md#compare-and-prepare-for-unity) even when every prop is made locally. If time remains, try the [optional fan comparison](higgsfield.md).

## What to show David

- Save three matching landscape pictures in `docs/art/kamar-01/` named `01-starter.png`, `02-dirty.png` and `03-upgraded.png`. Keep the same light and camera, looking down about 38° from 11 m. Compare at 640 pixels wide. Can you identify the dirty room and the upgrade without captions?
- In `docs/art/kamar-01/notes.md`, list each asset, dimensions, triangles, materials and preview source. Label Blender renders and Unity screenshots separately. Record what is still untested.
- Keep the frame, both mattresses, fan and mess separate. Use names like `Furniture_BedFrame_01`, `Furniture_Mattress_Old` and `Furniture_Mattress_New`. Tell David which pieces correspond to `oldMattress`, `newMattress`, `fan` and `mess` in [RoomView](https://github.com/DavidChrisnando/SimulatorGame/blob/5f71cffbdb192f15e1642d16b47dc95b0961ec37/Assets/_Game/Scripts/Gameplay/RoomView.cs). David handles the generator, colliders, seating and game logic.

## Unity check and handoff

If `Assets/_Game` is absent on main, keep the Blender source and previews ready and report that Unity testing is pending. Do not create a competing game folder. Once David confirms the shared art folders are available on the art checkout, export the separate FBXs under `Assets/_Game/Art/Furniture/` or `Assets/_Game/Art/Props/`. Use only `Assets/_Game/Scenes/ArtTest.unity` for testing, preserving any existing test work. Check the 1 m cube, both mattress swaps, materials, cutaway, Console and save/reopen. Include Unity's matching `.meta` files.

Leave the live Neighbourhood, HotelMain, generator, shared prefabs, scripts and global settings to David. Follow the [project rules](../../PROJECT_RULES.md) for assets and Git. Ask before pushing, then open a pull request for David. Report the previews, checks and any missing integration step. Save the last decision and the next small action in [notes.md](notes.md) before you leave.

## After this afternoon

Keep the same camera to compare changes. Reuse the winning bed and palette on a second room only after David reviews the first one. Then consider the fan or AC, bathroom, reception, kedai, owner’s clothes and silhouette, neighbourhood details and small room icons. Use the [partner list](../../PARTNER_TASKS.md#how-to-work) for the separate colour, dialogue, phone and character tasks. Leave layout expansion, corridor decisions, code, gameplay balance, Android integration and performance testing to David. Collect suggestions in the handoff.
