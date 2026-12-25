# The modern room (T-30)

A later upgrade that players earn. The simple Kamar 1 stays the starting room. **Not tested in Unity.**

- Model: `ArtSource/Rooms/Kamar_Modern_01.blend`, built by `kamar_modern_01.py` beside it. Picture: `modern-room.png` in this folder.
- The room has the size of Kamar 1, 3.9 x 3.9 x 2.5 m, with the door opening and the bed in the same place.
- 1 unit is 1 metre and every scale is 1. Furniture and props have their pivot at the base centre and face the front view.

| Object | Size, width x depth x height (m) | Triangles | Materials |
|---|---|---|---|
| `Room_Walls_Modern` | 3.90 x 3.90 x 2.50 | 36 | 1 |
| `Room_Floor_Modern` | 3.88 x 3.88 x 0.05 | 168 | 2 |
| `Room_WallPanel_Modern` | 1.76 x 0.05 x 1.62 | 204 | 2 |
| `Room_Window_Modern` | 1.34 x 0.06 x 0.96 | 72 | 2 |
| `Furniture_Bed_Modern` | 1.60 x 2.18 x 1.01 | 488 | 2 |
| `Furniture_Bedding_Modern` | 1.56 x 2.10 x 0.49 | 780 | 2 |
| `Furniture_Bedside_Modern` | 0.36 x 0.35 x 0.44 | 104 | 2 |
| `Furniture_Armchair_01` | 0.65 x 0.59 x 0.84 | 620 | 2 |
| `Prop_Lamp_Modern` | 0.21 x 0.21 x 0.33 | 240 | 2 |
| `Prop_Curtains_Modern` | 1.60 x 0.05 x 1.64 | 276 | 2 |
| `Prop_Rug_Modern` | 1.44 x 1.44 x 0.02 | 216 | 2 |
| `Prop_Plant_Modern` | 0.66 x 0.72 x 0.99 | 368 | 2 |

## Added to David's list
| Object | Size (m) | Triangles | Materials | Why |
|---|---|---|---|---|
| `Prop_AC_Modern` | 1.10 x 0.25 x 0.32 | 144 | 2 | The room has an AC. It hangs above the window, from 1.76 m, close to the place of the AC in the game. The game can also use its own AC. |
| `Room_WallLight_Modern` | 1.76 x 0.05 x 0.04 | 12 | 1 | The light above the wall panel. Separate, because the panel already has two materials. |
| `Room_Front_Modern` | 3.70 x 0.10 x 2.50 | 36 | 1 | The front wall with the door opening. It is hidden in the picture, and there is no new door or roof. |

## Left out of David's list
`Prop_Purifier_01`: the partner chose to leave the air purifier out, because the room already has an AC. The plan gives it to players with the second star, so David needs to choose whether that reward is only the modern room.

## Good to know
- The tall white device in the first picture was a fan. It is gone, because the room has an AC.
- The material `Lampu` is a bright colour, not a light. In Unity it needs an emission colour.
- The armchair was also placed in a picture of the simple room, and it fits there.
