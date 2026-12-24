# The hotel owner (T-16)

[Both owners from every side](owner.svg) · [the choosing screen](owner-choice.svg)

The player chooses a girl or a boy at the start of a new game. Both are young adults who start a small guesthouse on the family's land, in matching maroon, white, coral and gold.

| | Girl, `Character_Owner_01` | Boy, `Character_Owner_02` |
|---|---|---|
| Clothes | Knee-length maroon dress with a gold kawung batik pattern, puffed sleeves, white collar, coral belt, dark shoes with a small heel | Maroon long-sleeved blazer, open-necked white shirt, dark blue trousers, brown shoes |
| Build | | Slightly wider shoulders, soft round face, fuller eyebrows, no rosy cheeks |
| Hair | Middle parting, up in a konde with a gold hairpin (Jiliani's choice) | Short sides, brushed up at the front, sideburns |
| Easy to spot from behind and above | Coral flowers beside the konde, coral belt | Coral head cloth (iket) tied at the back |
| Triangles (limit 5,000) | 4,988 | 4,628 |
| Height | 1.64 m | 1.66 m |

Each has 1 material. Both use the same 512 px picture, `Character_Owner_Palette.png`, with the colours and the batik pattern. Feet are at the origin and the face looks to the front view. The feet, knees, elbows and hands are in the same places, so both can share the same animations. The skirt needs a check when walking is added, so the legs don't poke through. There are no bones yet. The arms are away from the body, and the knees and elbows have an extra ring so they can bend later.

The trousers, shirt, coral and gold come from the T-11 palette. The maroon, skin, hair and shoe colours are new.

[owner-choice.svg](owner-choice.svg) is a sketch of the choosing screen. Its words: **Kamu mau jadi siapa?**, **Perempuan**, **Laki-laki**, **Kembali**, **Mulai**.

## Status
`ArtSource/Characters/character_owner.py` builds both and saves a `.blend`, an `.fbx` and the shared picture:

`blender --background --python ArtSource/Characters/character_owner.py -- <folder>`

Jiliani has approved the look. The model files themselves are not in Git yet, because they need Git LFS, which was blocked where they were made. Both FBX files were checked by importing them back into Blender: right size, one material, no holes. **Nothing has been tested in Unity yet.** That waits until `Assets/_Game` is on `main`.

## Questions for David
- Can the player choose a girl or a boy when starting a new game? GAME_DESIGN.md already expects a choice of character one day. Which version should it be in?
- Can the player change it later?
