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

## T-11 Colours and mood board
**Goal:** decide how the rundown penginapan looks at the start of the game.

**Make `docs/art/mood-board.md` with:**
1. Links to 10 to 15 reference photos: front of a cheap penginapan, reception, bedroom, kamar mandi with gayung, signs, street and warung. Add one line for each on what to use from it. Link to photos from the internet instead of saving them here, because they belong to someone else. Your own photos are fine to add.
2. Three words for the mood, such as "faded, warm, funny".
3. A palette of 8 to 10 colours as hex codes, such as `#C9A66B`, each with its use: walls, floor, wood, metal, fabric, plants, accent, sign.
4. Three interface colours: background, text, and one for buttons.
5. One line on how the colours change when the hotel improves.

**Tip:** Claude can turn the palette into a picture. Save it as `docs/art/palette.png`.

**Finished when** the palette is clear enough to colour a bed, a wall and a guest without asking, and David has seen it.

---

## T-12 First dialogue
**Goal:** natural, funny Bahasa Indonesia for the first guest, from arrival to review.

**Make `docs/dialogue/prototype.md`** with one table per situation:

| ID | Speaker | Text | Meaning in English |
|---|---|---|---|
| guest_greeting_01 | Guest | Permisi, masih ada kamar kosong? | Excuse me, any rooms free? |

**Situations, with 3 versions of each line:**
1. `guest_greeting`: arrives at reception
2. `reception_greeting`: receptionist welcomes them
3. `guest_booking`: asks for one night
4. `reception_price`: receptionist says the price
5. `reception_accept` and `guest_accept`: gets the room
6. `reception_reject` and `guest_reject`: no room, or the player refuses
7. `guest_checkout`: leaves
8. `review_good` and `review_bad`: short written review

**Rules**
- Up to 60 characters per line, so it fits on a phone. Reviews can have 100.
- Write as people really talk. The humour is warm, as described in [GAME_DESIGN.md](GAME_DESIGN.md).
- Write `{price}` where a price goes. The game fills it in.
- Keep the IDs. The game will use them to find the text.

**Finished when** all situations have 3 versions, you have read them aloud, and David has checked that they fit the events.

---

## T-15 Phone screen sketches
**Goal:** show where things go on the screen. Rough is fine: paper photos, Canva, Figma or a picture made with Claude.

**Make in `docs/ui/`:**
1. `money.png`: normal play, with the money display, the joystick on the left and the interact button on the right
2. `booking.png`: a guest asks for a room, with the guest's request, the price, and accept and reject buttons
3. `cleaning.png`: a dirty room, showing what to clean and how much is done
4. `notes.md`: one or two lines about each screen, and the exact Indonesian words on each button

**Rules**
- Draw for a phone held sideways, 2400 × 1080 pixels. This direction is a proposal until David confirms it.
- Keep buttons big and near the thumbs. The middle stays clear, because the player looks through it.
- Use the colours from T-11.
- David decides which information is shown. You decide how it looks.

**Finished when** all three screens exist and David agrees that nothing is missing.

---

## T-16 First guest model
**Goal:** one simple guest that works in Unity. This tests the whole route, so make only this one until it works.

**Model**
1. Sketch or describe the guest first in `docs/art/guest-01.md`: age, clothes, one funny detail.
2. Build it in Blender to the limits and rules in [ART_STYLE.md](ART_STYLE.md). It is about 1.65 m tall, stands with its feet at the origin and faces the front view (Numpad 1).
3. Pose the arms slightly away from the body, so it can be animated later. Don't add bones or animation yet.
4. Use at most 2 materials with plain colours from T-11.
5. Save as `ArtSource/Characters/Character_Guest_01.blend`.

If Claude can't control Blender directly, ask it for a Python script. Paste that into Blender's **Scripting** tab and press Run.

**Export:** follow "Blender to Unity" in ART_STYLE.md. Save to `Assets/_Game/Art/Characters/Character_Guest_01.fbx`.

**Test in Unity:** pull `main` first. If it has no `Assets/_Game` folder yet, finish the Blender part and wait for the prototype to be merged. This avoids both of you creating the same folder.
1. Create the scene `Assets/_Game/Scenes/ArtTest.unity`. Add a default cube, which is exactly 1 m tall.
2. Drag the guest in beside the cube and go through the checks in ART_STYLE.md.
3. Commit the `.blend`, the `.fbx`, the scene **and the `.meta` files** that Unity made for them and for any new folders.

**Finished when** every check passes and David has seen a screenshot. Write down anything that needed a different setting, so the next models start right.
