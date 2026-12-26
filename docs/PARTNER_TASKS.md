# Partner's tasks

Instructions for the open tasks under "Partner" in [TASKS.md](TASKS.md), written so that you and your Claude can start from here. You choose the look and the words. Claude helps with ideas, files and technical steps.

**Everything you made up to 26 December 2026 is in `main`, and the game uses it.** The table in TASKS.md shows where. Some of your older notes still say "not tested in Unity" or "`Assets/_Game` isn't on `main` yet". That was true when they were written.

**Until about 2 January 2027** read [WEEK_HANDOVER.md](WEEK_HANDOVER.md) first. It has the order and the rules for this week.

## How to work
1. Open the project folder in Claude Code and say **"I'm David's partner, what's next?"** Claude gets the latest version, tells you what changed and starts your next task. After the first time, "what's next?" is enough.
2. Claude saves your work on your own branch, such as `partner/t-40-evening-words`, and asks before uploading it.
3. When a task is finished, Claude opens a pull request. That is a request to add your work to the shared version. David checks it and merges it.

**Your folders**
| Folder | For |
|---|---|
| `docs/art/` | Colours, mood board, character sketches |
| `docs/dialogue/` | Indonesian text |
| `docs/ui/` | Screen sketches |
| `docs/playtests/` | What you noticed while playing |
| `ArtSource/` | Blender files |
| `Assets/_Game/Art/` | Finished models for Unity |
| `Assets/_Game/Scenes/ArtTest.unity` | Your own scene for looking at models |

Leave scripts, the `Neighbourhood` and `HotelMain` scenes, `Assets/_Game/Data`, `Packages` and `ProjectSettings` alone. If a task seems to need them, tell David.

**For your Claude, before starting:**
1. If the folder is still on `partner/art-01-kamar-1` or another finished branch, switch to `main` and get the latest version. ART-01 is finished, so its greeting in CLAUDE.md no longer applies.
2. Look at the open pull requests and `partner/` branches. A task with an open pull request is finished, so take the next one. A branch with work that isn't in `main` and has no pull request comes first, except before T-41: playing goes before everything while it is open.
3. Make a new branch from `main` with the name in the task.
4. Don't edit TASKS.md on the branch, so the pull requests don't conflict.

---

## T-41 Play today's version
**Goal:** you see the newest game on your own Mac and say what you think of it. About 30 minutes. You only play and talk, and Claude writes it down.

**Say to Claude:** "I'm David's partner. Switch to main, get today's version and help me play it."

### For your Claude: get the game ready
1. **Unity first.** Ask her to save her scene in Unity and quit Unity. Wait until she says it is closed.
2. **Protect her work.** Run `git status`, `git stash list` and `git worktree list`. Commit uncommitted work on her own branch. If the folder is on `main`, make `partner/saved-work` first. Tell her what you saved. Never discard, reset, clean or overwrite anything. Nothing needs to be uploaded for this.
3. **Find the right folder.** If `git worktree list` shows more than one, use the one where `main` is checked out, and tell her which folder that is.
4. **Get the version.** Run these one by one, and stop if one fails:
   ```
   git fetch origin
   git switch main
   git pull --ff-only
   git lfs install --local
   git lfs pull
   ```
   If `git pull --ff-only` refuses because her `main` has commits of its own, leave that `main` alone and run `git switch -c partner/t-41-playtest origin/main`.
5. **Check it.** `git merge-base --is-ancestor 8cdbe73 HEAD` must succeed, because that is today's game. In `git lfs ls-files` every line needs a `*`. A `-` means that the file is still missing, so run `git lfs pull` again.
6. **Copy her saved game** before she plays. On a Mac it is the folder `~/Library/Application Support/DefaultCompany/HotelJuragan`. Copy it to `~/HotelJuragan-Backups/` with today's date in the name. If the folder doesn't exist, there is no saved game yet.
7. Read the rest of this task again after updating, then guide her through it.

### Play
1. Open the project in Unity Hub with **6000.3.31f1**. If Unity offers to upgrade the project, cancel. The first start can take several minutes, because Unity imports the new files.
2. In Unity's Project window, open `Assets/_Game/Scenes/Neighbourhood`. `HotelMain` is an old test scene. The scene is ready, so don't use **Build Neighbourhood**.
3. Press **Play**. **Lanjutkan** goes on with your own hotel. **Main Baru** starts from the beginning and replaces the saved game, which is why Claude made a copy.
4. Walk with W A S D or the arrow keys. E is the action button, H the phone, Esc goes back. Hold the right mouse button to turn the camera, and scroll to zoom. Answers in a conversation need the mouse.

