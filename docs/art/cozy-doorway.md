# A cosy doorway for Kamar 1

[Evening before, evening with all three, noon with all three](cozy-doorway.svg)

This answers the brief in PR 15. The room keeps its approved design from PR 6. Three small pieces are new, and Jiliani chose to keep all three. **These are Blender pictures. Nothing has been exported or tested in Unity.**

| Piece | Size, width x depth x height | Triangles | Materials | Pivot | Place in the picture, in Blender metres |
|---|---|---|---|---|---|
| `Prop_PorchLantern_01` | 0.18 x 0.18 x 0.33 m | 304 | `Perunggu Tua` `#4B382B`, `Kaca Susu` `#FFF0CC` | Wall mount, on the wall | (-0.78, -1.95, 1.62), left of the door |
| `Prop_TerracePot_01` | 0.57 x 0.55 x 0.60 m with leaves, pot 0.37 m wide | 476 | `Genteng` `#B5573A`, `Hijau Botol` `#3F7D5E` | Middle of the base | (-1.50, -2.30, 0.02) |
| `Prop_DoorMat_01` | 0.72 x 0.42 x 0.015 m | 168 | `Kasur Lama` `#CFC3A6`, `Kayu Tua` `#8A5E3C` | Middle of the base | (0, -2.22, 0.02) |

As in Kamar 1, the door side faces Y minus in Blender. No piece has a texture, a collider or a script. The frosted bulb is its own material, so Unity can switch its glow on and off. No light is painted into the colours.

The pictures use the angle of the game's camera, 38 degrees down, but closer. The evening light is only a suggestion.

`ArtSource/Props/cozy_doorway.py` builds the pieces and the pictures. It needs `kamar_01.py` from PR 6, and optionally an owner from PR 8 for scale.

## For David
1. The brief suggests the lantern near 1.8 m. It hangs at 1.62 m here, so that the roof doesn't cover it from the camera's angle. Is that all right in the game?
2. The mat lies 2 cm above the ground, on the terrace. Please check that height before the export, because the game's terrace has different floors.
3. The lantern has to disappear together with the front wall.
