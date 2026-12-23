# Partner's tasks

Instructions for the tasks under "Partner" in [TASKS.md](TASKS.md), written so that you and your Claude can start from here. You choose the look and the words. Claude helps with ideas, files and technical steps.

## ART-01 Kamar 1 in Blender

**Your next graphics task** is one room, seen from the terrace. You decide how it looks. Ask Claude to do the modelling, exporting and checks while David works on story and game mechanics. Start with a bed the player will be excited to upgrade.

**Say to Claude Code** “I'm David's partner. Start ART-01. Show me the two mattresses in the same room from the gameplay camera.”

### First session

1. **Protect work in progress.** Follow [the project startup steps](../CLAUDE.md). Check the current branch and any unfinished partner work first. Keep existing palette and dialogue changes on their own branches. For this task use `partner/art-01-kamar-1` from updated main. Work in Blender independently of Scene Fusion.
2. **Use your existing colours.** Read `docs/art/mood-board.md`. If it has yet to reach main, see [your starting palette in PR #2](https://github.com/DavidChrisnando/SimulatorGame/blob/f48728933418b9fb88d949811fe5ebfa83791297/docs/art/mood-board.md) or read it with `git show origin/partner/t-11-colours:docs/art/mood-board.md` after fetching. Reuse the work already there. Start with Krem Kapur walls, Semen flooring, Kayu Tua furniture, white bedding and a Hijau Botol throw. Try a blue plastic chair for contrast.
3. **Make a first preview.** Claude, check Blender access. Use a new Blender file and generate editable meshes with Blender Python. Keep any open artwork safe. Save the source as `ArtSource/Rooms/Kamar_01.blend`. If you cannot run Blender, prepare a script for the partner to run in Blender's Scripting workspace and tell her which step remains unverified.
4. **Ask for one visual decision.** Show both beds at phone size. Ask which detail makes the upgrade easiest to spot. Revise the preview before making more furniture. Defer additional rooms, characters and interface work until the first comparison is clear.

### What to model

Use the [room layout and camera](V0_1_SPEC.md) and [art limits and export settings](ART_STYLE.md). The current reference is [BuildRoom in PR #1](https://github.com/DavidChrisnando/SimulatorGame/blob/d0d67802c079b6c2a26b5ddfae19c9d85d33f3f5/Assets/_Game/Scripts/Editor/NeighbourhoodGenerator.cs). Check the latest dimensions there before integration if David changes the layout. You can start with the measurements below without switching to his branch.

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
- Keep the frame, both mattresses, fan and mess separate. Use names like `Furniture_BedFrame_01`, `Furniture_Mattress_Old` and `Furniture_Mattress_New`. Tell David which pieces correspond to `oldMattress`, `newMattress`, `fan` and `mess` in [RoomView](https://github.com/DavidChrisnando/SimulatorGame/blob/d0d67802c079b6c2a26b5ddfae19c9d85d33f3f5/Assets/_Game/Scripts/Gameplay/RoomView.cs). David handles the generator, colliders, seating and game logic.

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
