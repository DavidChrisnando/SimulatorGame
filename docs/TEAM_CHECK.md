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
26 December 2026, on 3b3f83e. It passed the tests in Unity and is in `main` (9cad1f8). The table and list below are from before that test.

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

## Second batch
26 December 2026. **4a40353 ran in Unity on David's Mac** as part of 5142368: Edit 429 of 429, Play 139 of 140, and the one failure was a text of the evening recap, not this work. A second build changed nothing. The colours and percentages in the table are calculated.

**Measured with the phone's settings:** eight full rooms by day went from 481 to 416 draw batches and from 239,717 to about 118,000 triangles. At 20.00 they need 382 batches, or 413 with curtains. The third-star save went from 407 to 347 batches and from 132,973 to 81,605 triangles.

**The pictures:** the walls at 18.00 are cream and honey instead of pink, the shade is lilac, and 20.00 is warm with clear lights. Compared with the concept, the biggest differences left are not light: the large bare yard and the empty road.

**Corrected afterwards, not tested in Unity:** the light at the gate disappeared together with the sign when the owner walked through it. It is now `Gate light ground`, beside the sign. The glow around the windows is a little smaller.

| Work | What changed |
|---|---|
| Evening light | 18.00 is honey instead of salmon. 19.30 to 21.30 is a muted mauve, and the blue night starts at 23.00 |
| Windows | Curtain windows look lit from inside from 18.00 to 23.00. Off in a power failure. Without curtains (second star) a room has no window, so nothing changes there |
| Lamps | The lamps on the hotel sign and the restaurant lanterns light the ground. The patch at Kamar 1 is larger. At most 10 more draws, only in the evening |
| Shadows | Soft edges, low quality. Shadow distance 40 instead of 50 metres. Its cost on a phone is not measured |
| Triangles | Small balls (flowers, leaves, lamps) use 80 or 196 triangles instead of 768. Things inside a finished room no longer cast a shadow, because roof and walls already keep the sun out |

**What made the triangles.** With eight full rooms, balls were 43% of the count, the eight sitting guests 21% and the modern beds 8%. By count the usual views lose 31 to 54% of their triangles and 40 to 60 batches. The count is higher than what Unity measured, so only the percentages are useful. Where the rise in the first batch came from isn't proven. Joined parts are drawn whole, also when only one of them is in view, which is the most likely cause.

**For Jiliani, no hurry:** the sitting guest has about 4,200 triangles and the modern bed about 1,600. A guest of about 2,000 would help most, because there can be eight.

**Expected:** 429 Edit Mode and 140 Play Mode tests, after Build Neighbourhood. New are one test in `LampGlowTest` and two in `HandEditsTest`. The first build changes many objects (balls and shadows). The second must create and update nothing.

**By hand**
1. Commit the scene with the new files in `Art/Placeholder`: `Window lit.mat`, `Tiny ball.asset`, `Small ball.asset` and their `.meta` files.
2. All LookShots pictures with the same save. Then again with curtains: set the seventh number of `decor` in the copy to 1.
3. Kamar 1 at 20.00, 22.00 and 23.00: windows go dark at 23.00, the lantern stays on.
4. Look into a room with the walls hidden, with guests awake and asleep, by day: is any shadow missing that you would notice?
5. Flowers, leaves and lamps from close by: still round?
6. Walk through the gate at 20.00: the sign hides and the light on the ground stays. Turn and zoom the camera at 20.00: no flicker of the patches, and shadows don't end visibly at the widest zoom.
7. A power failure in the evening: windows and patches go out.
8. Batches and triangles with the phone's settings: eight full rooms and the third-star save.

## Third batch: the yard
26 December 2026, on 73e277b. **In `main` as 27c73ac:** Edit 429 of 429, Play 142 of 142, and the checks by hand. Still open: a real phone, also for flicker on the paving, the goal arrow on the stone, and a guest who walks to the shared toilet. It stays on the present plot, is free for the player and changes no prices or saved data.

| When | What the yard gets |
|---|---|
| Kamar 1 is finished | A grey stone path from the gate to Kamar 1 and the reception |
| First star | Stone in the whole yard, and three of Jiliani's terrace pots inside the front fence |
| Second star | Five more pots, along the east fence and beside the canopy |

