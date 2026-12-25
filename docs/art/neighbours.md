# The neighbours (T-31): Pak RT, Bu Sri and Sari

[All three from every side](neighbours.svg)

They follow the approved drawings from pull request 7, with simpler shapes. **Not tested in Unity.**

| | `Character_PakRT_01` | `Character_BuSri_01` | `Character_Sari_01` |
|---|---|---|---|
| Role | Neighbourhood head | Runs the warung | Offers to help |
| Clothes | Blue shirt with cream dots, dark trousers | Red blouse with white flowers, long brown skirt | Yellow top, green trousers |
| Face | Half-rim glasses, strong eyebrows | Eyes closed in a smile, pink cheeks | Round glasses, small smile |
| Easy to spot from behind and above | Dots, and hair combed back | Flowers, and a short bob | Pink headscarf |
| Triangles (limit 5,000) | 3,848 | 3,388 | 3,548 |
| Height | 1.69 m | 1.54 m | 1.53 m |

Each has 1 material and one 512 px picture. The dots and flowers are in that picture, so they add no triangles. Feet are at the origin, the face looks to the front view and the arms are away from the body. There are no bones yet.

Feet, knees, elbows and hands are built in the same places as on the owner. Bu Sri is then made 6% smaller and Sari 5%, so they should be able to share animations. Bu Sri's skirt has extra rings at the knees, and it will need its own movement when she walks.

`ArtSource/Characters/character_neighbours.py` builds all three with the tools in `character_owner.py`, beside it:

`blender --background --factory-startup --python ArtSource/Characters/character_neighbours.py -- <folder>`

The `.fbx` files were checked by importing them back into Blender: right size, one material, no holes. They are left out for now, as the task asks.