If there are red lines in the Console or something looks pink or white, stop and show Claude.

### What is new
**This version is large, and its full test in Unity is still open.** It starts without errors, but small faults are possible. Please write down every one you see: what you did, the game day and time, and a screenshot. The first six rows are new since 26 December.

| Look at | When and where |
|---|---|
| **Village:** a path behind the hotel with a garden, more houses and trees, animals, music, and small stories of the neighbours | The path opens with the first star. The street exercises early on Sunday, and a singer comes on Friday evening |
| **Phone with pictures:** large cards, bars and colours instead of long sentences | H, then every app |
| **Toilet in the yard:** the shared bathroom stands inside the fence. It is simple brick first, and your model comes with the first star | From the start |
| **Solid vehicles and a clinic:** you can't walk through vehicles any more. If you are hit, Bidan Rini helps you at the clinic for free | In the street. The clinic is beside the east gate |
| **Simpler early game:** the street is earth and the hotel looks plainer until the first star | Best with **Main Baru** |
| **Your own five pieces:** the words for Sari and Hias, the icons above the doors, the breakfast pictures, the banana plants and the flower beds | The plants come with "Delapan pot" in Hias |
| **Rain:** grey light, drops, wet ground, puddles and thunder. Someone waits under the roof of Kamar 1, and you can talk to them | About one day in three, from day 3. It starts between 13.30 and 15.00, or between 17.30 and 19.00 |
| **Walking:** people move their legs and arms, and the owner holds things with both arms | Always. Watch a guest arrive, and Sari at work |
| **Houses and vehicles:** Pak RT's house, Bu Sri's warung, the food cart, both street gates, cars, a truck and motorbikes | In the street. Vehicles come with a delivery |
| **Small life:** sparrows that fly off, butterflies, fireflies, and leaves and flags that move in the wind | Sparrows west of the gate by day, fireflies in the yard in the evening |
| **Light:** the sun moves, shadows turn, and lamps light the walls, the ground and people | 08.00, 12.00, 18.00 and after 19.00 |
| **Street:** worn road, gutter with small bridges, a pos ronda, fences, plants and electricity poles | Walk out of the gate |
| **Sounds:** birds and wind by day, crickets and frogs in the evening | Stand still for a moment |
| **Cat:** an orange cat visits the yard. Pet it on three days and you can choose its name | 13.00 to 17.00, after your first guests |
| **Evenings:** Bu Sri's last order, a request of Pak RT, or tea for a guest | From about 19.00. Pak RT asks on Tuesday, Thursday and Saturday |
| **Stories:** guests tell a story that goes on at a later stay. The app Ulasan keeps them | Chat with a guest |
| **Screens:** panels open softly, buttons press in, and money counts up or down | Everywhere |

To see the evening sooner, use **Hotel Juragan > Test > Pass 1 hour** in Unity's top bar while the game runs.

### Tell Claude what you think
Short answers are fine, in English or Indonesian. Take a screenshot when something looks nice or wrong.
1. **Light:** which time of day is the most beautiful, and which one isn't right yet? Is the evening cosy, too dark or too yellow?
2. **Street:** does it feel like a real Indonesian kampung? What is missing or strange? How does it look in the rain?
3. **Characters:** do your people look the way you made them, also in the evening light? Do they walk naturally?
4. **Screens:** are the words easy to read and the movements pleasant? Is anything too small, too full or too slow?
5. What did you like most, and what would you change first?

**For Claude:** stop Play, then make the branch `partner/t-41-playtest` from `main`, unless you are on it already. Write her answers in her own words in `docs/playtests/`, in a file with the date of the day she played and her name, such as `2026-12-26-jiliani.md`, with the commit she played (`git log -1 --format=%h`) and her screenshots beside it. Commit only those files. If Unity changed other files by itself, leave them as they are and mention them to David. Ask before uploading, then open a pull request.

**Finished when** her answers are in a pull request.

---

## T-45 The full test in Unity
**Goal:** we know whether the newest version is sound. Its full test is still missing. Your Claude does the work, and Unity is busy for about half an hour or more.

**Branch:** `partner/t-45-full-test`. **Write in** `docs/playtests/full-test-8cdbe73.md`.

