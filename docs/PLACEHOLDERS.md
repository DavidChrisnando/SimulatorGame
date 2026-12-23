# Placeholders to replace with real models

For the partner and their Claude. Everything in the game is made of simple boxes, cylinders and balls for now, built by **Hotel Juragan > Build Neighbourhood**. A better model can take the place of each one without changing any script. The look is the partner's choice; ART_STYLE.md has the style and the export steps.

## How to replace one
1. Export the model as FBX to `Assets/_Game/Art/` and make a prefab of it. One Unity unit is one metre, and forward (the side with the door or the front) is Z minus, towards the street.
2. In the Neighbourhood scene find the object by the name in the table. Keep that object, because scripts switch it on and off.
3. Put the prefab inside it, at position 0, 0, 0. Then switch off the placeholder parts inside it (untick them). Don't delete or rename them.
4. If the placeholder parts had a collider that people walk around, add a simple Box Collider of the same size to the prefab.
5. Press Play and look at it from close by and from far away. Then run Build Neighbourhood once: your changes must still be there. It only updates objects that nobody changed by hand.

Do this together with David's side, because the scene has one owner at a time (PROJECT_RULES.md).

**Materials:** URP Simple Lit, one shared texture or flat colours, and at most two materials for each model. **Triangles:** about 300 for small things, 1.500 for a room or a person.

## The rooms
Every room is 4 by 4 metres. The origin of `Kamar N` is the middle of its floor.
| Object | What it is | Size in metres | Pivot |
|---|---|---|---|
| `Kamar N walls` | Side and back walls. Hides when it blocks the camera | 3.9 x 3.9, 2.5 high | Middle of the floor |
| `Kamar N roof and front` | Front wall, door and roof. Hides while the owner stands on the terrace | Door 1 x 2.1 in the middle, roof 3.96 x 4.6 | Middle of the floor |
| `Kamar N foundation`, `Kamar N bare walls` | The first two building steps | 3.9 x 3.9 | Middle of the floor |
| `Kamar N scaffolding` | While the workers are busy | 3.8 x 3.8, 2.8 high | Middle of the floor |
| `Kamar N old mattress`, `Kamar N new mattress` | Thin and thick mattress on the bed | 1.4 x 2 and 1.48 x 2.08 | Base centre |
| `Kamar N fan` | Standing fan. The part named `blades` turns | 0.75 wide, 1.5 high | Base centre |
| `Kamar N AC`, `Kamar N AC machine` | Inside on the back wall, and outside beside the door | About 1 x 0.3 x 0.25 | Centre |
| `Kamar N bathroom` | Shower, toilet and a door, in the corner beside the room's door. Low walls, so the camera sees inside | 1.3 x 1.4, walls 1.3 high | Middle of its floor |
| `Kamar N water tank` | Tank on the roof, so the street sees that there is a bathroom | 0.9 x 0.9, 1 high | Base centre |

## Around the rooms
| Object | What it is | Size in metres |
|---|---|---|
| `Stairs` | Ten steps with handrails, rising north. Keep `Stairs slope` and the `wall` objects: people walk on and between them | 1.4 wide, 3.6 long, 2.85 high | Its pieces have scene positions |
| `Upper floor` | Slab, gallery and rails above Kamar 1 and 2, with Kamar 5 and 6 in it. Keep the `wall` objects of the rails | 8 x 5.85, top at 2.85, rails 0.9 high | On the floor, at x 0, z 0 |
| `Receptionist`, `Technician` | Dimas behind the reception table, and Pak Joko with his toolbox. The same body as a guest | 0.55 wide, 1.8 high | On the floor, between the feet |
| `Upstairs columns`, `Upstairs beams` | The stronger building. The beams disappear under the floor | Columns 0.2 x 0.2, 2.65 high | Scene positions |
| `Star 2 look` | Red carpet behind the gate and two palms in golden pots | Carpet 1.4 x 2.5 | At the gate, on the ground |
| `Side land open`, `West land open` | Fences of the land for Kamar 3 and Kamar 4 | Fence 0.9 high |
| `West land sign`, `Sale sign` | TANAH DIJUAL | Board 1.9 x 1.1 and 2.6 x 1.4 |
| `Canopy`, `Breakfast display`, `Storage`, `Toilet`, `Reception` | The furniture and small buildings in the yard | See the object |
| `Owner`, `Sari`, `Pak RT`, the guests | A capsule with a head. The guest's shirt changes colour, so keep it a separate material | 1.8 high |
