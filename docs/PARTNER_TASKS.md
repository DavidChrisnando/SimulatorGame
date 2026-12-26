# Partner's tasks

Instructions for the open tasks under "Partner" in [TASKS.md](TASKS.md), written so that you and your Claude can start from here. You choose the look and the words. Claude helps with ideas, files and technical steps.

**Everything you made up to 26 December 2026 is in `main`, and the game uses it.** The table in TASKS.md shows where. Some of your older notes still say "not tested in Unity" or "`Assets/_Game` isn't on `main` yet". That was true when they were written.

## How to work
1. Open the project folder in Claude Code and say **"I'm David's partner, what's next?"** Claude gets the latest version, tells you what changed and starts your next task. After the first time, "what's next?" is enough.
2. Claude saves your work on your own branch, such as `partner/t-20-breakfast-icons`, and asks before uploading it.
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
2. Look at the open pull requests and `partner/` branches. A task with an open pull request is finished, so take the next one. The exception is T-36: it is finished only when its pull request also has the two plants. A branch with work that isn't in `main` and has no pull request comes first, except before T-41: playing goes before everything while it is open.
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
5. **Check it.** `git merge-base --is-ancestor 328c7e7 HEAD` must succeed, because that is today's game. In `git lfs ls-files` every line needs a `*`. A `-` means that the file is still missing, so run `git lfs pull` again.
6. **Copy her saved game** before she plays. On a Mac it is the folder `~/Library/Application Support/DefaultCompany/HotelJuragan`. Copy it to `~/HotelJuragan-Backups/` with today's date in the name. If the folder doesn't exist, there is no saved game yet.
7. Read the rest of this task again after updating, then guide her through it.

### Play
1. Open the project in Unity Hub with **6000.3.31f1**. If Unity offers to upgrade the project, cancel. The first start can take several minutes, because Unity imports the new files.
2. In Unity's Project window, open `Assets/_Game/Scenes/Neighbourhood`. `HotelMain` is an old test scene. The scene is ready, so don't use **Build Neighbourhood**.
3. Press **Play**. **Lanjutkan** goes on with your own hotel. **Main Baru** starts from the beginning and replaces the saved game, which is why Claude made a copy.
4. Walk with W A S D or the arrow keys. E is the action button, H the phone, Esc goes back. Hold the right mouse button to turn the camera, and scroll to zoom. Answers in a conversation need the mouse.

If there are red lines in the Console or something looks pink or white, stop and show Claude.

### What is new
| Look at | When and where |
|---|---|
| **Light:** the sun moves, shadows turn, and lamps light the walls, the ground and people | 08.00, 12.00, 18.00 and after 19.00 |
| **Street:** worn road, gutter with small bridges, a pos ronda, fences, plants and electricity poles | Walk out of the gate |
| **Sounds:** birds and wind by day, crickets and frogs in the evening | Stand still for a moment |
| **Cat:** an orange cat visits the yard. Pet it on three days and you can choose its name | 13.00 to 17.00, after your first guests |
| **Evenings:** Bu Sri's last order, a request of Pak RT, or tea for a guest | From about 19.00. Pak RT asks on Tuesday, Thursday and Saturday |
| **Stories:** guests tell a story that goes on at a later stay. The app Ulasan keeps them | Chat with a guest |
| **Screens:** panels open softly, buttons press in, and money counts up or down | Everywhere |

To see the evening sooner, use **Hotel Juragan > Test > Pass 1 hour** in Unity's top bar while the game runs.

**Known:** a pile of leaves close by takes the button from the cat. Sweep it first, then pet the cat.

**Not in this version:** rain, people who walk with moving legs and arms, and the new houses. They come with the next version, so don't look for them yet.

