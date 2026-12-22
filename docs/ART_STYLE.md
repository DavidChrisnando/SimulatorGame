# Art style

Simple, colourful, low-poly 3D that is recognisably Indonesian. Clear shapes matter more than detail, because the game is played on small screens.

## Look by hotel stage
| Stage | Feeling |
|---|---|
| Penginapan | Faded paint, mixed old furniture, kipas angin, a bare bulb, a handwritten sign |
| Melati and budget | Clean, matching basics, first AC, a printed sign |
| Standard and above | Coordinated colours, warm lighting, a proper lobby |

Each upgrade must be visible from the player's eye level.

## Local details to use
Warung next door, es teh manis, instant noodles, mandi gayung, token listrik meter, galon air, motorcycles, local signs, tiled floors, roof tiles, and Mudik and Lebaran decorations. Use invented brands on signs and packaging.

## Budgets
Starting guesses, to be corrected after the first test on a real phone.

| Item | Limit |
|---|---|
| Small prop | 500 triangles |
| Furniture | 1,500 triangles |
| Character | 5,000 triangles |
| Texture | 512 px normally, 1024 px for shared texture sheets |
| Materials per object | 1 where possible, 2 at most |

Avoid photorealism, heavy particles, transparent layers and many real-time lights.

## Making models
- 1 Unity unit = 1 metre. A door is about 2 m high.
- Put the pivot at the base centre. For doors, put it at the hinge.
- Export FBX from Blender into `Assets/_Game/Art`. Keep `.blend` files in `ArtSource/` at the repository root, because Unity needs Blender installed to import them.
- Name files `Category_Item_Variant`, such as `Furniture_Bed_Old`.

## Still to decide
Colour palette, character proportions, logo and interface style. David's partner leads these.