**For Claude:**
1. Be on the newest `main`, with nothing uncommitted. Copy the saved game as in step 6 of T-41. Close other heavy programs and plug the laptop in.
2. Open the project and wait until Unity has finished. The Console must have no red lines. Don't run Build Neighbourhood, because the scene is already in `main`.
3. In Unity, open **Window > General > Test Runner**. Run all **EditMode** tests, then all **PlayMode** tests. Don't use Unity meanwhile, and keep the screen on.
4. Expected: 535 Edit Mode and 254 Play Mode tests. Write down the date, `git log -1 --format=%h`, how many ran, passed and failed, and for each failure its full name and message.
5. Run each failed test once more on its own, and write down whether it passes then. Don't change a test only to make it pass.
6. If Unity changed files by itself, don't commit them. List them in the notes.

If the laptop is too slow or Unity stops, write down how far it came and go on with T-42.

**Finished when** the results are in a pull request.

---

## T-42 The hotel sign and the reception desk
**Goal:** the entrance looks as cared for as your rooms. Every player sees the sign and the desk all the time, and both are still simple boxes.

![The entrance now: a blue board on two posts with a gold frame and lamps, and a brown desk behind it](art/entrance/now.jpg)

This picture is from an older version. The paving, the light and a small striped roof at the desk came later.

**Branch:** `partner/t-42-entrance`. **Save** the `.blend` files in `ArtSource/Props/`, and a picture and `notes.md` in `docs/art/entrance/`.

| Model | Size | Limit |
|---|---|---|
| `Prop_HotelSign_01.blend` | Two posts, 3.3 m apart from middle to middle. The board is 3.6 wide and 0.8 high, and its lower edge is 2.4 above the ground. The pivot is on the ground, in the middle of the opening | 800 triangles |
| `Furniture_Reception_01.blend` | At most 1.8 wide, 0.7 deep and 0.9 high. The pivot is on the ground, in the middle | 1,000 triangles |

1. **The sign.** Make the posts and the board separate objects, called `Posts` and `Board`. The game writes the hotel's name on the board, so its front stays flat and empty. The player chooses between a blue, a wooden and a white board, so the board has one material of its own and the game changes its colour.
2. **What comes later in the game:** a gold frame around the board at level 2 and a row of seven lamps on top at level 3. Leave 10 cm free around the board and 40 cm above it. If you like, design your own frame and lamps as two more objects, `Frame` and `Lamps`.
3. **The desk.** Its front is the side the guests see. Keep the top flat and empty, because the game puts a guest book, a lamp and later two photos there. With the third star the player can choose a grander desk. The game builds that one around yours, so please don't make yours larger.
4. Use at most two materials for each model, and colours that your other models already have. The shared colour picture is nearly full.

The striped roof above the desk stays, and people still walk through the gate and up to the desk. "Rules for new models" below applies too.

**Finished when** both models and their picture are in a pull request, and the sign is easy to recognise at the size of a thumbnail.

---

## T-43 Drawings of the last screens
**Goal:** the title, the evening recap and the mini-games look as if you designed them. They already have your colours, letters and cards, but Claude chose the layout, because there were no drawings.

![Six screens as they are now: title, evening recap, making the bed, breakfast orders, sorting the laundry and joining wires](ui/screens/now.jpg)

These are pictures of the game before the new light. The screens still have this layout.

**Branch:** `partner/t-43-screens`. **Save in** `docs/ui/screens/`, as SVG files of 2400 x 1080 like your phone screens, with your choices in `notes.md`.

| File | Screen | What must stay |
|---|---|---|
| `title.svg` | Title. The first thing a player sees, and now very empty | HOTEL JURAGAN, **Lanjutkan**, **Main Baru** and the sound button. There is room for a picture, such as your street or the hotel in the evening |
| `recap.svg` | The recap at midnight | Profit or loss large, compared with yesterday, then income and costs with up to seven lines each, guests, **Tonton iklan** and **Lanjut** |
| `game-bed.svg` | Seprai: pull two corners of the sheet to their places | Two corners, two places, **Nanti Saja** |
| `game-breakfast.svg` | Pesanan Sarapan: food and drinks on the right tray | Two trays with a guest's name and order, four things to place, **Kerjakan Biasa**. Use your new icons |
| `game-laundry.svg` | Pilah Cucian: white and coloured laundry | Two baskets, four pieces of laundry, **Kerjakan Biasa** |
| `game-wires.svg` | Sambung Kabel: join wires of the same colour | Three wires, three places, **Kerjakan Biasa**. The words stay beside the colours, because not everyone sees them |

1. Start with **title.svg**, because it changes most. Show it to David before you draw the others, if you like.
2. Keep the rules in your [notes](ui/notes.md): buttons at least 112 pixels high, letters at least 44. Every piece also needs to be easy to drag with a thumb.
3. Draw only the normal state. Write in the notes what moves or changes when the player does it right.
4. The rules of the games stay the same. If you have an idea for a rule, write it down for David.