### Tell Claude what you think
Short answers are fine, in English or Indonesian. Take a screenshot when something looks nice or wrong.
1. **Light:** which time of day is the most beautiful, and which one isn't right yet? Is the evening cosy, too dark or too yellow?
2. **Street:** does it feel like a real Indonesian kampung? What is missing or strange?
3. **Characters:** do your people look the way you made them, also in the evening light?
4. **Screens:** are the words easy to read and the movements pleasant? Is anything too small, too full or too slow?
5. What did you like most, and what would you change first?

**For Claude:** stop Play, then make the branch `partner/t-41-playtest` from `main`, unless you are on it already. Write her answers in her own words in `docs/playtests/2026-12-26-jiliani.md`, with the commit she played (`git log -1 --format=%h`) and her screenshots beside it. Commit only those files. If Unity changed other files by itself, leave them as they are and mention them to David. Ask before uploading, then open a pull request.

**Finished when** her answers are in a pull request.

---

## T-21 Words for Sari and the towel
**Goal:** Sari and the guests sound natural. Your model of Sari is already in the game, so only the words are left.

**Branch:** `partner/t-21-words`. **Write in** `docs/dialogue/sari-and-towel.md`.

1. **Decide first:** may a guest say **"Makasih, handuknya sudah sampai."** after getting a towel? Claude proposed it. The game now borrows "Wah, makasih! Jadi enak nih." from the bargaining. Say yes, or write your own line. Its ID is `say.towel_thanks`.
2. Read all lines that start with `sari.` in `Assets/_Game/Data/Texts.txt`. Only read that file, because David's Claude changes it.
3. Write better words where a line sounds stiff, as a table with the ID, the old line and the new line. The longest ones just fit, so keep about the same length. Keep `{0}`, `{1}` and `\n`: the game fills in names and numbers there, or starts a new line.

**Finished when** the towel line is decided and you have read all of Sari's lines aloud.

---

## T-38 Words for the free looks
**Goal:** the new words in the phone's app Hias sound natural. The player can now choose the yard, the pots, the uniform and four other looks for free.

**Branch:** `partner/t-38-hias-words`. **Write in** `docs/dialogue/hias-free-looks.md`.

1. Read these lines in `Assets/_Game/Data/Texts.txt`: `decor.place.9` to `decor.place.15`, `decor.why.9` to `decor.why.15`, all `decor.style.` lines with 9 to 15, `decor.none` and `star.free`. Only read that file, because David's Claude changes it.
2. Write better words where something sounds stiff, as a table with the ID, the old line and the new line. Keep about the same length, because the rows on the phone are narrow.

**Finished when** you have read them all and the table has your changes, or says that they are fine.

---

## T-40 Words for the afternoons and evenings
**Goal:** the new conversations sound like real people. Claude wrote them, and nobody who speaks Indonesian every day has read them yet.

**Branch:** `partner/t-40-evening-words`. **Write in** `docs/dialogue/afternoons-and-evenings.md`.

1. Read these lines in `Assets/_Game/Data/Texts.txt`. Only read that file, because David's Claude changes it.
   - `story.1.1` to `story.12.3`: twelve guests, each with a story in three parts. A guest tells the next part on a later stay.
   - All lines that begin with `favour.`, `tea.`, `say.tea`, `cat.`, `rain.`, `shelter.` and `warung.customer.`, and `star.complete`.
   - All lines that begin with `quest.`, `gathering.`, `rest.`, `wash.`, `say.heard_song` and `say.saw_dance`.
2. Choose the four names for the cat yourself, if you know nicer ones (`cat.name.1` to `cat.name.4`).
3. Write better words as a table with the ID, the old line and the new line. Keep about the same length, and keep `{0}` and `\n` where they are.

**Finished when** you have read them all and the table has your changes, or says that they are fine.

---

## T-36 The hotel yard
**Goal:** a cosier yard in place of the large area of bare soil. David's side builds a first version now, with grey stone and your terrace pot. It doesn't wait for you, and you can change it afterwards.

![Four pictures: the yard now, grey stone, red brick, and a map with eight pots](art/yard/yard-sketch.jpg)

