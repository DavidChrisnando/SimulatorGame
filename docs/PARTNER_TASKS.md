# Partner's tasks

Instructions for the open tasks under "Partner" in [TASKS.md](TASKS.md), written so that you and your Claude can start from here. You choose the look and the words. Claude helps with ideas, files and technical steps.

**Everything you made up to 26 December 2026 is in `main`, and the game uses it.** The table in TASKS.md shows where. Some of your older notes still say "not tested in Unity" or "`Assets/_Game` isn't on `main` yet". That was true when they were written.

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
5. **Check it.** `git merge-base --is-ancestor 33fe5f8 HEAD` must succeed, because that is today's game. In `git lfs ls-files` every line needs a `*`. A `-` means that the file is still missing, so run `git lfs pull` again.
6. **Copy her saved game** before she plays. On a Mac it is the folder `~/Library/Application Support/DefaultCompany/HotelJuragan`. Copy it to `~/HotelJuragan-Backups/` with today's date in the name. If the folder doesn't exist, there is no saved game yet.
7. Read the rest of this task again after updating, then guide her through it.

### Play
1. Open the project in Unity Hub with **6000.3.31f1**. If Unity offers to upgrade the project, cancel. The first start can take several minutes, because Unity imports the new files.
2. In Unity's Project window, open `Assets/_Game/Scenes/Neighbourhood`. `HotelMain` is an old test scene. The scene is ready, so don't use **Build Neighbourhood**.
3. Press **Play**. **Lanjutkan** goes on with your own hotel. **Main Baru** starts from the beginning and replaces the saved game, which is why Claude made a copy.
4. Walk with W A S D or the arrow keys. E is the action button, H the phone, Esc goes back. Hold the right mouse button to turn the camera, and scroll to zoom. Answers in a conversation need the mouse.

If there are red lines in the Console or something looks pink or white, stop and show Claude.

### What is new
The first four came with the newest version. If you already played earlier on 26 December, look at those and skip the rest.

| Look at | When and where |
|---|---|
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

**Not in this version:**
- More houses and trees, animals, passing traffic, a daybed for the owner, small stories of the neighbours, and music. They come with the next version, so don't look for them yet.
- Your work from pull requests 29 to 33: the words, plants and icons. They come after that.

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

## T-40 Words for the afternoons and evenings
**Goal:** the new conversations sound like real people. Claude wrote them, and nobody who speaks Indonesian every day has read them yet.

**Branch:** `partner/t-40-evening-words`. **Write in** `docs/dialogue/afternoons-and-evenings.md`.

1. Read these lines in `Assets/_Game/Data/Texts.txt`. Only read that file, because David's Claude changes it.
   - `story.1.1` to `story.12.3`: twelve guests, each with a story in three parts. A guest tells the next part on a later stay.
   - All lines that begin with `favour.`, `tea.`, `say.tea`, `cat.`, `rain.`, `shelter.` and `warung.customer.`, and `star.complete`.
2. Choose the four names for the cat yourself, if you know nicer ones (`cat.name.1` to `cat.name.4`).
3. Write better words as a table with the ID, the old line and the new line. Keep about the same length, and keep `{0}` and `\n` where they are.

**Finished when** you have read them all and the table has your changes, or says that they are fine.

---

## Rules for new models
For later tasks, and for changes to your present models.
- 1 unit is 1 metre, at real size. Apply all transforms, so the scale is 1. The pivot is at the base centre. Furniture and people face the front view (Numpad 1).
- Keep the limits in [ART_STYLE.md](ART_STYLE.md): 500 triangles for a small prop, 1,500 for furniture, 5,000 for a person.
- Upload the `.blend` file and a picture. David's side makes the `.fbx` with the scripts in `ArtSource/Export/`.
- List every object in the pull request with its size, triangles and materials. Say "not tested in Unity" until someone has seen it there.

**Not yet:** walking animation, more guests, karaoke, the pool and other facilities. David decides on them first.
