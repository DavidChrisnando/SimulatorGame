# Partner's tasks

Instructions for the tasks under "Partner" in [TASKS.md](TASKS.md), written so that you and your Claude can start from here. You choose the look and the words. Claude helps with ideas, files and technical steps.

## ART-01 Kamar 1 in Blender

**Jelly (@jellyjiwi), [open your afternoon folder](art/kamar-01/README.md).** The first playtest, Blender steps, optional Foreman and Higgsfield trials, and [progress notes](art/kamar-01/notes.md) are together there. Open the updated `partner/art-01-kamar-1` checkout in Claude Code and say **Hi**. Keep Scene Fusion off.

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

## Next steps
David approved this list on 24 December 2026. **Start with T-30** and go down in order.

**For your Claude, before starting a step:**
1. Run `git fetch origin` and look at the open pull requests and the `partner/` branches. A step with an open pull request is finished, so take the next one. A branch without a pull request is unfinished work, so continue there.
2. Make a new branch from the latest `main` with the name given in the step. T-31 and T-33 say when to start from another branch.
3. Save the work on that branch, ask before uploading it, and open one pull request for the step.
4. Don't edit [TASKS.md](TASKS.md) on the branch, so the pull requests don't conflict.

**Rules for every model**
- 1 unit is 1 metre, at real size. Apply all transforms, so the scale is 1.
- The pivot is at the base centre, unless the step says otherwise. Furniture and people face the front view (Numpad 1).
- Keep the limits in [ART_STYLE.md](ART_STYLE.md): 500 triangles for a small prop, 1,500 for furniture, 5,000 for a person.
- Upload the `.blend` file and a picture. Git LFS stores both by itself. Leave out the `.fbx` for now, because `Assets/_Game` isn't on `main` yet. David's side exports it.
- List every object in the pull request with its size, triangles and materials. Say "not tested in Unity" until someone has seen it there.

**Not yet:** walking animation, the other guests, karaoke, the pool and other facilities. They depend on how the characters and the land turn out.

