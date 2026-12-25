# The spring bed (T-32)

[Old mattress, thick mattress and spring bed side by side](spring-bed.svg)

`Furniture_SpringBed_01` has a higher mattress with a soft top, big pillows, two small cushions, a blanket and a headboard that rises to the middle. Jiliani chose **soft gold** (`#B98A3A`) with white. **Not tested in Unity.**

| | Value | Limit |
|---|---|---|
| Size, width x depth x height | 1.56 x 2.20 x 1.00 m | 1.60 x 2.20 m |
| Mattress | 1.48 x 2.08 x 0.38 m | 1.50 x 2.10 m |
| Triangles | 1,472 | 1,500 |
| Materials | 2, `Seprai` and `Emas Lembut` | 2 |

It is one object with scale 1. The pivot is the middle of the mattress's underside, so it stands on the bed frame of Kamar 1. The headboard is on the wall side.

`ArtSource/Furniture/spring_bed.py` builds it:

`blender --background --factory-startup --python ArtSource/Furniture/spring_bed.py -- <folder>`

## Good to know
- In Kamar 1 the headboard covers the lower left corner of the window.
- The Kasur VIP is red with gold. This bed has no red, so the two stay easy to tell apart. The VIP bed could use a brighter gold or more red to feel more special.
