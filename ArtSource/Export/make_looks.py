"""Makes the four jackets of the man and the woman, and the phone icons on a cream tile as SVG. Needs only Python.

    python3 make_looks.py FOLDER_FOR_THE_LOOKS FOLDER_WITH_THE_ICON_SVGS FOLDER_FOR_THE_TILES
"""
import struct
import sys
import zlib
from pathlib import Path

SIZE, CELL = 512, 32
# The colours of Character_Guest_01_Palette.png, from left to right in its lowest row. The rest is white.
COLOURS = ["B37D54", "26211F", "6E5AA6", "594890", "EFE3C8", "6B6F75", "4B3022", "C8553D", "A34330", "5A3B2A", "241E1C", "FFFDF7", "8A4236", "F0C64A"]
JACKET, BACKPACK = (2, 3), (7, 8)
LOOKS = {
    1: {JACKET: ("D9734D", "B4583A"), BACKPACK: ("2F7FB8", "24628F")},
    2: {},
    3: {JACKET: ("E3B53F", "BE922B")},
    4: {JACKET: ("5A9966", "447A50")},
}
# The same places in Character_Guest_02_Palette.png. The first two are skin and hair.
WOMAN = ["CF9A70", "33231F", "2F8C86", "23706B", "F6EFE0", "C9A27A", "8A4B3A", "B5533C", "8F3F2D", "5A3B2A", "241E1C", "FFFDF7", "B4524A", "F0C64A"]
SKIN_HAIR, TROUSERS = (0, 1), (5,)
WOMAN_LOOKS = {
    1: {},
    2: {JACKET: ("D98C99", "BC6F7D"), BACKPACK: ("8A5E3C", "6C482D"), SKIN_HAIR: ("DDAF88", "4A2F24"), TROUSERS: ("6B6F75",)},
    3: {JACKET: ("E8994A", "C97C32"), BACKPACK: ("3F7D5E", "2F6249"), SKIN_HAIR: ("B37D54", "26211F")},
    4: {JACKET: ("4A6699", "384F7A"), BACKPACK: ("F0C64A", "CCA433"), TROUSERS: ("EFE3C8",)},
}


def save_png(path, cells):
    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))
    white = b"\0" + b"\xff" * 3 * SIZE
    lowest = b"\0" + b"".join(bytes.fromhex(colour) * CELL for colour in cells) + b"\xff" * 3 * (SIZE - CELL * len(cells))
    header = struct.pack(">IIBBBBB", SIZE, SIZE, 8, 2, 0, 0, 0)
    rows = zlib.compress(white * (SIZE - CELL) + lowest * CELL, 9)
    path.write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header) + chunk(b"IDAT", rows) + chunk(b"IEND", b""))


def main():
    looks, icons, tiles = map(Path, sys.argv[1:])
    for body, palette, choices in (("01", COLOURS, LOOKS), ("02", WOMAN, WOMAN_LOOKS)):
        for number, changes in choices.items():
            cells = list(palette)
            for places, colours in changes.items():
                for place, colour in zip(places, colours):
                    cells[place] = colour
            save_png(looks / f"Character_Guest_{body}_Look_{number}.png", cells)
    for icon in icons.glob("*.svg"):
        words = icon.read_text()
        start = words.index("<g ")
        words = (words[:start] + '<rect width="256" height="256" rx="56" fill="#EBDCB5"/><g transform="translate(28 28) scale(.78)">'
                 + words[start:].replace("</svg>", "</g></svg>"))
        (tiles / f"App_{icon.stem.capitalize()}_Tile.svg").write_text(words)


main()