### T-30 The modern room
**Goal:** something exciting for players to earn. Turn your own picture into models: [idea-modern-room.svg](https://github.com/DavidChrisnando/SimulatorGame/blob/partner/art-01-kamar-1/docs/art/kamar-01/idea-modern-room.svg) from pull request 6.

**Branch:** `partner/t-30-modern-room`. **Save as** `ArtSource/Rooms/Kamar_Modern_01.blend`, with the picture and a short `notes.md` in `docs/art/modern-room/`.

1. Keep the size and places of the simple Kamar 1: walls 3.9 x 3.9 m on the outside and 2.5 m high, with the door in the same place. The sizes of the simple furniture are in [its notes](https://github.com/DavidChrisnando/SimulatorGame/blob/partner/art-01-kamar-1/docs/art/kamar-01/notes.md#room-review). The script `ArtSource/Rooms/kamar_01.py` on `partner/art-01-kamar-1` has the exact positions. Read it there and leave that branch unchanged.
2. Make every piece **a separate object**, so the game can sell and show them one by one:

| Piece | Object name |
|---|---|
| White walls, wooden floor | `Room_Walls_Modern`, `Room_Floor_Modern` |
| Slatted wall panel behind the bed | `Room_WallPanel_Modern` |
| Low bed with the green headboard | `Furniture_Bed_Modern` |
| Its mattress, pillows and blanket | `Furniture_Bedding_Modern` |
| Bedside table, and the lamp on it | `Furniture_Bedside_Modern`, `Prop_Lamp_Modern` |
| Window, and its curtains | `Room_Window_Modern`, `Prop_Curtains_Modern` |
| Rug, and plant | `Prop_Rug_Modern`, `Prop_Plant_Modern` |
| **Armchair** | `Furniture_Armchair_01` |
| **Air purifier** | `Prop_Purifier_01` |

3. **Ask her first:** the picture has a tall white device beside the armchair, without a name. Is that the purifier? If not, ask what it is and what the purifier should look like.
4. The armchair and purifier must also look right on their own in the simple room, because players may get them earlier. Keep each at most 0.85 m wide and as shallow as still looks good.
5. The light behind the headboard and in the lamp can be a bright colour. Don't add real lights to the models.

**The plan for the game,** which David can still change: the armchair comes with the first star, and the purifier and the modern room with the second.

**Finished when** every piece is its own object within the limits, and one picture shows the whole room from the same camera as the pictures of Kamar 1.

### T-31 Pak RT, Bu Sri and Sari
**Goal:** the three neighbours players meet most, light enough for a phone. They look like your [drawings](https://github.com/DavidChrisnando/SimulatorGame/blob/partner/t-15-screens/docs/ui/characters.svg) from pull request 7, with simpler shapes.

**Branch:** `partner/t-31-neighbours`. If pull request 9 isn't merged, start from `partner/t-19-first-guest`, because it has the tools that built the owners and Mas Bagus. Say so in the pull request. **Save as** `Character_PakRT_01.blend`, `Character_BuSri_01.blend` and `Character_Sari_01.blend` in `ArtSource/Characters/`, with a picture in `docs/art/`.

- **Mas Bagus in pull request 9 is the example.** Each person has at most 5,000 triangles, one material and one 512 px picture with their colours.
- Feet at the origin, face to the front view, arms slightly away from the body. No bones yet.
- Keep feet, knees, elbows and hands built like the owners', so everyone can share animations later.
- Keep what makes each one easy to recognise from behind and above, such as Sari's pink headscarf.

**Finished when** all three are within the limits and you still recognise them at the size of a thumbnail.

### T-32 The spring bed
**Goal:** players see at once that the bed got better. The simple upgraded mattress and the modern room already have green, so this one gets **another colour**.

**Branch:** `partner/t-32-spring-bed`. **Save as** `ArtSource/Furniture/Furniture_SpringBed_01.blend`, with a picture in `docs/art/`.

- It stands on the bed frame of Kamar 1, which is 1.50 x 2.10 m and 0.35 m high. The mattress is at most 1.50 x 2.10 m, and everything together, with the headboard, at most 1.60 x 2.20 m.
- The pivot is the middle of the mattress's underside, so it sits on the frame.
- Mattress, pillows, blanket and headboard, at most 1,500 triangles and 2 materials together.
- You choose the colour. Avoid red with gold, which the game uses for the more expensive Kasur VIP.

**Finished when** a picture shows the old mattress, the thick mattress and the spring bed side by side, and the best one is clear without reading a label.

### T-33 Dimas and Pak Joko
**Goal:** the two people the player can hire. They have no design yet, so sketch them first and choose the one you like.

- **Dimas** is the receptionist. He greets guests and brings towels.
- **Pak Joko** is the technician. He repairs fans, ACs and the water pump.

**Branch:** `partner/t-33-staff`, started in the same way as T-31. **Save as** `Character_Dimas_01.blend` and `Character_PakJoko_01.blend` in `ArtSource/Characters/`, with a picture in `docs/art/`.

Follow the rules of T-31. Their job should be clear from behind and above, for example from a uniform or a tool belt.

**Finished when** both are within the limits and nobody mistakes them for a guest.

### T-34 The phone
**Goal:** a drawing of the player's phone in the game (**HP**) that David's side can build.

**Branch:** `partner/t-34-phone`. **Save in** `docs/ui/phone/`.

1. **Home screen,** with nine apps: Uang, Ulasan, Terlewat, Saran, Usaha, Tim, Kamar, Belanja and Bank.
2. **One app page** of your choice, for example **Tim**, where the player hires people.
3. **Icons as separate files,** one PNG for each app, 256 x 256 pixels with a transparent background. Every icon needs its own shape, not only its own colour.
4. **Notes** in `notes.md`: the exact Indonesian words, the colours, and the name and licence of each font. Choose fonts that are free to use in a game that is sold, and record them in [ASSETS.md](ASSETS.md).

**Style:** David chose your screens from pull request 7 with the colours from pull request 2. They go into the game step by step.

**Finished when** both drawings, all nine icons and the notes are there.

---

**Everything below is older.** T-11, T-12, T-15, T-16 and T-19 are finished on your side, in pull requests 2, 3, 7, 8 and 9. The instructions stay here for reference.

## What changed on 22 December
David chose the starting point: **a small plot and one simple room**, seen from behind and above a character the player controls. The big, modern hotel is where the game goes later, not where it starts. What still applies:

- **Colours (pull request 2):** the palette, interface colours and photos stay, as the look of the later hotel. Coral for things the player can touch is right from the start. It needs a small addition, below.
- **Dialogue (pull request 3):** about 25 of the 33 lines work now. The others mention a new, fancy or unfinished hotel. Keep them, marked for later.

**Both updates are finished** on pull requests 2 and 3, and wait for David to merge them. David has chosen to use the screens from pull request 7 with the colours from pull request 2, step by step.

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
| `rt_intro` | Pak RT offers the plot beside the warung | 1 short line. The player only buys or waits |
| `guest_question` | An ordinary guest asks for a room | 5 different lines, no player answers |
| `guest_bargain` | A guest asks for a lower price | 3 versions |
| `bargain_discount`, `bargain_keep` | The player's two answers, no jokes (David, 23 December) | 3 versions each |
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
4. `buy.png`: the offer for the plot, with price, size and what fits on it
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
