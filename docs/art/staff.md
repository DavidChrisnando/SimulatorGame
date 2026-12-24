# The staff (T-33): Dimas and Pak Joko

[Both from every side](staff.svg)

The two people the player can hire. David and Jiliani chose the designs together. **Not tested in Unity.**

| | `Character_Dimas_01` | `Character_Dimas_02` | `Character_PakJoko_01` |
|---|---|---|---|
| Who | Dimas, the receptionist | Dimas, a later upgrade | Pak Joko, the technician |
| Clothes | Green and gold batik shirt, white name badge, dark trousers | Green waistcoat with gold buttons, white shirt, coral bow tie | Blue overalls over an orange shirt |
| Head | Neat hair, combed to one side | The same hair with a round bellboy cap | Orange cap, grey hair and moustache |
| Easy to spot from behind and above | Batik on the whole shirt | Cap and waistcoat | Cap, and a tool belt with a hammer and a wrench |
| Triangles (limit 5,000) | 2,948 | 3,260 | 3,308 |
| Height | 1.67 m | 1.71 m with the cap | 1.67 m with the cap |

Each has 1 material and one 512 px picture, which also holds the batik, the waistcoat and the overalls. Feet are at the origin, the face looks to the front view and the arms are away from the body. There are no bones yet. Feet, knees, elbows and hands are built in the same places as on the owner, and both looks of Dimas have the same body, so the game can swap one for the other.

`ArtSource/Characters/character_staff.py` builds all three with the tools in `character_owner.py` and `character_neighbours.py`, beside it:

`blender --background --factory-startup --python ArtSource/Characters/character_staff.py -- <folder>`

The `.fbx` files were checked by importing them back into Blender: right size, one material, no holes. They are left out for now, as the task asks.

## Question for David
When does Dimas get his uniform? For example with a hotel star, or when the player pays for it.
