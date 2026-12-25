# Jiliani · Cozy Indonesian room art

[Shared concept and lighting examples](README.md) · [David’s Unity plan](david-unity.md)

**First step for Jiliani’s Claude** — Open the approved [Kamar 1 work](https://github.com/DavidChrisnando/SimulatorGame/pull/6) and make a copy for a look test. Show Jiliani one matching pair of images at noon and early evening. Keep the same camera and room. Let her choose which detail improves the doorway before making more assets. Work around any current task and preserve unfinished files.

## What to keep

Start with the cream walls, vents, roof tiles, existing bed, fan, blue chair and guest sandals. Keep the door opening, bed pivot, guest seat and walking space. Use the approved [owners](https://github.com/DavidChrisnando/SimulatorGame/pull/8), [Mas Bagus](https://github.com/DavidChrisnando/SimulatorGame/pull/9) and [neighbours](https://github.com/DavidChrisnando/SimulatorGame/pull/11) for scale when available. The concept image gives a mood. Keep the faces, clothing, proportions and room choices you already approved.

| Use | Suggested starting colour | Detail |
|---|---|---|
| Plaster | Krem Kapur `#EBDCB5` | Matte, with one narrow skirting strip |
| Wood | Kayu Tua `#8A5E3C` | Slight bevel on the panel edge so it catches side light |
| Roof | Genteng `#B5573A` | Larger readable ridges, restrained tile variation |
| Paving | Semen `#BDB7AB` | Low contrast joints, a clear path to the door |
| Chair and plants | Kursi Biru `#2F7FB8` and Hijau Botol `#3F7D5E` | One cool focal detail and a few broad leaves |
| Later upgrades | Soft gold `#B98A3A` | Retain the [approved spring bed](https://github.com/DavidChrisnando/SimulatorGame/pull/12) and save the [modern set](https://github.com/DavidChrisnando/SimulatorGame/pull/10) for progression |

Use these as starting swatches alongside the [existing palette](https://github.com/DavidChrisnando/SimulatorGame/pull/2). Let Unity supply time-dependent light. Keep shadows cast by the sun, glowing windows and orange evening colour out of the base textures.

## Small first set

| Order | Piece | Proposed size in metres | Where it goes |
|---|---|---|---|
| 1 | Prop_PorchLantern_01 | 0.20 wide × 0.18 deep × 0.32 high | Simple dark bronze cap and base, separate frosted bulb material. Pivot at centre of wall mount. Test left of the door near 1.8 m high. |
| 2 | Prop_TerracePot_01 | 0.40 diameter × 0.60 high with leaves | Clay rim and five to seven broad tropical leaves. Base-centre pivot. Keep foliage beside the route, clear of sandals and hinges. Reuse an existing pot if it reads well. |
| 3 | Prop_DoorMat_01 | 0.72 wide × 0.42 deep × 0.015 high | Optional muted woven mat with a two-tone border. Base-centre pivot. Check terrace height with David before export. |

Keep these pieces visual only, with no collider, animation or script required. Make one lantern first. If the doorway already reads well, skip the mat and keep the space open. Keep permanent trim separate from decorations the player earns or moves.

## How to judge it

- Use the existing elevated third-person angle. Compare at **640 px wide**. Check that the player, a guest, a messy bed and the upgrade are all easy to identify.
- Look for a soft edge highlight on wood, subtle fabric folds, a clear roof silhouette and believable contact with the ground. Skip tiny leaf veins, noisy wood grain, glossy plastic walls and dense clutter.
- Keep the early kos modest and cared for. Later levels can earn coordinated paving, fuller planting, better reception furniture and warm brass accents. Preserve familiar roof and door proportions.
- Stick to the [mobile budgets and FBX guide](../../ART_STYLE.md). Aim for 500 triangles per small prop, 1,500 per furniture piece, 5,000 per character, one material where possible and two at most. Use 512 px textures or a shared 1024 px sheet. Keep editable sources in ArtSource. Record size, pivot, orientation, triangles, material names and location.
- Give David the approved asset names and same-angle Blender previews in your art PR. Label anything still awaiting Unity import. David handles the scene, lamp behaviour and phone test. Keep the [approved phone drawings](https://github.com/DavidChrisnando/SimulatorGame/pull/14) legible against evening colours.

**Stop after one convincing doorway.** A single successful comparison will tell both of you much more than a whole neighbourhood of untested props.