- **Stones:** `Paving.cs` makes them as one mesh in Jiliani's grey (Semen) with two tones close to it. The whole yard is about 46 m², 306 stones and about 660 triangles. The soil stays visible in front of the rooms, where the player can buy a terrace floor, and along the fences.
- **Growth:** `YardView.cs`. An older save gets what belongs to its stars. The next version lets the player choose all of this instead, see OPTIONAL_UPGRADES.md.
- **Walking:** people walk around the pots. By calculation on the scene of 9cad1f8, straight ways between 26 places stay at least 0.7 m from the middle of every pot, and all 26 can still reach each other. The west fence and the gallery posts have no pots, because people walk there.
- **Cost, estimated:** 3 to 6 batches and 4,500 to 8,300 triangles, with shadows.

**Expected:** 429 Edit Mode and 142 Play Mode tests, after Build Neighbourhood. The two new ones are in `YardLookTest`. The first build creates the yard, and the second must create and update nothing.

**By hand**
1. Commit the scene with the new files in `Art/Placeholder`: `Paving.mat`, `Paving colours.asset`, `Yard path.asset`, `Yard paving.asset` and their `.meta` files.
2. All LookShots pictures with the same saves as the second batch.
3. A new game: bare soil, then the path when Kamar 1 is finished. A save with one star: the whole yard and three pots.
4. Turn and zoom the camera, also from the far side of the street: no flicker between soil, stone, carpet and terrace floor, with each terrace floor.
5. The piles of leaves, the light at the gate and the goal markers are easy to see on the stone.
6. With eight rooms: walk the owner to every door, the toilet, the stairs, the reception and the restaurant. Watch guests and Sari do the same at fast speed. Nobody walks through a pot or gets stuck.
7. Batches and triangles with the phone's settings: eight full rooms and the third-star save. Before: 416 and 347 batches, about 118,000 and 81,605 triangles.

**For Jiliani:** grey stone or red brick, the pattern, the pots, one broad-leaf plant and one low flower bed.

## Fourth batch: the light
26 December 2026, on e5177a8. **Written, not yet run in Unity.** Compared in an offline drawing of the real scene, which matched pictures from Unity closely before the change.

| What | Before | Now |
|---|---|---|
| Sun | The same direction all day | Rises in the east, stands high at noon, is low and golden from the west at 18.00. A soft moon at night |
| Shader | Unity's Simple Lit | `CozyLit.shader`: light from the sky, sides and ground, darker feet of walls, soft marks on grass, soil and walls, a bright edge around people |
| Lamps | Bulbs shine, but light nothing | The eleven lamps nearest to the owner light walls, floor and people. New bulbs: above each room door, at the reception, the toilet, the food cart and Bu Sri's warung |
| Rooms at night | Dark while the front is hidden | Warm light inside |

- **Where to change it:** the table in `DayLight.cs` for the times of day, `LampLight` on each lamp object, and the material for its soft marks.
- **For a slow phone:** `Simple` on the DayLight component leaves out the lamps, marks and bright edge.
- **Cost, estimated:** no extra lights, passes or screen effects. Up to 12 more draws for the bulbs in a full hotel. Each pixel costs more than before, most in the evening. Only a real phone can show how much.

**Expected:** 3 more Play Mode tests (`CozyLightTest`), Edit Mode the same. On e5177a8 that is 428 and 145. The first build changes about 106 materials and adds the lamps. The second must create and update nothing.

**By hand**
1. Commit the scene together with every changed `.mat` in `Art/Placeholder`, and `Lamp.mat` and `Lamp lit.mat` with their `.meta` files if they are new.
2. The Console has no shader errors, nothing is pink, and the shader's Inspector says "SRP Batcher: compatible".
3. All LookShots pictures, with the one-room hotel and the full one, and one more at 23.00.
4. Upstairs at 20.00, and Kamar 1 at 20.00 with its front hidden.
5. A power failure at 20.00: all lamps and their light go out.
6. Skip time through 05.18, 19.00 and midnight: no jump in the light, and shadow edges don't crawl.
7. The scene view isn't black while the game is stopped.
8. Batches and triangles with the phone's settings. Before: about 420 and 127,000 with eight full rooms, 352 and 89,877 with the third-star save.

## Fifth batch: the street and the sounds
26 December 2026, on top of the light. **Written, not yet run in Unity.**

- **Street:** `StreetShapes.cs` makes two meshes, one for flat things and one for standing things. Worn asphalt with patches and cracks, a covered gutter with slab bridges, and across the road a pos ronda, bamboo fences, hedges, flowers, banana and papaya plants, pennants and electricity poles. The eight equal bushes are gone. Nothing blocks a walking route. About 7,500 triangles and 1 or 2 batches.
- **Sounds:** all still made by the game itself in `SoundMaker.cs`. A breeze and birds by day, crickets and frogs in the evening, a quieter night, now and then a dove, a motorbike or a tokek. Everything is softer on the title screen and while the game is paused.

