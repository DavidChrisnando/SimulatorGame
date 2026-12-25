# Art style

Simple, colourful, low-poly 3D that is recognisably Indonesian. Clear shapes matter more than detail, because the game is played on small screens.

For the [cozy terrace concept and lighting guide](art/cozy-lighting/README.md), start with Kamar 1. Compare the same doorway at noon and early evening before extending the look to the whole property.

## Look by hotel stage
| Stage | Feeling |
|---|---|
| 1. Penginapan Sederhana (now) | Humble but cared for: plain walls, faded paint, plastic chair, standing fan, handmade sign |
| 2. Kos Harian | Tidier and matching, potted plants, more colour |
| 3. Penginapan Melati | Proper reception, AC, printed sign, fresh paint |
| Later | The partner's white, wood and gold palette: fancy, bright and a little over the top |

Each upgrade must be visible from the game's camera, which looks down from about 7 to 22 metres away. Clear shapes and colours matter more than small details.

## Setting
A small kampung in a fictional Central Javanese town, in warm daylight: genteng roofs, paving blocks, gapura, warung, motorcycles, plastic chairs, potted plants, water tanks, electricity poles, laundry on a line, Indonesian flags and hand-painted signs. Use invented brands.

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
- Name files `Category_Item_Variant`, such as `Furniture_Bed_Old`.
- Keep `.blend` files in `ArtSource/`, never in `Assets`, because Unity needs Blender installed to import them. Export an FBX to `Assets/_Game/Art/<Category>/`.

## Blender to Unity
Checked on 22 December 2026 with a test shape in Blender 5.3: the exported file had the right size and a scale of 1. These are the settings for people. The models in the game were made with the scripts in `ArtSource/Export/`, and rooms and furniture need one other setting, which `export_kamar_01.py` explains.

**Before export:** set scene units to Metric with Unit Scale 1. Select the model, then **Object > Apply > All Transforms**.

**In Blender,** choose **File > Export > FBX** and set:
| Setting | Value |
|---|---|
| Selected Objects | On |
| Object Types | Mesh, and Armature if the model has bones |
| Scale | 1.00 |
| Apply Scalings | FBX Units Scale |
| Forward / Up | -Z Forward / Y Up |
| Apply Unit, Use Space Transform | On |
| Apply Transform (experimental) | Off |
| Apply Modifiers | On |
| Smoothing | Face |
| Add Leaf Bones | Off |
| Baked Animation | Off, unless the model has animation |

The same export for Claude or Blender's Scripting tab:
```python
bpy.ops.export_scene.fbx(
    filepath="FULL/PATH/Character_Guest_01.fbx",
    use_selection=True, object_types={'MESH', 'ARMATURE'},
    global_scale=1.0, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
    axis_forward='-Z', axis_up='Y', use_space_transform=True, bake_space_transform=False,
    use_mesh_modifiers=True, mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False)
```

**In Unity,** click the FBX and open the **Model** tab in the Inspector. Set Scale Factor 1, Convert Units on, **Bake Axis Conversion on**, Import Cameras off and Import Lights off. Click **Apply**.

**Checks**
- Size is right next to a 1 m cube.
- In the Inspector, Rotation is 0, 0, 0 and Scale is 1, 1, 1.
- It stands on the floor and faces along the blue arrow. If it faces the other way, note it in the pull request instead of rotating it by hand.
- No parts are missing or see-through, and colours look right.
- Triangle count is within budget.
- The Console shows no errors.

## Decided
David's partner leads these, and David approved them: the [colours](art/mood-board.md), the [interface style](ui/notes.md) and the [character proportions](art/owner.md). **Still open:** the logo.
