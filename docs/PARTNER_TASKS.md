# Partner's tasks

Instructions for the tasks under "Partner" in [TASKS.md](TASKS.md), written so that you and your Claude can start from here. You choose the look and the words. Claude helps with ideas, files and technical steps.

## ART-01 Kamar 1 in Blender

**Jelly (@jellyjiwi), start here.** Open the `partner/art-01-kamar-1` checkout in Claude Code. A simple “Hi” starts the usual project routine. If Claude asks who you are, choose David’s partner. The steps are all here. Keep Scene Fusion off. David’s laptop can be offline.

**Claude Code, when helping Jelly with ART-01**, work through the checklist below in order, one step at a time. Start with the independent playtest, then the two beds. Offer the [Higgsfield trial](#optional-higgsfield-trial) when the beds are readable at phone size. Check actual access before promising to control Unity or Blender. Handle setup you can do locally, explain any manual steps in plain English and let Jelly choose the look. Save progress in `docs/art/kamar-01/notes.md` so she can pick up where she left off. If something is unavailable, continue with the next independent step.

### First afternoon

| Time to allow | What to do | What to keep |
|---|---|---|
| 15–30 min plus installs | Prepare the separate playtest copy below | Verified game version and save backup if needed |
| 30–40 min | Play without coaching for the first 10 minutes | Favourite moment, three problems and one upgrade you wanted |
| 60–120 min | Make one wooden bed and two swappable mattresses | Matching starter and upgraded views, plus the messy room if time permits |
| Optional | Compare one Blender prop with a Higgsfield version | A side-by-side image, credit cost and cleanup time |
| 10 min | Write the handoff | What worked, what needs testing and your preferred version |

### Play the eight-room build safely

1. Keep the art checkout separate from gameplay. Check `git status`, `git worktree list` and `git fetch origin` first. Preserve all existing work. Read the [playtest guide](https://github.com/DavidChrisnando/SimulatorGame/blob/5f71cffbdb192f15e1642d16b47dc95b0961ec37/docs/PLAYTEST.md) for the reviewed build. This session uses the tested game at `5a514d5` with scene `7f6efd7`, included in the documentation snapshot below. Newer changes on PR #1 may still need verification.
2. Reuse an existing matching playtest copy, or create a detached copy in an **unused** sibling folder from the repo root. Use a different name if the folder already exists.

   ```sh
   git worktree add --detach ../HotelJuragan-Playtest 5f71cffbdb192f15e1642d16b47dc95b0961ec37
   ```

3. In Unity Hub add that folder from disk with **Unity 6000.3.31f1**. In the Project window open **Assets → _Game → Scenes → Neighbourhood**. This is the playable scene for ART-01. Leave HotelMain, the scene generator, packages and settings alone. Keep your art checkout open in Claude Code.
4. **Before Main Baru**, check where this build saves progress and back up any existing local save outside Git. Two folders can share one save. If the save is uncertain, use Lanjutkan or start Blender. Keep saves private.
5. Press Play. Let Jelly explore for 10 minutes without clues. Then try serving a guest, cleaning, buying an upgrade and opening HP. This build may still sell you the starting plot. David wants future players to start with family land. Record the version you actually saw.
6. If four- or eight-room test saves are available, stop Play and protect the current run before loading one. Check stairs, camera obstruction, overlapping labels, finding an urgent room and the restaurant. Otherwise use screenshots for a separate visual review or skip ahead to art. There is no need to play for hours.
7. For each issue record what you expected, what happened, the in-game day, how to repeat it and a cropped screenshot if useful. Flag stiff Indonesian wording. Distinguish first-hand play from screenshot feedback. Leave gameplay fixes to David.

**Controls when needed** — WASD or arrows to walk, E to interact, H for HP, Esc to go back, right-drag to turn, scroll to zoom and click dialogue answers.

### First Blender session

1. **Protect work in progress.** Follow [the project startup steps](../CLAUDE.md). Use the prepared `partner/art-01-kamar-1` branch. Keep palette and dialogue changes on their own branches. If you opened these notes from PR #5, use the partner branch for artwork. Keep any unfinished work in its original folder.
2. **Use your existing colours.** Read `docs/art/mood-board.md`. If it has yet to reach main, see [your starting palette in PR #2](https://github.com/DavidChrisnando/SimulatorGame/blob/f48728933418b9fb88d949811fe5ebfa83791297/docs/art/mood-board.md) or read it with `git show origin/partner/t-11-colours:docs/art/mood-board.md` after fetching. Reuse the work already there. Start with Krem Kapur walls, Semen flooring, Kayu Tua furniture, white bedding and a Hijau Botol throw. Try a blue plastic chair for contrast.
3. **Make a first preview.** Claude, check Blender access. Use a new Blender file and generate editable meshes with Blender Python. Keep any open artwork safe. Save the source as `ArtSource/Rooms/Kamar_01.blend`. If you cannot run Blender, prepare a script for the partner to run in Blender's Scripting workspace and tell her which step remains unverified.
4. **Ask for one visual decision.** Show both beds at phone size. Ask which detail makes the upgrade easiest to spot. Revise the preview before making more furniture. Defer additional rooms, characters and interface work until the first comparison is clear.

### What to model

Use the [room layout and camera](V0_1_SPEC.md) and [art limits and export settings](ART_STYLE.md). The current reference is [BuildRoom in PR #1](https://github.com/DavidChrisnando/SimulatorGame/blob/5f71cffbdb192f15e1642d16b47dc95b0961ec37/Assets/_Game/Scripts/Editor/NeighbourhoodGenerator.cs). Check the latest dimensions there before integration if David changes the layout. You can start with the measurements below without switching to his branch.

| Part | How it fits |
|---|---|
| Room | A 4 × 4 m module with a 3.9 m square floor. The south-facing door is 1 m wide and 2.1 m high. Keep the approach clear. Hide the front wall and roof independently for the cutaway. |
| Bed frame | One low wooden frame on the left, 1.50 m wide × 2.10 m long × 0.35 m high. Keep the right edge clear for the seated guest. |
| Two mattresses | Use the same base-centre pivot. Old is 1.40 × 2.00 × 0.12 m, upgraded is 1.48 × 2.08 × 0.30 m (width × length × height). Show the higher edge and a neat folded cover. Check that the pillow sits on top in both versions. |
| Everyday details | A standing fan at the back right, ventilation blocks over the door and sandals on the terrace. Keep the fan separate so an AC can replace it. |
| Cleaning | Group the rumpled blanket and litter separately. Hide the group to show the clean room. Leave the door marker readable. |

### What to show David

- Save three matching landscape pictures in `docs/art/kamar-01/` named `01-starter.png`, `02-dirty.png` and `03-upgraded.png`. Keep the same light and camera, looking down about 38° from 11 m. Compare at 640 pixels wide. Can you identify the dirty room and the upgrade without captions?
- In `docs/art/kamar-01/notes.md`, list each asset, dimensions, triangles, materials and preview source. Label Blender renders and Unity screenshots separately. Record what is still untested.
- Keep the frame, both mattresses, fan and mess separate. Use names like `Furniture_BedFrame_01`, `Furniture_Mattress_Old` and `Furniture_Mattress_New`. Tell David which pieces correspond to `oldMattress`, `newMattress`, `fan` and `mess` in [RoomView](https://github.com/DavidChrisnando/SimulatorGame/blob/5f71cffbdb192f15e1642d16b47dc95b0961ec37/Assets/_Game/Scripts/Gameplay/RoomView.cs). David handles the generator, colliders, seating and game logic.

### Optional Higgsfield trial

**Start with the standing fan.** The test is whether a generated prop saves time after cleanup and looks right next to the wooden bed. Jelly can complete the full room in Blender without a Higgsfield account. Skip any generation that needs unapproved credits, purchases or a subscription. No separate Meshy or Tripo purchase is needed for this comparison.

| What you need | Suggested workflow |
|---|---|
| Original reference picture | Sketch it, use a reference you own or generate a concept in ChatGPT. Show one item in a clear three-quarter view on white. |
| Exact dimensions, swaps and snapping | Claude and Blender for beds, mattresses, doors, walls, floors and reusable building sections. Try either method for wardrobes. |
| Distinctive shapes | Test Higgsfield on the fan, chair and plant. Later candidates include toilets, reception furniture, signs without text, decorations, Indonesian food, motorbikes and cars. |
| People later | Test a single original character in Blender. Rigging and animation can be tried separately after scale and appearance are approved. |
| Final asset | Blender for editing, pivots, colours, low-poly cleanup and FBX export. Unity for in-game checks. GitHub for sharing reviewed work. |

#### Connect Blender if Jelly wants to try it

1. Save open artwork first. Check Blender version. The [official Higgsfield add-on](https://higgsfield.ai/plugins/blender) lists Blender 5.1 or newer. If incompatible, continue in Blender without the add-on.
2. Download the ZIP from that page, leave it zipped and drag it onto Blender. Enable it and sign in yourself. Open a fresh test file. Generation uses the cloud, so start with the text below and keep private project files and screenshots local.
3. **Optional Claude connection.** The Higgsfield Bridge connects to the open Blender scene. If compatible and Jelly wants it, check existing connectors first. For Claude Code, run this once in the art project folder, then use `/mcp` to sign in if prompted. Keep credentials and configuration out of the repository.

   ```sh
   claude mcp add --transport http --scope local higgsfield-bridge https://bridge.higgsfield.ai/mcp
   ```

   For clients with a connector menu use **Higgsfield Bridge** and `https://bridge.higgsfield.ai/mcp`. See the [Claude Code MCP guide](https://code.claude.com/docs/en/mcp). Test by reading the active scene or placing a plain local cube in an empty file. Verify it in Blender. If the bridge is unavailable, Jelly can use the add-on directly and Claude can prepare local Blender Python for cleanup.
4. Choose **3D Model** in the floating toolbar, then Meshy 5 if available. Use a prompt or one authorised object reference. Check the credit quote on Generate, choose one variant and confirm the cost is approved before spending. Insert the resulting editable mesh from the Asset tab. Check that it has geometry from the back as well as the front.
5. Use the fan first. Compare with a simple local Blender version before deciding whether the chair and plant merit more credits. If the fan is expensive or messy, stop the trial and use Blender.

#### Ready-to-use prop prompts

Use this style line with each item. Generate each as a separate object.

> Original stylised low-poly object for a casual Indonesian hotel game, clear silhouette seen from above, matte flat colours, softly bevelled edges, simple solid geometry for mobile, one isolated centred object, real-world proportions, no room, ground plane, shadows baked into the object, logos or lettering.

**Standing fan** · `Prop_Fan_01`

> Affordable Indonesian kos standing electric fan. Faded turquoise plastic housing, three broad blue blades, simplified round grille with a few thick spokes, adjustable white pole and a stable circular base. Keep the grille readable at small size. Avoid fine wire mesh.

**Plastic chair** · `Furniture_Chair_Plastic_01`

> Stackable blue moulded plastic chair from a small Central Javanese warung. Slightly curved slotted back, four sturdy tapered legs, shallow seat and a broad rounded rim. One solid blue colour, no cushion.

**Potted plant** · `Prop_Plant_01`

> Small tropical broad-leaf plant for a kampung guesthouse terrace. Six to eight chunky green leaves at different angles in a tapered terracotta pot with a rolled rim. Solid leaf shapes, no transparent cards or individual soil grains.

#### Compare and prepare for Unity

- [ ] Inspect all sides and the underside. Keep the source editable. On a copy, remove floating geometry, fix visible holes and reversed faces, simplify dense areas, and check the silhouette again. Replace excess materials with the room palette.
- [ ] Check the [mobile art budgets and FBX settings](ART_STYLE.md). Aim for 500 triangles per small prop, 1,500 per furniture item and 5,000 per character. Use one material where possible, two at most, and 512 px textures by default or a 1024 px shared sheet. Verify counts after triangulation. If a generated mesh is hard to simplify, rebuild the silhouette with primitives.
- [ ] Match the model to the room. Use metres, a base-centre pivot, applied transforms and a separate object for the fan so AC can replace it. Check against the bed from the gameplay angle. Store editable sources in `ArtSource/`, with no Blender source files under `Assets/`.
- [ ] For each candidate, record the method, model name, prompt or reference source, credits, minutes of cleanup, triangles, materials and appearance at 640 px. Which method made the better asset per minute? Record third-party sources and commercial-use terms for David to check under the [project rules](PROJECT_RULES.md) before inclusion. Leave uncertain assets out of the game.
- [ ] Follow the Unity conditions below. Label any untested result clearly. Report whether the trial was run, skipped or blocked.

### Unity check and handoff

If `Assets/_Game` is absent on main, keep the Blender source and previews ready and report that Unity testing is pending. Do not create a competing game folder. Once it is available, export the separate FBXs under `Assets/_Game/Art/Furniture/` or `Assets/_Game/Art/Props/`. Use only `Assets/_Game/Scenes/ArtTest.unity` for testing, preserving any existing test work. Check the 1 m cube, both mattress swaps, materials, cutaway, Console and save/reopen. Include Unity's matching `.meta` files.

Leave the live Neighbourhood, HotelMain, generator, shared prefabs, scripts and global settings to David. Follow the [project rules](PROJECT_RULES.md) for assets and Git. Ask before pushing, then open a pull request for David. Report the previews, checks and any missing integration step. After this task, resume the existing partner list.

---

## How to work
1. Open the project folder in Claude Code and say **"I'm David's partner, what's next?"** Claude gets the latest version, tells you what changed and starts your next task. After the first time, "what's next?" is enough.
2. Claude saves your work on your own branch, such as `partner/t-11-colours`, and asks before uploading it.
3. When a task is finished, Claude opens a pull request. That is a request to add your work to the shared version. David checks it and merges it.

**Your folders**
| Folder | For |
|---|---|
| `docs/art/` | Colours, mood board, character sketches |
| `docs/dialogue/` | Indonesian text |
| `docs/ui/` | Screen sketches |
| `ArtSource/` | Blender files |
| `Assets/_Game/Art/` | Finished models for Unity |
| `Assets/_Game/Scenes/ArtTest.unity` | Your own scene for looking at models |

Leave scripts, the `HotelMain` scene, `Packages` and `ProjectSettings` alone. If a task seems to need them, tell David.

---

## What changed on 22 December
David chose the starting point: **a small plot and one simple room**, seen from behind and above a character the player controls. The big, modern hotel is where the game goes later, not where it starts. What still applies:

- **Colours (pull request 2):** the palette, interface colours and photos stay, as the look of the later hotel. Coral for things the player can touch is right from the start. It needs a small addition, below.
- **Dialogue (pull request 3):** about 25 of the 33 lines work now. The others mention a new, fancy or unfinished hotel. Keep them, marked for later.

Do these small updates on the same two branches, before T-15.

---

## T-11 Colours and mood board, update
In `docs/art/mood-board.md`:
1. Change the description to: starts as one simple room in a kampung, and grows into the modern hotel.
2. Add a **starting palette** of 5 or 6 colours for the first room: faded wall paint, old wood, cement floor, genteng roof, plastic chair, handmade sign.
3. Add 3 to 5 photo links: a cheap penginapan or kos from the street, a kampung street with a gapura, a warung, and a kamar mandi with gayung.
4. In `docs/TASKS.md`, change your T-11 row back to "one simple room that grows into a modern hotel".

**Finished when** the starting palette is clear enough to colour a bed, a wall and a character without asking, and David has seen it.

---

## T-12 First dialogue, update
In `docs/dialogue/prototype.md`:
1. Mark the lines that need a new, fancy or unfinished hotel with "later" in a new column. Write a replacement for each, so every situation has 3 lines that fit one simple room.
2. The first guest is served by the owner, not by hired staff. Change the speaker "Receptionist" to "Owner". Keep the IDs.
3. Let some guests say "Mas", "Mbak", "Pak" or "Bu" to each other or about others. Guests call the player "Kak".
4. Add these new situations:

| ID | Situation | Lines |
|---|---|---|
| `rt_intro` | Pak RT offers the plot beside the warung, with a down payment and instalments (cicilan) | 1 short conversation with 3 player answers |
| `guest_question` | The first guest asks something simple | 1 question with 3 player answers |
| `guest_bargain` | A guest asks for a lower price | 3 versions |
| `bargain_discount`, `bargain_keep`, `bargain_joke` | The player's three answers | 3 versions each |
| `bargain_stay`, `bargain_leave` | The guest accepts, or goes elsewhere | 3 versions each |

David's own examples are in sections 5 and 11 of [DIRECTION.md](DIRECTION.md). Lines have at most 60 characters. Humour is described in [GAME_DESIGN.md](GAME_DESIGN.md). Write `{price}` where a price goes.

**Finished when** every situation is filled, you have read the lines aloud, and David has checked them.

---

## T-15 Phone screen sketches
**Goal:** show where things go on the screen. Rough is fine: paper photos, Canva, Figma or a picture made with Claude.

**Make in `docs/ui/`,** for a phone held sideways, 2400 × 1080 pixels:
1. `play.png`: walking around, with everything in the "Screen" table of [V0_1_SPEC.md](V0_1_SPEC.md)
2. `guest.png`: a guest talks and the player picks from three answers, then a room
3. `room.png`: the small panel at a dirty room's door, with Bersihkan and Ganti Kasur
4. `buy.png`: the offer for the plot, with price, down payment (uang muka), instalments (cicilan), size and what fits on it
5. `notes.md`: the exact Indonesian words on each button

**Rules**
- Make it our own. Don't follow the look or arrangement of the reference game's screen, such as its row of orange buttons along the top.
- Buttons are big and near the thumbs. Panels cover at most a third of the screen.
- Every state has an icon as well as a colour, because some players can't tell the colours apart.
- David decides which information is shown. You decide how it looks.

**Finished when** all four screens exist and David agrees that nothing is missing.

---

## T-16 The hotel owner in Blender
**Goal:** the character the player controls, working in Unity. This tests the whole route, so make only this one until it works. If you have already started a guest, finish that one first instead.

**Model**
1. Sketch or describe the owner first in `docs/art/owner.md`: age, clothes, one detail that makes them easy to recognise **from behind and above**, because that is how players see them. Avoid a black cap with a red shirt, which is the reference game's character.
2. Build it in Blender to the limits and rules in [ART_STYLE.md](ART_STYLE.md). It is about 1.65 m tall, stands with its feet at the origin and faces the front view (Numpad 1).
3. Pose the arms slightly away from the body, so it can be animated later. Don't add bones or animation yet.
4. Use at most 2 materials with plain colours from T-11.
5. Save as `ArtSource/Characters/Character_Owner_01.blend`.

If Claude can't control Blender directly, ask it for a Python script. Paste that into Blender's **Scripting** tab and press Run.

**Export:** follow "Blender to Unity" in ART_STYLE.md. Save to `Assets/_Game/Art/Characters/Character_Owner_01.fbx`.

**Test in Unity:** pull `main` first. If it has no `Assets/_Game` folder yet, finish the Blender part and wait for the prototype to be merged. This avoids both of you creating the same folder.
1. Create the scene `Assets/_Game/Scenes/ArtTest.unity`. Add a default cube, which is exactly 1 m tall.
2. Drag the character in beside the cube and go through the checks in ART_STYLE.md.
3. Commit the `.blend`, the `.fbx`, the scene **and the `.meta` files** that Unity made for them and for any new folders.

**Finished when** every check passes and David has seen a screenshot. Write down anything that needed a different setting, so the next models start right.

**Next,** after that works: the first guest (T-19), made the same way as `Character_Guest_01`.
