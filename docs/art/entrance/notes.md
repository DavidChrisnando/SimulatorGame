# Hotel sign and reception desk (T-42)

![The sign at the entrance, and the desk close by](entrance.svg)

Jiliani chose the modern design (B) from three.

| Model | Objects | Triangles | Size (width x depth x height) | Colours |
|---|---|---|---|---|
| `Prop_HotelSign_01` | `Posts` | 220 | 3.58 x 0.24 x 2.4 m | Kayu Tua, Arang |
| | `Board` | 44 | 3.6 x 0.08 x 0.8 m | Papan |
| | `Frame` | 96 | 3.9 x 0.19 x 1.1 m | Emas Lembut |
| | `Lamps` | 224 | 3.17 x 0.16 x 0.23 m | Emas Lembut, Lampu |
| `Furniture_Reception_01` | one | 260 | 1.8 x 0.7 x 0.9 m | Kayu Tua, Seprai |

The whole sign is 584 triangles.

- The name on the picture is only an example. It isn't part of the model, because the game writes the name.
- The board is its own object with one material, so the game can recolour it.
- `ArtSource/Props/entrance.py` builds both models. The picture was made in Blender.
- Not tested in Unity.
