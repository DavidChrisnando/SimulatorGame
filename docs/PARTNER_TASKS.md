# Partner's tasks

Instructions for the tasks under "Partner" in [TASKS.md](TASKS.md), written so that you and your Claude can start from here. You choose the look and the words. Claude helps with ideas, files and technical steps.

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

---

## T-20 Icons for the breakfast mini-game
**Goal:** the player recognises the food and drinks at a glance. At the moment they are words on green blocks.

**Make** 8 pictures: nasi kuning, lontong, bubur, gorengan, teh, kopi, susu and jahe hangat.
1. Draw them, or make them with Claude, in one style that fits the colours from T-11. No photos, and nothing copied from another game.
2. Save each as a PNG of 256 × 256 pixels with a transparent background in `Assets/_Game/Art/UI/`, such as `Icon_Food_Lontong_01.png` or `Icon_Drink_Teh_01.png`.
3. Look at each one at the size of a thumbnail (about 1 cm). Tea, coffee and ginger must be easy to tell apart without their colour, for example by the glass, cup or steam.
4. Record anything you didn't make yourself in [ASSETS.md](ASSETS.md).

Commit the `.meta` files too. David's Claude puts the icons in the game, and the words stay beside them.

**Finished when** all 8 exist and someone who hasn't seen them names each one correctly.

---

## T-21 Sari the cleaner
**Goal:** the player recognises Sari from far away. At the moment she is a guest in other colours.

**Make** `Character_Sari_01`, the same way as the owner in T-16 and with the same size limits.
1. Choose her look: clothes, hair or headscarf, and age. She is a neighbour who works in the morning and early afternoon, friendly and practical.
2. Give her a clear shape from above and behind, because the camera sees her from there. Her colours must differ from the owner and the guests.
3. The broom and the bucket stand against the fence. Make them as separate models if you have time.
4. Read all lines that start with `sari.` in `Assets/_Game/Data/Texts.txt` and send David better words where they sound stiff. The longest ones just fit, so keep them about the same length. Her name is your choice too.

**Finished when** she passes the checks in ART_STYLE.md and David has seen a screenshot.
