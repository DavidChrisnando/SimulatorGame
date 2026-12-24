# The first guest (T-19): Mas Bagus

[Mas Bagus from every side](first-guest.svg)

A friendly young traveller with a backpack. He is the guest who asks for a lower price in the phone screens (T-15).

| | `Character_Guest_01` |
|---|---|
| Clothes | Open purple jacket with a collar, cream shirt, grey trousers, brown shoes |
| Face | Thick eyebrows, big round nose, small smile, no beard (Jiliani's choice) |
| Hair | Short black curls |
| Easy to spot from behind and above | Red backpack with a brown pocket, and the curls |
| Triangles (limit 5,000) | 4,692 |
| Height | 1.73 m |

He has 1 material and one 512 px picture with his colours. Feet are at the origin and the face looks to the front view. He is built like the owner and then made 4% taller, so their animations should be easy to share. The arms are away from the body, and there are no bones yet. The backpack is part of the same mesh.

## Status
`ArtSource/Characters/character_guest.py` builds him. It uses the tools in `character_owner.py`, beside it, and writes a `.blend`, an `.fbx` and the picture:

`blender --background --python ArtSource/Characters/character_guest.py -- <folder>`

Jiliani has approved the look. The FBX file was checked by importing it back into Blender: right size, one material, no holes. It will go into `Assets/_Game/Art/Characters/` once `Assets/_Game` is on `main`. **Nothing has been tested in Unity yet.**

## Questions for David
- Should the backpack be a separate object, so a guest can put it down in the room?
- Is one finished guest enough for the first version, or do you need a second one to go with him?