**Expected, with the light:** Edit Mode 4 more and Play Mode 3 more tests (`StreetLookTest`, `AmbienceTest`, `SoundTests`). On e5177a8 that is 432 and 148.

**By hand**
1. Commit the scene with the new files in `Art/Placeholder`: `Street ground.asset`, `Street things.asset`, `Street picture.asset`, `Street colours.mat` and their `.meta` files.
2. Turn and zoom the camera over the road and the gutter: no flicker. Also with the camera looking south.
3. Walk over the slab bridges: shoes don't sink in visibly. Watch a delivery arrive.
4. The light at the gate at 20.00 lies on top of the slabs.
5. Listen at 09.00, 14.00, 20.00 and 02.00, then on the title screen and in pause.

## Sixth batch: corrected light and softer screens
26 December 2026, joined with the gameplay batch ba77245. **Written, not yet run in Unity.**

- **Corrected:** at the Editor's normal quality the sun would have shone on nothing. LookShots uses the phone's settings and would not have shown it.
- **Cheaper evenings:** the shader skips groups of lamps that are too far away, and the lamp script rests by day. The offline pictures stayed the same.
- **Screens:** buttons press in, panels open softly and can be used at once, money counts up or down, and small stars fall from the goal sign at a star, a level or new land. `MotionGenerator.cs` adds the parts to the screen.

**Expected:** 484 Edit Mode and 155 Play Mode tests, after Build Neighbourhood. The two new ones are in `ScreenMotionTest`.

**By hand**
1. Noon in normal Play mode, not only in LookShots: there is sunlight and people have shadows.
2. Walk along the rooms at 20.00: lamp light comes and goes softly and has no straight edges.
3. Tap quickly through a conversation, the phone and the recap. Nothing blinks, waits or stays small.
4. Pay for something: the money ends at the right amount.

## Seventh batch: rain and small life
26 December 2026, joined with the rules for rain (307159d). **Written, not yet run in Unity.** The light was compared in the offline drawing. Nobody has listened to the new sounds.

- **Rain:** `RainLook.cs`, `Rain.shader` and `CozyRain.hlsl`. The light turns grey-blue, lamps come on, drops fall around the camera, and the ground gets dark and shiny with puddles. Under roofs and in rooms it stays dry (`RainCover.cs`). A new roof needs its own `Cover` line in `BuildRain`. One draw and 5,200 triangles, only while it rains.
- **Sounds:** a rain loop, a distant thunder in most rains, drips and more frogs afterwards, and a purr for the cat.
- **Small life:** `SmallLife.cs` and `LifeShapes.cs`. Sparrows that fly off when someone comes near, butterflies, petals, fireflies in the evening, and steam over the food cart and Bu Sri's new pot. At most 5 draws and about 550 triangles.
- **Light:** 18.30 is less red.

**Expected:** 497 Edit Mode and 164 Play Mode tests, after Build Neighbourhood.

**By hand**
1. Commit the scene with the new files in `Art/Lighting`: `Rain shape.asset`, `Firefly dots.asset`, `Daytime life.asset`, `Steam puffs.asset`, `Fireflies.mat`, `Small Life.mat`, `Steam.mat` and their `.meta` files. A second build changes nothing.
2. Rain at 15.00, 18.30 and 20.00: turn, zoom, walk, enter a room and go upstairs. Signs, prices and door markers stay easy to read.
3. Skip time through a whole shower. Nothing jumps. A power failure in the rain turns the lamps off.
4. Walk to the sparrows west of the gate. Look at the yard at 20.00 for the fireflies.
5. Listen to one rain with its thunder, and pet the cat.
6. Batches and triangles on Mobile, dry and in the rain.

**Left alone:** the reception has no roof, so the desk gets wet and the receptionist stands in the rain.

## Eighth batch: people who walk
26 December 2026. **Written, not yet run in Unity.** The light of batch four was judged good in pictures from Unity (b37785f).

- **Walking:** `WalkMotion.cs` measures how fast a person really moves, and `CozyWalk.hlsl` swings the legs and arms while the phone draws them. Jiliani's models stay as they are and need no bones. Everybody breathes while standing, and the owner holds things with both arms. No extra draws. A new model with a skirt or a bag needs a line in `WalkMotion.StyleOf`.
- **Corrected in the rain:** drops jumped while the camera zoomed, and the ground was dry after loading a save in the rain. One test always failed. Drops go on falling while the game is paused.
- **Light:** the road at 23.00 is less blue.

