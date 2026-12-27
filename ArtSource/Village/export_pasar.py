"""Makes the FBX files of the market for Unity, with one shared picture of their colours, Village_Palette.png.

    blender --background --factory-startup --python export_pasar.py -- REPOSITORY OUTPUT_FOLDER KAMAR_01.PY COZY_YARD.PY ART_FOLDER BLEND [BLEND ...]

It uses export_partner.py and share_colours.py from ArtSource/Export and the colours of village.py. The market has more colours
than the 16 squares of Room_Palette.png, so this picture has 64. The material name is "Village colours".
"""
import sys
from pathlib import Path

import bpy

here = Path(__file__).resolve().parent
repository, folder, kamar, yard, art, *blends = (Path(given).resolve() for given in sys.argv[sys.argv.index("--") + 1:])
tools = repository / "ArtSource/Export"
sys.argv = ["village", "--", str(folder), str(kamar), str(yard), str(art)]
village = {"__name__": "village", "__file__": str(here / "village.py")}
exec((here / "village.py").read_text().rsplit("\nmain()", 1)[0], village)

sys.argv = ["export", "--", str(folder), *map(str, blends)]
exec((tools / "export_partner.py").read_text(), {"__name__": "export_partner"})
share = {"__name__": "share_colours"}
exec((tools / "share_colours.py").read_text().rsplit("\nmain()", 1)[0], share)
share["CELLS"], share["PALETTE"] = 8, "Village colours"
share["COLOURS"].clear()
share["COLOURS"].update(village["room"]["COLOURS"])
picture = folder / "Village_Palette.png"
share["save"](picture, [share["EMPTY"]] * share["CELLS"] ** 2)
sys.argv = ["share", "--", str(picture), *(str(folder / f"{blend.stem}.fbx") for blend in blends)]
share["main"]()
