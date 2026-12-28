# The pasar

`village.py` builds the bigger village in Blender, with the places of the game. `cozy_yard.py` has the garden objects it uses.

To make the 3D files of the pasar for Unity, run this in the project folder. `OUT` is a new folder outside the project with two empty folders in it, `models` and `fbx`.

```
blender --background --factory-startup --python ArtSource/Village/village.py -- OUT/models ArtSource/Rooms/kamar_01.py ArtSource/Village/cozy_yard.py ArtSource models
blender --background --factory-startup --python ArtSource/Village/export_pasar.py -- . OUT/fbx ArtSource/Rooms/kamar_01.py ArtSource/Village/cozy_yard.py ArtSource OUT/models/*.blend
```

Copy the 19 `.fbx` files and `Village_Palette.png` from `OUT/fbx` to `Assets/_Game/Art/Rooms` before you open Unity. Their `.meta` files are there already.