If you want to split the work, upload the title and the recap first and open the pull request when all six are there.

**Finished when** all six drawings are in a pull request.

---

## T-44 Lighter sitting guests
**Goal:** the game stays smooth on a phone. A sitting guest has about 4,200 triangles, and eight can sit at once. At about 2,000 each, that saves up to 17,000 of the proposed limit of 200,000, which leaves room for your plants and for more life in the street.

**Branch:** `partner/t-44-light-guests`. **Change** `ArtSource/Characters/character_guest_poses.py`, which builds them, and save `Character_Guest_01_Sit.blend` and `Character_Guest_02_Sit.blend` in `ArtSource/Characters/`.

1. Count the triangles of each part first: hair, head, clothes, legs, hands and shoes. Begin with the largest one. The curls are probably a good place to start, but that is a guess.
2. Take away what nobody sees: parts inside the body or the hair, and the backs of small things. Use fewer sides for round shapes. Keep the outline and the face.
3. Leave these as they are, or the game shows them wrongly: the pivot in the middle of the seat, the size, the direction, the names, and the places on the colour picture. Then all four sets of clothes keep working.
4. Change only the sitting guests. The standing and sleeping ones stay as they are.
5. Put a picture in `docs/art/`, called `light-guests.png`: before and after, side by side, as large as in the game and from close by. Write the triangles of each beside it.

**Finished when** both guests have at most about 2,200 triangles and you can't see the difference from the normal camera.

---

## T-40 Words for the afternoons and evenings
**Goal:** the new conversations sound like real people. Claude wrote them, and nobody who speaks Indonesian every day has read them yet.

**Branch:** `partner/t-40-evening-words`. **Write in** `docs/dialogue/afternoons-and-evenings.md`.

1. Read these lines in `Assets/_Game/Data/Texts.txt`. Only read that file, because David's Claude changes it.
   - `story.1.1` to `story.12.3`: twelve guests, each with a story in three parts. A guest tells the next part on a later stay.
   - All lines that begin with `favour.`, `tea.`, `say.tea`, `cat.`, `rain.`, `shelter.` and `warung.customer.`, and `star.complete`.
   - All lines that begin with `quest.`, `gathering.`, `rest.`, `wash.`, `clinic.`, `say.heard_song` and `say.saw_dance`.
2. Choose the four names for the cat yourself, if you know nicer ones (`cat.name.1` to `cat.name.4`).
3. Write better words as a table with the ID, the old line and the new line. Keep about the same length, and keep `{0}` and `\n` where they are.

**Finished when** you have read them all and the table has your changes, or says that they are fine.

---

## T-46 Bu Tini and Mas Ujang (if time is left)
**Goal:** two neighbours become real people. Bu Tini waits at the pink house in the west and Mas Ujang at the workshop (bengkel) in the east when the player brings an order from Bu Sri's warung.

**Branch:** `partner/t-46-neighbours`. **Save** `Character_BuTini_01.blend` and `Character_MasUjang_01.blend` in `ArtSource/Characters/`, a picture in `docs/art/`, and the words in `docs/dialogue/tini-and-ujang.md`.

1. Design both in the style of your other people, **at most 2,500 triangles each**. Same size, pivot and direction as Bu Sri. Mas Ujang has oil on his hands.
2. The names come from the game (`warung.customer.2` and `.3`). Keep them, or write down better ones.
3. Write three to five short lines for each: a greeting, thanks for the order, and something about their day.

David's side puts them in the game.

**Finished when** both models, their picture and their lines are in a pull request.

---

## Rules for new models
For later tasks, and for changes to your present models.
- 1 unit is 1 metre, at real size. Apply all transforms, so the scale is 1. The pivot is at the base centre. Furniture and people face the front view (Numpad 1).
- Keep the limits in [ART_STYLE.md](ART_STYLE.md): 500 triangles for a small prop, 1,500 for furniture, 5,000 for a person.
- Upload the `.blend` file and a picture. David's side makes the `.fbx` with the scripts in `ArtSource/Export/`.
- List every object in the pull request with its size, triangles and materials. Say "not tested in Unity" until someone has seen it there.

**Not yet:** walking animation, more guests, karaoke, the pool and other facilities. David decides on them first.

**A later idea, not a task yet:** your own designs for Hias, such as the flower boxes, benches and garden lights. Each has three styles.