This sketch is painted over real game pictures. It is not from Unity.

**Branch:** `partner/t-36-yard`. **Write your choices in** `docs/art/yard/notes.md`.

1. **Choose the paving:** grey stone or red brick, and the pattern. Claude suggests grey in your colour Semen `#BDB7AB`, because the orange leaves that Sari sweeps, the red roofs and the red carpet stand out better on it.
2. **Check the pots.** The map shows eight places: 1 to 3 inside the front fence, 4 to 6 along the east fence, 7 beside the restaurant and 8 beside the breakfast display. Are the places good? Should all eight be the same pot, or do you want a second size or colour? The middle, the west fence and the gallery posts stay empty, because people walk there.
3. **Model two plants** in your own colours, each at most 500 triangles and 2 materials:

| Plant | Save as |
|---|---|
| One with broad leaves, such as a small banana or taro | `ArtSource/Props/Prop_BroadLeafPlant_01.blend` |
| A low flower bed or ground cover, for the soil along the fences | `ArtSource/Props/Prop_GroundCover_01.blend` |

Follow "Rules for new models" below. Tell David's side in the notes if you use a colour that your other models don't have yet, because then the shared colour picture has to grow. Add a picture of both plants to `docs/art/yard/`.

Steps 1 and 2 are quick and help David's side most. Upload them first if the plants take longer, and add the plants to the same pull request.

**Finished when** both choices are written down and both plants are easy to recognise at the size of a thumbnail.

---

## T-20 Icons for the breakfast mini-game
**Goal:** the player recognises the food and drinks at a glance. At the moment they are words on blocks.

**Branch:** `partner/t-20-breakfast-icons`.

**Make** 8 pictures: nasi kuning, lontong, bubur, gorengan, teh, kopi, susu and jahe hangat.
1. Draw them, or make them with Claude, in one style that fits the colours from T-11. No photos, and nothing copied from another game.
2. Save each as a PNG of 256 × 256 pixels with a transparent background in `docs/ui/breakfast/`, such as `Icon_Food_Lontong_01.png` or `Icon_Drink_Teh_01.png`.
3. Look at each one at the size of a thumbnail (about 1 cm). Tea, coffee and ginger must be easy to tell apart without their colour, for example by the glass, cup or steam.
4. Record anything you didn't make yourself in [ASSETS.md](ASSETS.md).

David's Claude imports them into Unity and puts them in the game. The words stay beside them.

**Finished when** all 8 exist and someone who hasn't seen them names each one correctly.

---

## T-26 Your own icons in the game (optional)
**Goal:** the small icons above the doors and on the screen fit your style. The game draws simple ones by itself, and they work. Skip this task if you like them.

**Branch:** `partner/t-26-game-icons`. **Save in** `docs/ui/game-icons/`.

1. Look at the icons in the game first and choose which ones to replace. The names are under "Icons" in [PLACEHOLDERS.md](PLACEHOLDERS.md#icons).
2. Make each one white on a transparent background, 128 x 128 pixels. The game gives it its colour.
3. Every icon needs its own shape, because not everyone sees the difference between red and green.
4. Name each file after its icon, such as `Dirty.png`.

David's Claude puts them in the game.

**Finished when** you can tell all of them apart at the size of a thumbnail.

---

## Rules for new models
For later tasks, and for changes to your present models.
- 1 unit is 1 metre, at real size. Apply all transforms, so the scale is 1. The pivot is at the base centre. Furniture and people face the front view (Numpad 1).
- Keep the limits in [ART_STYLE.md](ART_STYLE.md): 500 triangles for a small prop, 1,500 for furniture, 5,000 for a person.
- Upload the `.blend` file and a picture. David's side makes the `.fbx` with the scripts in `ArtSource/Export/`.
- List every object in the pull request with its size, triangles and materials. Say "not tested in Unity" until someone has seen it there.

**Not yet:** walking animation, more guests, karaoke, the pool and other facilities. David decides on them first.
