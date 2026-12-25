# First check of the specialist team

25 December 2026. Three reviews of the game at c0cd65b, started together to see whether the team works. They changed nothing.

## What was started
| Specialist | Model | Time |
|---|---|---|
| `graphics-lighting` | claude-opus-5-6 | 2 min 7 s |
| `performance-engineer` | claude-opus-5-6 | 3 min 8 s |
| `ui-ux-designer` | claude-sonnet-5-6 | 1 min 47 s |

- **Real and parallel.** They were three separate subagents, started in one step. The models are the ones requested, and each report named the same one. Together they used about 610,000 tokens, most of it reading.
- **Not started by their own names.** The cloud session had begun before these files existed, one folder above the project, and didn't pick them up. So three general subagents got the right model and were told to read and follow the specialist's file. Their limits on tools and the guard script were therefore instructions only in this check.
- **The files themselves load.** Claude Code 2.1.358, started inside the project folder, lists all eight. A full run by name, with the guard, is still to be done. The guard was tested only by itself, with 20 example commands.

## What they found
Everything comes from reading code, scene and settings, and from pictures of older versions. Nothing was checked in Unity or on a phone.

**Stopped the game, already repaired.** The interface review found that `order.title` was in Texts.txt twice, which stops the game when it loads. The thread that builds the game had found it too, and c149688 repairs it.

**Light**
1. The shade at noon is about four times darker than the sun, so rooms and white sheets look grey. A new table of light and shade colours in `DayLight.cs` repairs most of it and costs a phone nothing.
2. Lamps glow but light nothing around them. Two small painted patches of light, on the wall and the step, would help.
3. Shadows are hard and black. Soft sun shadows and a shadow distance of 35 instead of 50 metres are worth a test.
4. After that: honey-coloured windows, a lower evening sun, and soft dark patches under people and furniture.

**Speed**
1. The Editor shows PC quality, with effects that Android doesn't get. Pictures and numbers must use Mobile quality.
2. Draw batches are the tightest limit. Pull request 17 adds 134 drawn objects and 101 more that cast shadows. Several of them can't be joined yet.
3. No light per lamp and no full-screen contact shading. Painted patches and one soft sun shadow fit.
4. Before anyone turns on post-processing: the Mobile profile would also turn on bloom and a vignette.
5. The main screen is one canvas, so the clock makes Unity work out the whole screen again about twice per second.

**Interface**
1. The new words answer "what do I hold" and "what is low", but not "what do I do at the storage". Towels aren't in the list there, and the button "Ambil Handuk" has no picture.
2. The hand list has three rows, but four kinds of things are possible. The fourth disappears without a word.
3. New things in the hand appear without any movement, and delivering a towel gives no thanks.
4. Title, name, owner choice, evening recap and mini-games still have the old dark look.

**Proposed limits, not decided:** at most 550 batches with Mobile quality, of which all graphics work together adds at most 25. 200,000 triangles. 25 ms per frame after 20 minutes on a phone.

## First batch
Approved by David on 26 December 2026 (Melbourne time). It starts once Jiliani's pull request 17 is in the game branch and that version passes its tests.

| Who | Work | Files |
|---|---|---|
| `graphics-lighting` | New light table for the whole day | `DayLight.cs` |
| `ui-ux-designer` | Clear feedback: a small movement when something arrives in the hand, and a thank-you when a guest gets the towel | `GameScreen.cs`, `ItemTiles.cs` |
| `performance-engineer` | Let the fixed models of pull request 17 be joined, to win back batches | `RoomModelImport.cs`, `JoinedParts.cs` |
| Lead | Pictures and batch numbers before and after, softer shadows as a separate step, joining, tests | `Assets/Settings`, the scene |

Not in this batch: the towel missing from the storage list, the button without a picture and the hand list that hides a fourth thing. They belong to the storage repair David asked for on 24 December, and the thread that builds the game does them now. The interface work starts after that.

New words go to Jiliani as proposals. Lamp light at the doors follows directly after this batch, because it builds on the new light table and on her lantern. David asked for Jiliani's updates straight away, and the lighting of pull request 15 is one of them. Limits: painted patches only, no real lights, at most 12 batches.

Etalase, Breakfast, DoorMat and TerracePot models can already be joined (Read/Write is on). The characters, the spring bed and the lantern can't yet.

### Result of the first batch
26 December 2026, on 3b3f83e. **Written, not tested in Unity.** The C# code compiles here against Unity 2021 libraries and stand-ins for the interface classes. The shader has not been compiled.

| Work | Commit | What changed |
|---|---|---|
| Light table | 5500c66 | Warmer sun and lighter shade. A white sheet in the shade goes from 130/129/129 to 156/154/163 at noon (calculated). No cost on a phone |
| Lantern at Kamar 1 | 788430f | Two painted patches of light, on the wall and the step, from 18.00 to 06.00. Off in a power failure, hidden together with the front. At most 2 more draws |
| Feedback | d9ea493 | A new row on the hand card pops for 0.22 seconds. A guest thanks the owner for a towel |
| Drawing | none | No code needed. The models can already be joined, but the saved scene is from before that. Build Neighbourhood brings the gain: by count the small breakfast display goes from 41 drawings to 2, the big one from 59 to 2 |

**Expected:** 420 Edit Mode and 130 Play Mode tests, after Build Neighbourhood. New are `LampGlowTest` and `HandFeedbackTest`.

**For Jiliani to choose:** her own thank-you line. The game now borrows "Wah, makasih! Jadi enak nih." from the bargaining. Proposed: `say.towel_thanks = Makasih, handuknya sudah sampai.` The game uses it as soon as it is in Texts.txt.

**By hand**
1. Build Neighbourhood twice. The second time creates and updates nothing. Commit the scene together with `Room colours.mat` and its `.meta`, or the models lose their colours on other laptops.
2. All LookShots pictures, next to the ones from before.
3. The lantern with each terrace finish, with the mat, and with the curtain window. Turn the camera and look for flicker or a floating edge.
4. A power failure in the evening, 06.00, 18.00, and fast time through midnight.
5. Take a towel: only its row pops. Load a game with full hands: nothing pops. Deliver the towel: thanks, then the panel of the room comes back. If staff bring it, only their own line shows.
6. Batches with Mobile quality at the breakfast display, before and after.
