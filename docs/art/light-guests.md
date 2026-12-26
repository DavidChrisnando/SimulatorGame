# Lighter sitting guests (T-44)

![Before and now, from the front, from behind, and at about the size of the game](light-guests.svg)

| Model | Before | Now |
|---|---|---|
| `Character_Guest_01_Sit` (Mas Bagus) | 4,204 triangles | 2,127 |
| `Character_Guest_02_Sit` (Mbak Nia) | 3,948 triangles | 2,122 |

- **What changed:** the head, hair, hands, sleeves and shoes have fewer sides, and what nobody can see from outside is left out. That is mostly skin under the hair and inside the clothes.
- **What stayed:** the pivot in the middle of the seat, the direction, the names, one material, and the places on the colour picture. The size is the same within 2 cm.
- The standing and sleeping guests are the same as before.
- The mesh is open on the inside, because the hidden parts are gone. The outside has no holes.

**For David**
- The game already leaves out hidden parts of sitting guests while it builds (`SeenPartOf`), so the saving in the game is smaller than the table shows. Measured in Blender with the same idea, 4,204 became about 2,500 to 2,800 there. New `.fbx` files are needed before the game uses these.
- Not tested in Unity.
- `character_guest_poses.py` builds both. Run it once as it is, and once with the word `woman`.