**Expected:** 2 more Play Mode tests (`WalkLookTest`) than the seventh batch.

**By hand**
1. Build Neighbourhood twice, the second changes nothing.
2. Walk, run, turn, climb the stairs and carry each thing. Watch a guest arrive, sit and sleep, and Sari at work. Nothing tears or sinks into the ground.
3. The Frame Debugger still draws people in one SRP batch.
4. Zoom and climb the stairs after some minutes of rain: the drops don't jump. Load a save made in the rain: the ground is wet at once.

## Ninth batch: houses, vehicles and food cart
26 December 2026. **Written, not yet run in Unity.** Pictures were only drawn outside Unity.

- Pak RT's house, Bu Sri's warung, the truck, cars, motorbikes and the food cart are real low-poly models. All use one material. The receptionist gets a small striped roof against the rain, also in a new game.
- The old boxes still stop people, but nobody sees them. About 5,400 triangles more and fewer draws.
- **Commit the new files in `Art/Placeholder` with their .meta and the scene:** `House picture`, `House colours.mat`, `House`, `Warung`, `Food cart`, `Food cart roof`, `Reception roof`, `Truck`, and all `Car ...` and `Motorbike ...`.

**Expected:** 1 more Play Mode test (`HouseLookTest`) than the eighth batch.

**By hand**
1. Build Neighbourhood twice, the second changes nothing.
2. Walk around the reception, the warung and the food cart. Talk to Bu Sri and Pak RT. The roof at the reception disappears while the owner is behind it.
3. The words on the signs of the warung, food cart and reception can be read, also with the third-star desk. The goal arrow at the reception can be seen.
4. Order a delivery by motorbike, car and truck. The courier sits on the motorbike. Look at all three parking styles.
5. Rain: roofs look wet, and no drops fall below the reception's roof.

## Tenth batch: street gates and wind
26 December 2026. **Written, not yet run in Unity.**

- Both gates of the street are brick pillars with a wooden arch, small flags and a lantern. The old boxes still stop people, unseen.
- Leaves, flags, awning edges and potted plants of our own models move a few centimetres in the wind, a little more in the rain (`CozyWind.hlsl`). Jiliani's models stand still.
- **Commit** the new `Gapura.asset` with its .meta. Build Neighbourhood also adds the wind to saved street models once, so `Street things.asset` changes.

**Expected:** 2 more Play Mode tests (`HouseLookTest`) than the ninth batch, together Edit 497 and Play 169.

**By hand**
1. Build Neighbourhood twice, the second changes nothing, also no asset file.
2. The truck drives through the gate without touching it.
3. Leaves and flags move softly, their shadows move along, and nothing slides over the ground. Look once in normal weather and once in rain.

## Pictures of ec3cefd from Unity
26 December 2026. The lead judged the houses, vehicles, street, small life, rain and evening light in pictures from Unity: **good.** One thing was not: puddles were large, pale and flat. They are now smaller, softer, darker and mirror clouds (`CozyRain.hlsl` only, no change in tests, triangles or draws). **By hand:** one picture of the street in rain at 15.00 and at 20.00, and one 40 minutes after the rain.

## Round two: a livelier kampung
26 December 2026, after David's wish for more surroundings, animals and movements. **Written, not yet run in Unity.** It already contains version 0.1's 8427f61 (daybed, tap, gatherings, stories).

- **Surroundings:** six houses, a repair shop, wells, laundry, vegetables, rice fields, trees and nine electricity poles (`NeighbourhoodGenerator.Kampung.cs`).
- **Animals and traffic:** hens and chicks, rooster, doves, swallows, evening flock, egret, a sleeping cat, a gecko, dragonflies. Two motorbikes, a car, a becak and a food cart pass by and wait for people (`AnimalLife.cs`, `TrafficLife.cs`).
- **Movements:** `WalkMotion.Play` shows Pet, Wash, Sit, Sleep, Dance, Sing, Exercise, Stretch, Wave, Clap, Sweep, Drink, LookAround and PlayGuitar (`CozyMoves.hlsl`). Everybody but the owner looks around, stretches and waves by themselves (`MoveNow.cs`).
- **Sound:** a hummed song, dance, exercise and guitar music, tap water, rooster, clucks, engine, becak bell.
- **Light:** a sky with clouds, sun, moon and stars, haze in the distance, wind and cloud shadows over the grass, warm window light, five street lamps.

**Expected:** Edit 520, Play 189 (counted from the test attributes).

