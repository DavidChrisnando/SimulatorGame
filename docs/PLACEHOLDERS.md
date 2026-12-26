# Placeholders to replace with real models

For the partner and their Claude. The people, the furniture, the bathroom and the breakfast displays are Jiliani's models now. Much of the rest is still made of simple boxes, cylinders and balls, built by **Hotel Juragan > Build Neighbourhood**. A better model can take the place of each one without changing any script. The look is the partner's choice; ART_STYLE.md has the style and the export steps.

## Two ways to change the look
**Only a colour:** open the material in `Assets/_Game/Art/Placeholder/` and change its Base Map colour. Everything with that material changes with it, now and later. This is the quickest way to give the whole game your palette. The list is at the end of this page.

**A real model:** follow the steps below.

## How to replace one
1. Export the model as FBX to `Assets/_Game/Art/<Category>/`, with the settings in ART_STYLE.md.
2. Drag the FBX into an empty prefab: right-click in that folder, **Create > Prefab**, open it and put the model in at position 0, 0, 0. Give it your materials there.
3. In the Neighbourhood scene find the object by the name in the tables (type the name in the Hierarchy's search box). Keep that object, because scripts switch it on and off.
4. Put the prefab inside it, at position 0, 0, 0. Then switch off the placeholder parts inside it (untick them). They stay off in the game too. Don't delete or rename them.
5. If people have to walk around the placeholder, it has a collider. Then add one simple Box Collider of about the same size to the prefab. Everything marked "flat" or "no collider" must not get one.
6. Press Play and look at it from close by and from far away. Then run Build Neighbourhood once: your changes must still be there. It only updates objects that nobody changed by hand.

Do this together with David's side, because the scene has one owner at a time (PROJECT_RULES.md). Making the models and prefabs needs no turn: do that whenever you like, on your own branch.

**Why the parts look different in the Hierarchy while playing:** the game joins parts with the same material when it starts, to draw less, and names the result `Joined Wood` and so on. After Stop everything is separate again. Always change things while the game is stopped.

## Models already in the game's files
Jiliani's Kamar 1 is in `Assets/_Game/Art/Rooms/`, made from `Kamar_01.blend` of pull request 6 (version 9451039, the same file as in a878a29) with `ArtSource/Export/export_kamar_01.py`. Build Neighbourhood puts them in every room by itself and hides the simple shapes, so the steps above aren't needed for these.
- The walls keep their simple shape, which is the same as Jiliani's. Cream (`Wall`) is now their usual colour, and the old mint is a paint in Hias. The cream paint is no longer for sale, but a hotel that has it keeps it.
- The back window stands further east than in Jiliani's room, so headboards don't cover it. The chair stands at the second marked place until the player puts furniture there. Sandals lie at the door while the room has a guest.
- Both owners are in `Assets/_Game/Art/Characters/`, made from pull request 8 (version 9beb8c6) with `ArtSource/Export/export_characters.py`. The two portraits for the choice screen were rendered from the same models. All colours come from the material `Owner colours`.
- The other people, the bathroom, the breakfast displays with their dishes, the spring bed and the doorway pieces come from pull request 17. Guests are `Character_Guest_01` (men) and `Character_Guest_02` (women), with `_Room`, `_Sit` and `_Sleep` for the other poses and `_Look_1` to `_Look_4` for the clothes.
- The faces on the phone and in conversations are one picture, `Art/UI/Portraits.png`, made from the models with `ArtSource/Characters/portraits.py`. Run it again when a person changes.
- The modern room comes from pull request 10 with `ArtSource/Export/export_kamar_modern.py`. Its walls, front and AC are not used, because the game's own walls can be painted. The last free square of the colour picture is now in four parts, so a new colour needs a larger picture.
- New furniture with several colours: `ArtSource/Export/share_colours.py` gives it the shared colour picture. Without that step its colours are wrong and Unity shows a warning.
- After a change in the .blend, run the script again. The files keep their names, so every room follows.
- All colours of the room models are in one small picture, `Room_Palette.png`, so a phone draws each model once. The export script makes it from the materials in the .blend. Only the walls and the roof tiles keep their own materials, `Wall` and `Roof`.
- Without the files a newly built scene keeps the simple shapes. To take the models out of a scene that has them, take the files out first, then empty the lists `Models` and `Replaced` on each `Kamar N` and switch off the objects whose names contain `model`.
- **Direction:** furniture faces Z minus, as the table below says. People are different: they look along Z plus, because they walk that way.

## What every prefab needs
| | Rule |
|---|---|
| Scale | 1 Unity unit is 1 metre. Position 0, 0, 0, rotation 0, 0, 0 and scale 1, 1, 1 on the prefab's top object |
| Direction | The front, such as the side with the door, faces Z minus: towards the street |
| Pivot | On the floor, in the middle of the base, unless a table says otherwise |
| Materials | URP Simple Lit, one shared texture sheet or flat colours, at most two for each model. No transparency |
| Triangles | About 300 for small things, 1.500 for furniture and a room, up to 5.000 for a person. ART_STYLE.md has the limits |
| Colliders | Only simple boxes. Never a Mesh Collider |
| Scripts, lights, cameras | None. The game adds what it needs |
| Fast on a phone | Use one material for as much of a model as you can. Turn on Read/Write in the import settings of a model that is used many times, such as a flower pot, because then the game can join the copies |
| Parts that move or change | A separate object with its own pivot: a fan's blades turn around their middle, a lamp's bulb is apart from its post, and a guest's shirt has its own material |

## Where to start
What the player sees most comes first. Each step already looks better on its own.
1. **People:** done.
2. **A room:** done, apart from the simple shape of the walls.
3. **The gate and reception:** `Business sign`, `Reception`, the fences.
4. **The yard:** `Canopy`, `Storage`. The breakfast display and the toilet are done.
5. **Upstairs:** `Stairs`, `Upper floor`.
6. **Decoration:** three styles for each of the eight places. This is where the most taste is needed.
7. **The street:** warung, Pak RT's house, gapura, vehicles.

## The rooms
Every room is 4 by 4 metres. The origin of `Kamar N` is the middle of its floor.
| Object | What it is | Size in metres | Pivot |
|---|---|---|---|
| `Kamar N walls` | Side and back walls. Hides when it blocks the camera | 3.9 x 3.9, 2.5 high | Middle of the floor |
| `Kamar N roof and front` | Front wall, door and roof. Hides while the owner stands on the terrace | Door 1 x 2.1 in the middle, roof 3.96 x 4.6 | Middle of the floor |
| `Kamar N foundation`, `Kamar N bare walls` | The first two building steps | 3.9 x 3.9 | Middle of the floor |
| `Kamar N scaffolding` | While the workers are busy | 3.8 x 3.8, 2.8 high | Middle of the floor |
| `Kamar N old mattress`, `Kamar N new mattress` | Thin and thick mattress on the bed | 1.4 x 2 and 1.48 x 2.08 | Base centre |
| `Kamar N spring bed` | Mattress, pillow, green blanket and headboard, on the same `Kamar N bed` | 1.6 x 2.2, headboard to 1.15 above the floor | Middle of the bed, 0.4 above the floor |
| `Kamar N premium bed` | Only without the modern room (`Furniture_Bed_Modern`): red and gold, two pillows, high headboard, a small table with a lamp | Bed 1.86 x 2.2, table to 1.23 beside it, headboard to 1.62 above the floor | Middle of the bed, 0.4 above the floor |
| `Kamar N fan` | Standing fan. The part named `blades` turns | 0.75 wide, 1.5 high | Base centre |
| `Kamar N AC`, `Kamar N AC machine` | Inside on the back wall, and outside beside the door | About 1 x 0.3 x 0.25 | Centre |
| `Kamar N bathroom` | Shower, toilet and a door, in the corner beside the room's door. Low walls, so the camera sees inside | 1.3 x 1.4, walls 1.3 high | Middle of its floor |
| `Kamar N water tank` | Tank on the roof, so the street sees that there is a bathroom | 0.9 x 0.9, 1 high | Base centre |

## Around the rooms
| Object | What it is | Size in metres | Pivot |
|---|---|---|---|
| `Stairs` | Ten steps with handrails, rising north. Keep `Stairs slope` and the `wall` objects: people walk on and between them | 1.4 wide, 3.6 long, 2.85 high | Its pieces have scene positions |
| `Upper floor` | Slab, gallery and rails above Kamar 1 and 2, with Kamar 5 and 6 in it. Keep the `wall` objects of the rails | 8 x 5.85, top at 2.85, rails 0.9 high | On the floor, at x 0, z 0 |
| `Upstairs columns`, `Upstairs beams` | The stronger building. The beams disappear under the floor | Columns 0.2 x 0.2, 2.65 high | Scene positions |
| `Long floor` | The same floor above Kamar 3 and 4, with Kamar 7 and 8. Keep the `wall` objects of the rails | 8 x 5.85, from x -14 to -6 | On the upper floor, at x 0, z 0 |
| `Restaurant level 1` | Gerobak Makan: counter, pot, plates, striped roof and a cook. The counter needs a box collider. The word on the board is a text of the game | 2.9 x 1.5, 2.7 high | Middle, on the ground |
| `Restaurant level 2` | Two tables with stools under the terrace roof. The tables need a collider | Table 0.85 x 0.6, 0.73 high, stools 0.4 high | Of `Restaurant place`, 3.3 behind the tables |
| `Restaurant level 3` | Big sign (the game hides `Restaurant board` with its words then), five lanterns and a fridge. Everything in `Restaurant lanterns` lights up in the evening | Sign 3.4 x 0.8, 3 above the ground | Of `Restaurant place` |
| `Restaurant diners 1` to `3` | Two people for each level, there from 18.00 to 20.00. No collider | As a guest | On the floor, between the feet |
| `Star 3 look` | Chosen in Hias (Meja resepsionis). Dark desk around the reception table, a wall with keys and RESEPSI, a bell and flowers. The wall needs a collider | Desk 2.1 x 0.86, wall 2.4 wide and 2.1 high, 1.35 behind the desk | Middle of the table, on the ground |
| `Star 2 look` | Chosen in Hias (Gerbang). Red carpet behind the gate and two palms in golden pots. No collider | Carpet 1.4 x 2.5 | At the gate, on the ground |
| `Reception` | Table with the guest book | 1.8 x 0.7, 0.9 high | Middle of the table, on the ground |
| `Breakfast display` | Table with a shelf. Keep the eight `Breakfast portion` objects, because the game hides each one that is sold | 2 x 0.8, 1.3 high | Middle of the table, on the ground |
| `Canopy` | Roof on four posts with a bench. The front is the high side | 3.2 x 2.6, 2.6 high | Middle, on the ground |
| `Storage` | Shelf, washing machine and basket. Keep the `Clean sheet` and `Dirty sheet` objects and the `drum`, which turns | 2.2 x 0.5, 1.4 high | Middle, against the wall |
| `Toilet` | Until the first star: a brick bathroom of simple parts (`Toilet simple look`), door in the east. After it: the model from pull request 17 | 2.5 x 2.7, walls 1.95 high | Middle of its floor |
| `Business sign` | The gate with the hotel's name. The name is a text of the game, so leave the board empty | 3.6 wide, board 0.8 high, 2.4 above the ground | Middle of the opening |
| `Plot` fences, `Side land open`, `West land open` | Fences around the land | 0.9 high, 0.12 thick | Scene positions |
| `West land sign` | TANAH DIJUAL. The words are a text of the game | Board 1.9 x 1.1 | Foot of the post |

## The street
Placeholders in the existing game colours and close to Jiliani's palette. They are two meshes, made by `StreetShapes.cs`: `Street ground model` (flat) and `Street things model` (everything that stands), both with the material `Street colours`. It takes its colours from `Art/Placeholder/Street picture.asset`, one pixel for each. After a change in the code, delete `Street ground.asset`, `Street things.asset` and the picture, then run Build Neighbourhood. To put in a real model, switch off the whole mesh or ask David's side to take that piece out of the code. No colliders, nothing taller than 1.7 m south of the street, and only grass lower than 11 cm where people walk.
| Piece | What it is | Size in metres | Where (x, z) |
|---|---|---|---|
| Road wear | Darker edges, wheel tracks, eight square repairs, cracks, dust on the south edge | Repairs about 1 to 2 x 1 | The whole street |
| Selokan | Open gutter with concrete lips, and slab bridges | 0.44 wide. Bridge at the gate 3.4 long | z 2.74 |
| Bamboo fence | Posts and two rails, in six parts | 0.5 high | z -3.35 |
| Hedges and grass | Clumps of different sizes, tufts, flowers | Clumps 0.4 to 0.75 wide | z -2.9 to -7 |
| Paint tins | Eight tins with a plant | 0.25 high, plant to 0.45 | z -3.05 |
| Banana plants | Nine | About 1.5 high | z -4.3 to -6.2 |
| Papaya | Three | 1.5 high | z -4.3 to -4.8 |
| Pos ronda | Floor, four posts, tile roof, kentongan | Floor 1.6 x 1.1, 1.6 high | -8.2, -4.4 |
| Bench | Bamboo with a back | 1.5 x 0.4, 0.7 high | 12.2, -3.9 |
| Umbul-umbul | Three small banners | 1.55 high | 7.7 to 9.4, -3.65 |
| Electricity poles | With wires, and a lamp head that does not light on the east pole | 4.6 high | -17.6 and 17.6, 4.35 |

**Wind.** Leaves, flags and cloth of these models move a few centimetres. Each point keeps how far in the mesh (`Sway` in the shape code), and `CozyWind.hlsl` moves it. Older saved meshes get this at the next Build Neighbourhood. Imported models stand still. To let one move, give it a material of its own with `Wind` (`_Sway`) at about 0.03.

**Old vehicles and the earth road before the first star.** `VehicleShapes.Early.cs`, `TrafficShapes.Early.cs` and `StreetShapes.Early.cs` make them (`Early ...` in `Art/Placeholder` and `Art/Lighting`). The script `EarlyMesh` on a vehicle holds its old mesh, which uses the same material as the later one. A real model with a material of its own needs the old look as a mesh for that material too, or an empty `Early` field.

**Houses and vehicles.** `HouseShapes.cs` and `VehicleShapes.cs` make these models, all with the material `House colours` and the picture `House picture.asset`. After a change in the code, delete the model's `.asset` in `Art/Placeholder` (and the picture after a new colour), then run Build Neighbourhood. For a real model, give its mesh and material to the object in the first column. The old boxes that stop people are still there, but invisible: keep them.
| Object | What it is | Size in metres | Pivot |
|---|---|---|---|
| `House model` | Pak RT's house: tiled roof, porch, shutters, pots | Walls 6 x 6, roof 6.8 x 6.8, 4.4 high | Middle, on the ground |
| `Warung model` | Counter, shelves, tiled roof with a striped edge, bench. The board, words, pot and lamp are separate | Walls 6 x 3.2, roof 6.6 x 4.4, 4.1 high | 0.4 in front of the middle of the walls |
| `Restaurant cart model`, `Restaurant roof model` | Cart with wheels and an open case, and its striped cloth. Keep the pot under the steam, at -0.95, 1.27, -0.4 | 2.9 x 0.65, cloth 3.4 x 1.5, 2.6 high | As `Restaurant level 1` |
| `Gapura west model`, `Gapura east model` | Gate at each end of the street: two brick pillars in steps, an arch, pennants and small flags. Nothing hangs lower than 2.4, so the truck fits | Pillars 0.7 x 0.7, 4.5 high with the flags, 5.1 free between them | Middle of the street, on the ground |
| `Reception roof model` | Striped cloth on two bamboo posts. Its front edge stays north of 0.3 and above 2.7, so the camera sees the receptionist and the goal arrow | 2.5 x 1, 2.8 high | As `Reception` |
| `Parking N car model`, `Delivery car model` | Small car in four colours | 2.5 x 1.3, 1.45 high | Middle, on the ground. The front points to X minus |
| `Delivery truck model` | Box truck | 3.6 x 1.5, 1.95 high | The same |
| `Parking N motorbike M model`, `Delivery motorbike model` | Bebek. The courier's has a box | 1.9 x 0.7, 1.35 high | The same |

**The kampung around the hotel.** `KampungShapes.cs` places everything and `PlantShapes.cs` makes the plants. Under the object `Kampung` each side (north, west, east, south) has two meshes with the material `House colours`: `Kampung north model`, whose shadow comes from the simpler `Kampung north model shadow`, and `Kampung north far model` for flat and far things without one. `Kampung windows model` is the glass of all houses, lit from 18.00 to 23.00. After a change in the code, delete the `Kampung *.asset` files and `Village shadows.asset` in `Art/Placeholder` and run Build Neighbourhood. To put in a real model, David's side takes that piece out of the code.
| What | Where, x and z | Size in metres |
|---|---|---|
| Six neighbours' houses, limasan or pelana, with a porch | North -15.5, -1 and 13 at 26. West -30, 11.6. South -9.5 and 8.5 at -14.6 | Walls about 6.4 x 4.6, 4.3 high |
| Workshop (bengkel) | 28.8, 10.4 | 6 x 4.4, 4.1 high |
| Wells, water tank, washing, coops, vegetables, bricks, fences | Around the houses | Below 4.6 high |
| Trees, palms, bananas, bamboo, two rice fields | On all sides. A row of far trees at about 40 from the gate | Up to 8.8 high |
| Electricity | Nine poles that continue the two in `StreetShapes.cs`. Birds can sit on `WirePerches` | 4.6 high |

Nothing has a collider. Keep the rule of `MayBeHigh`: low near people, so nothing hides the owner.

## People
| Object | What it is | Size in metres | Pivot |
|---|---|---|---|
| `Owner` | The player | 1.8 high, 0.55 wide | On the floor, between the feet |
| `Kamar 1 place 1 furniture` and so on | The marked places in each room, three along the east wall. Each holds `desk`, `plant`, `wardrobe`, `television` and `fridge`. Keep the groups, the game shows and hides them | At most 0.5 deep and 0.85 wide | In every room, looking to the west |
| `Owner hands` | What the owner carries: `Carried towel`, `Carried paper` and `Carried dirty sheet`, three of each, and `Carried order`, the bag from the warung. Keep the objects, the game shows and hides them | About 0.3 | In front of the owner |
| `Bu Sri body` | Bu Sri at her warung | 1.6 high | In front of the warung |
| `Order customer 1` to `3` | Neighbours who wait for an order. Shown only while the owner carries theirs | 1.6 high | At Pak RT's house and at both ends of the street |
| `Storage paper`, `Storage soap`, `Storage towel` | Three of each on the shelf. The game shows as many rolls and soaps as there are; the towels always stay | About 0.2 | On the shelf |
| Guests, `Sari`, `Pak RT`, `Receptionist`, `Technician` | The same body in other clothes. The game changes the colour of a guest's shirt, so keep it a separate object with one material | 1.8 high, 0.55 wide | On the floor, between the feet |

They glide without a walking animation for now. The game doesn't play animations yet, so tell David's side before you make them. **Proposed names,** the same for every person: `Idle`, `Walk`, `Work` (cleaning and repairing), `Sleep`, `Talk`. Make `Idle` and `Walk` first, as loops, walking on the spot. All people share one skeleton, so one animation fits everyone.

**Proposed names of prefabs:** the name of the object in the tables without spaces, with a number for a variant, such as `Owner`, `GuestBody1`, `Room1Walls`, `BusinessSign2`.

## Icons
The game draws its own icons with simple shapes. To use yours, make a square white picture with a transparent background, about 128 x 128, and put it in `Assets/_Game/Data/IconSet` beside the name of the icon. The game gives it its colour. An empty place keeps the drawing. **Every icon needs its own shape,** because not everyone sees the difference between red and green.
| Names | Where |
|---|---|
| `Free`, `Occupied`, `Dirty`, `Working`, `Sheet`, `Broken`, `Request`, `Reserved`, `Building`, `Paper` | Signs above the doors |
| `Occupied`, `Review`, `Pause`, `North`, `Phone` | On the screen |

## Decoration (Hias)
Each place has three styles, and the group of a style is empty except for its look. Replace the inside of a group, and keep the group. All styles of one place need about the same size. The names the player reads are `decor.style` in Texts.txt, so they can follow your designs.
| Group in the scene | Styles now | Size in metres | Pivot |
|---|---|---|---|
| `Garden style 1`, `2`, `3` | Red flowers, yellow flowers, green hedge, in seven boxes on the front fence. No collider | Box 0.7 x 0.26, up to 0.5 high | Top of the fence, 0.9 above the ground |
| `Bench style 1`, `2`, `3` | Wood, white iron, bamboo. Needs a collider | 0.45 x 1.6, 0.9 high, back to the east | Middle of the seat, on the ground |
| `Lights style 1`, `2`, `3` | Garden lamps, red lanterns, bamboo torches, five of each. Everything in `Lights N bulbs` lights up in the evening, the rest does not. No collider | 0.4 wide, up to 1.8 high | Scene positions |
| `Terrace style 1`, `2`, `3` | Patterned tiles, wooden boards, stone. Flat, no collider | 7.4 x 1.6 before Kamar 1 and 2, and 3.24 x 2.64 under the canopy, 0.06 thick at most | Scene positions |
| `Road sign style 1`, `2`, `3` | Wooden, blue and red board. The words are a text of the game. No collider | Board 1.7 x 0.8, 2.1 high in all | Foot of the post |
| `Parking style 1`, `2`, `3` | Asphalt, red bricks, grass with stones. A car, two motorbikes and a sign with P. Nobody can walk there, so no collider | 2.3 x 8.2 | Middle, on the ground |
| `Decor paint` | Not a model: four materials `Wall cream`, `Wall mint`, `Wall blue` and `Wall pink` that take the place of `Wall`. **A new model with walls must use the material `Wall`,** or it won't be painted | | |
| `Kamar N window` | A window beside the door, with two curtains. The curtains must use the material `Curtain`, which changes to `Curtain cream` or `Curtain red`. No collider | 0.9 x 0.9, 0.1 deep | Middle of the lower edge |

## Materials
All of them are in `Assets/_Game/Art/Placeholder/`. Change the colour, but keep the names.
| Material | Used for |
|---|---|
| `Wall`, `Wall cream`, `Wall mint`, `Wall blue`, `Wall pink` | The hotel's walls and Pak RT's house |
| `Roof`, `Brick`, `Concrete`, `Floor`, `Tiles`, `Path`, `Soil`, `Ground`, `Asphalt` | Buildings and ground |
| `Wood`, `Bamboo`, `Metal`, `Gold`, `Sheet` | Furniture, posts and white things |
| `Accent` | The board with the hotel's name, the new mattress, doors of the bathrooms |
| `Lamp`, `Lantern`, `Torch`, and each with `lit` | Bulbs during the day and in the evening. The `lit` ones are Unlit, so they seem to glow |
| `Curtain`, `Flower red`, `Flower yellow`, `Leaves`, `Key tiles`, `Deck`, `Stone` | Decoration |
| `Skin`, `Guest shirt 1` to `4`, `Sari shirt`, `Sari headscarf`, `Pak RT white shirt` | People |
