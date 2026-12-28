# The pasar and the lapangan

`village.py` builds the bigger village in Blender, with the places of the game. `cozy_yard.py` has the garden objects it uses.

To make the 3D files of the pasar and the lapangan for Unity, run this in the project folder. `OUT` is a new folder outside the project with two empty folders in it, `models` and `fbx`.

```
blender --background --factory-startup --python ArtSource/Village/village.py -- OUT/models ArtSource/Rooms/kamar_01.py ArtSource/Village/cozy_yard.py ArtSource models
blender --background --factory-startup --python ArtSource/Village/export_pasar.py -- . OUT/fbx ArtSource/Rooms/kamar_01.py ArtSource/Village/cozy_yard.py ArtSource OUT/models/*.blend
```

Always make all of them together, because they share one picture of colours. Copy the 47 `.fbx` files and `Village_Palette.png` from `OUT/fbx` to `Assets/_Game/Art/Rooms` before you open Unity. Their `.meta` files are there already.