**Commit with the scene:** every new file in `Art/Placeholder` and `Art/Lighting` with its .meta: `Kampung ...`, `Animals around the hotel`, `Passing ...`, `Living Things.mat`, `Evening lights shape` and new colours.

**By hand**
1. Build Neighbourhood twice, the second changes nothing. No shader error in the Console.
2. Pictures at 06.30, 12.00, 18.30, 20.00 and 23.00 from the usual camera, zoomed out, and with a low camera turned to all four sides. Nothing covers the owner, and the hotel stays clear in the haze.
3. Batches and triangles with eight full rooms, dry at 20.00 and in rain. The limit is 200,000 triangles.
4. The daybed: sit, lie down (head on the cushion), sing, dance, exercise, and walk away in the middle of each. Wash hands, pet the cat, sweep leaves.
5. Stand in the south lane while a vehicle comes: it stops. Order a delivery: nothing drives through the truck.
6. Friday evening: the singer's hands are at the guitar. Sunday morning: people exercise on the beat.
7. Listen to every piece of music, and to pause and volume. Music stops when the owner walks away.
8. Guests still walk to the bathroom and to Kamar 3 past the daybed and the tap, and to the warung past the people on the pavement.
9. The stories (Cerita kampung): the notebook at its hiding place, the bougainvillea after each of three waterings, the radio beside the gate, and both frames on the reception table with one and with three stars. Speech bubbles have room for their words.
10. Sari sweeps with a broom at a pile of leaves, and stops when she walks on.

## Jiliani's words, icons and plants
26 December 2026, pull requests 29 to 33, on top of round two. **Written, not yet run in Unity.** Expected: Edit 520, Play 189.

Two places differ from her notes. The banana plant near the reception stands a little further into the corner, because the bench can stand at (6.55, 5.6). The one beside the breakfast display is hidden while the longer display of the third star stands there.

**By hand**
1. Build Neighbourhood twice, the second changes nothing.
2. The icons above the doors, from the normal camera and from far away: sharp, white, and as large as before.
3. "Siapkan Pesanan" at breakfast: a picture above every word, "Jahe hangat" and "Nasi kuning" on one line, and both pieces fit on a tray.
4. Hias, "Delapan pot": two banana plants and two flower beds. Guests still walk to the food stall past the flowers, and nobody on the bench sits in the leaves.
5. Bring a towel: "Makasih handuknya, Kak! Jadi bisa mandi." Then Sari's question about the order of the rooms: does a word stand alone on a line?

## Village round 1: deliveries further away
27 December 2026, on top of Jiliani's words, icons and plants. David approved the plan for it. **Written, not yet run in Unity.** Expected: Edit 521, Play 191.

- The street is open up to 29 metres to both sides, 9 past the gateways. Mas Ujang waits at the workshop in the east and Bu Tini at the pink house in the west. Both orders pay Rp5.000 more.
- The clock runs at half speed while the owner carries a far order or is past a gateway, except while the owner works. `clockShareOutside` in EconomyConfig changes it.
- "Pulang" shows past the gateways and brings the owner to the hotel's gate. It adds "Tamu menunggu" when someone waits at the reception, for a booked room or for a towel.
- Vehicles come and go at 42 metres instead of 30. The map of the roofs for the rain reaches both ends. Two palms, two low walls and a small tree moved, so nothing hides the owner there.
- **Left out on purpose until it is measured:** switching off guests and furniture in the hotel while the owner is far away. It is only needed if step 3 shows more than 200,000 triangles.
- The plan's rule "no order in the hour before a booked guest" needs no code: booked guests come at 14.00 and orders start at 16.00.

**Commit with the scene:** `Street ground to both ends.asset`, `Kampung west near the street.asset` and `Kampung east near the street.asset` in `Art/Placeholder`, each with its .meta. The older `Street ground` and the two older `Kampung ... with lamps` for west and east are not used any more.

**By hand**
1. Build Neighbourhood twice, the second changes nothing. No warning that a place was kept because it was changed by hand.
2. Walk to both ends, along the south side too. The owner stops before the grass. Turn the camera to all sides, near and zoomed out: nothing hides the owner, and the gateways fade when they are in the way.
3. Triangles and batches with eight full rooms in rain at 20.00, with the owner at both ends and the camera turned to the hotel. The limit is 200,000 triangles.
4. Bring an order to each end. The person stands on the pavement at the small bridge, the arrow and the goal lead there, and the words sound right. Count the seconds from the warung until you are back.
5. Tap "Pulang" at both ends, also with a turned camera and with the order still in the hand. It feels quick, and nobody stands inside the owner.
6. Stand past the east gateway while a guest arrives and while people stroll by. They still appear and disappear at 19 metres, beside the gateway. Does that look wrong? Then it is the next thing to change.
7. Wait past the gateway until a guest is at the reception: the button gets its second line, and both lines are easy to read.
8. Rain at both ends: dry under both roofs. Vehicles appear far enough away.
9. Pictures at both ends at 12.00, 20.00 and in rain, for the team.
10. Open an older save that carries an order: the person waits at the new place.

## Round three: David's notes after playing
27 December 2026, on top of village round 1 and Jiliani's play feedback (pull request 36). **Written, not yet run in Unity.** Expected: Edit 530, Play 208. Outside Unity all 530 Edit tests passed.

- **Vehicles are solid** for the owner, also the parked deliveries. They slow down beside people and brake with real brakes. Whoever runs in front of a motorbike, car or truck at the last moment gets a soft push and has no control for one second. It costs nothing. `OwnerBump.Happened` tells other scripts. Becak and food cart never hit.
- **People walk on the pavement** and keep to the right. They use the edge of the road from 21.00 to 6.00, or when nothing came for 20 seconds and they feel like it. They come and go where the camera doesn't look. `StreetPlan.cs` is the one list of pavements, roads and bridges.
- **Simple look before the first star:** wash tub, plank table with palm roof, bamboo sign, and more becak than cars. With the first star the usual things show by themselves.
- The jasmine pots stand on the fence now, because they were in the way on the pavement. The slabs over the gutter beside the gateways are wider.
- Someone who gets up again has the right bounds (`AMoveShowsAndEndsByItsTime` failed on Jiliani's Mac).

**Commit with the scene:** `Early sign`, `Early reception`, `Early roof`, `Early wash`, `Early suds` and `Street ground with wide bridges` (.asset) in `Art/Placeholder`, each with its .meta. `Street ground to both ends` isn't used any more.

**By hand**
1. Build Neighbourhood twice, the second changes nothing. The Console names no place that was kept because of a change by hand.
2. Walk against each vehicle from the front, the side and a corner, also a parked one. One slides along it, never gets inside or on top, and the camera stays calm.
3. Run in front of a motorbike and a car. Is it a soft, slightly funny bump? Do hits happen too often in normal play? The numbers are at the top of `StreetVehicle.cs`.
4. Stand in front of the delivery truck. It rings, and later moves the owner aside gently. With the phone open it only waits. The stock comes on time.
5. NavMesh view: pavement, edge of the road, road and gutter have their own colours, without holes at the bridges or the gateways.
6. At noon watch people for three minutes: they stay on the pavement, pass each other and the owner, and nobody gets stuck at a gateway post or beside a parked truck. The warning "The guest could not walk to" never comes.
7. After 21.00 some walk at the edge of the road, and step aside for a motorbike.
8. Stand at x 15 and 28, turn and zoom: nobody appears or vanishes in the picture.
9. Count the seconds from a new guest until the reception: about 10 to 12, as before.
10. A new game: tub, table, palm roof and bamboo sign. The name fits on the planks in all three colours, also a long one. The lamp shines at 20.00. Then a save with a star: everything as before.
11. Friday music and Sunday exercise: a row along the fence. Does it still look nice?
12. Eight rooms in rain: triangles must not rise above 184,337 by more than a few dozen. Frames per second beside a busy street.
13. Pictures for the team: new game at 12.00 and 20.00, near and far, one with people on the pavement and one with a vehicle that waits for the owner.

## Village round 2: the path behind the hotel
27 December 2026, on top of round three. **Written, not yet run in Unity.** Expected: Edit 534, Play 222. Outside Unity everything compiles and all 534 Edit tests passed.

- **Areas open with stars.** The street is open from the start. The path behind the hotel opens with the first star; until then a bamboo barrier with a sign closes both ends. Two more areas have names and rules but are not built: the fields (second star) and the village square (third star).
- **The path** leads around the hotel past three houses and a well. Houses fade when they hide the owner.
- **Mbah Darmo's garden** in the west gives two portions of food every three days, by a mini-game. It costs and pays no money.
- **Village clinic** beside the east gateway. After a hit that counts (`OwnerBump.Happened`) the picture goes dark and the owner stands in front of it. Bidan Rini has a friendly word. It is free and the clock stands still.
- **Closed rooms** are not drawn inside while their walls and roof hide them. Estimated to save about 50,000 triangles with eight full rooms, seen from the street.
- **The drawn map** (`VillageMap`) is ready, but not in the phone yet. The version 0.1 thread places it.
- The rooster and hen moved to the path, because the clinic stands where they were.

**Commit with the scene:** in `Art/Placeholder`, each with its .meta: every new `Kampung ...`, `Garden rows 1` to `3`, `Path gate posts`, `Path gate barrier`, `Animals around the hotel and the path` and `Street ground with bridges to the path`; in `Art/Lighting` `Evening lights shape with clinic`.

**By hand**
1. Build Neighbourhood twice, the second changes nothing. No place is named that was kept because of a change by hand.
2. A new game: both barriers stop the owner, and their signs are easy to read.
3. With one star, walk once around the hotel and turn the camera at every side, near and zoomed out. Nothing hides the owner, no roof flickers, and nobody can leave the path.
4. **Closed rooms:** from each terrace, the stairs and the second floor, turning the camera all around. No room may ever look empty. Look through doors and windows too.
5. Triangles and batches with eight full rooms in rain at 20.00: from the street, from the path behind, and at the clinic, each with `ClosedRooms` on and off. The limit is 200,000 triangles.
6. The garden: harvest, do one piece wrong, close it halfway, and come back the next day. Try it with a full storage and before breakfast is sold.
7. Be hit by a motorbike, by day and at 22.00. Is the way to the clinic friendly and not annoying? The owner stands on the pavement, the camera is calm, and a second hit follows only after 20 seconds.
8. The clinic's sign is readable and no pole stands in front of it. Its window is lit in the evening, and it is dry under its roof.
9. Pictures at 12.00, 20.00 and in rain: garden, well, clinic and a closed barrier.
10. Walk along the pavement straight at the north post of both gateways, a little to its street side. The owner slides around it and never gets stuck. In 66d9f43 the flat post stopped a delivery to the pink house.

## Round three, second part: old vehicles, lighter pictures, darker puddles
27 December 2026, on top of village round 2. **Written, not yet run in Unity.** Expected: Edit 534, Play 234. Outside Unity everything compiles and all 534 Edit tests passed.

- **Before the first star** the street is earth with old asphalt patches, and old motorbikes, bicycles, oplets, pickups and lorries drive on it. A vehicle changes its look only while nobody sees it (`EarlyMesh.cs`).
- **Fewer triangles.** The rain version of 27 December, 3 AM, drew up to 231,172 with eight full rooms, rain and seven people outside. The limit is 200,000. Each person now has a simple shape of 700 triangles for the shadow, guests who sit or sleep lose what the camera never sees, small dishes have no shadow, and a raindrop is one triangle. Estimated for that same moment: about 200,000 without `ClosedRooms` and without the dinner savings, and clearly less with them. **These are estimates, only the count in Unity decides.**
- **Puddles at night** mirror a dark sky and only real lamps, not the pale light around the owner. By day they are the same.
- After a hit a motorbike can drive on. People who walk change their lane for someone who stands in the way.

**Commit with the scene,** each with its .meta: in `Art/Placeholder` `Early street`, `Early motorbike delivery`, `Early truck`, `Early pickup`, `Simple shadows` and `Seen sides`; in `Art/Lighting` `Early passing motorbike`, `Early passing bicycle`, `Early passing oplet` and `Rain drops`. `Rain shape` isn't used any more.

**By hand**
1. Build Neighbourhood twice, the second changes nothing.
2. Triangles with the phone's settings at 1920x1080, eight full rooms, rain, 20.40 to 21.15, usual camera at the gate, with several people outside: at least eight readings, the highest counts. Also with `ClosedRooms` off. `Hotel Juragan > Test > Count triangles in the picture` names the largest things.
3. Shadows of people who stand, walk, sit and sleep look as before, near and far. Nobody has two shadows or none.
4. Look at a sitting and a sleeping guest from every side: no holes.
5. Puddles in heavy rain at 15.00, 20.00 and 21.00. At night they are dark, with a warm shine only near lamps.
6. A new game: earth street, old vehicles, no flicker where the patches lie. With the first star the asphalt appears, and no vehicle changes in the picture.
7. Raindrops and splashes look as before, also inside a room.

## The phone with pictures, and the toilet inside the fence
27 December 2026, joined with round three, second part. **Written, not yet run in Unity.** Expected for everything together: Edit 535, Play 246. Outside Unity everything compiles and all 535 Edit tests passed.

- **The phone:** 92 pictures, large cards where the player chooses something, bars, and colours: green is good, yellow warns, red is a problem, grey with a padlock opens later, and a coral button asks for a second tap. A red "!" on Kamar and Ulasan. The button "Peta" opens the map of the village.
- **The toilet** stands in the front west corner inside the fence. Simple brick before the first star, Jiliani's model from then on. The breakfast table moved a little to the east.
- **Sunday:** people set out early, begin together and go on after a push. This was the test that failed on 665a24f.
- **On the pavement:** the first yard lamp stands against the fence, and the road sign hangs above people's heads.
- "Safe area" stays in the list of kept changes. David moved it by hand on 22 December, commit 528a053 kept that on purpose, and nothing else is skipped because of it.

**By hand**
1. Build Neighbourhood twice, the second changes nothing. Apart from "Safe area", nothing may be kept because of a change by hand.
2. Every app of the phone: each line or card has its picture, no word is cut off or tiny, and the colours fit. Also Bank, Hias, "Atur perabot", ordering soap, a trouble and a booking.
3. Let soap run out: yellow first, then red, with an empty bar. A broken fan puts "!" on Kamar.
4. "Peta": the drawing fills the page, the owner's mark is right, and "Kembali" goes back. Hias, Peta and Tutup stand together below the apps.
5. The toilet with no star, one star and three: by day and at 20.00, from the street and from the daybed. A guest walks in, uses it and comes out again. The owner can walk around it and repair it.
6. The large breakfast display and the gate: people reach both. The tap, the daybed and the cat keep clear of the toilet.
7. An older save with four rooms: nothing of the old toilet is left beside the warung, and nobody starts inside a wall.
8. The sign "Toilet" on the fence, the jasmine and the bougainvillea don't cover each other.
9. Sunday 06.00: people begin together. Walk into one of them, and they go on.
10. Buy the lamps and the road sign: nobody on the pavement walks through them.

## Round three, third part: repairs, lighter shadows, simpler things
27 December 2026, on top of everything above. **Written, not yet run in Unity.** Expected for everything together: Edit 535, Play 254 (the newest results are in SESSION_HANDOFF.md). Outside Unity everything compiles and all 535 Edit tests passed.

**The failures of 66d9f43**
- `AMoveShowsAndEndsByItsTime`: a small fault of the game. For a frame a person already stood in the picture, but still had the long bounds of a sleeper. That shows on a fast computer. A move now ends as soon as nothing of it is left in the picture.
- `SomeoneWhoRunsInFrontGetsASmallPushOnce`: a fault of the game, repaired since 9257dc8. The owner was pushed 90 cm, but the motorbike waits for 93 cm, so it never drove on. Now it is 105 cm.
- `TheGroundKeepsItsKinds…`: a fault of the test, repaired since 9257dc8. It asked before the camera had followed the owner.
- `TheListOfStreetsFitsTogether`: a fault of the test. Two strips share one edge, and their numbers differed in the last digit.

**Repaired after a review of all new parts together**
- After a hit the owner woke up inside the post of the gateway. The place is now beside it, in front of Bidan Rini.
- Rain fell through the houses on the path behind the hotel.
- The old bicycle could come in the rain.
- Tests of the path began without the star they asked for, and one checked nothing.

**New**
- Before the first star: the house of Pak RT with woven walls, Bu Sri's plank sign and clay jar, a bamboo rack and basket, a bamboo spout, Sari's wooden bucket, wooden poles with enamel lamps. Together 544 triangles more.
- Houses, street things, pots and parked vehicles have simple shadows. Estimated saving about 27,000 triangles at the gate. The furthest trees have round tops.

**Commit with the scene,** each with its .meta, in `Art/Placeholder`: `Early house`, `Early warung`, `Early rack`, `Early spout`, `Early cleaning`, `Early poles`, `Village shadows`, `Thing shadows` and the four meshes that end in `far, round` or `far with garden, round`.

**Run these tests first:** PavementTest, VehicleTest, WalkLookTest, PathBehindTest, RainLookTest, EarlyLookTest, LighterShapesTest, JoinedPartsTest.

**By hand**
1. Count the triangles as in the part above. Expected well below 200,000, also with `ClosedRooms` off.
2. Shadows of houses, trees, fences, parked vehicles and pots at 8.00, 12.00, 17.30 and 20.00: no dark patches on the things themselves. A house that fades keeps its shadow.
3. Bu Sri's sign before the first star: the words don't flicker from far away. The rack doesn't flicker against the old shelf.
4. At 20.00 walk along the path behind the hotel. When a house fades, does light from its windows stay in the air? This is a guess from the code and isn't repaired.
5. Be hit by a motorbike by day and at 22.00: the owner stands free beside the post.
6. In rain the porches behind the hotel are dry.
