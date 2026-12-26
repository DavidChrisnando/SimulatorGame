"""Draws the eight pictures of the breakfast mini-game as 256 x 256 SVG files, in the style of the phone's icons."""
import sys
from pathlib import Path

INK, PAPER, WHITE = '#2B2F36', '#FBF6EA', '#FFFFFF'
YELLOW, CORAL, BLUE, RED = '#F0C64A', '#F2705B', '#2F7FB8', '#C23A3F'
LEAF, LEAF_LIGHT, CLAY, FRIED, GLASS = '#4E8B63', '#7DB88E', '#B5573A', '#D9923B', '#DCEEF5'


def steam(*spots):
    """Thin wavy lines above something hot."""
    return ''.join(f'<path d="M{x} {y}c-10-10 10-18 0-30" fill="none" stroke-width="8"/>' for x, y in spots)


ICONS = {
    # A cone of yellow rice on a leaf, with an egg and cucumber.
    'Food_NasiKuning': f'''<path d="M12 176c30-26 202-26 232 0-22 40-210 40-232 0z" fill="{LEAF}"/>
<path d="M118 34c8-14 20-14 28 0l50 134c-22 16-106 16-128 0z" fill="{YELLOW}"/><path d="M118 34c8-14 20-14 28 0l10 27c-14 9-34 9-48 0z" fill="{LEAF_LIGHT}"/>
<path d="M112 100v.1M140 84v.1M146 124v.1M106 138v.1" stroke-width="9"/>
<ellipse cx="66" cy="172" rx="33" ry="25" fill="{WHITE}"/><ellipse cx="68" cy="174" rx="16" ry="13" fill="#F4A340" stroke="none"/>
<circle cx="194" cy="174" r="25" fill="{LEAF_LIGHT}"/><path d="M194 164v.1M185 180v.1M203 180v.1" stroke="{PAPER}" stroke-width="7"/>''',
    # A roll of rice in banana leaf, tied, with two cut slices in front.
    'Food_Lontong': f'''<g transform="rotate(-24 128 104)"><path d="M12 104 34 78v52zM244 104l-22-26v52z" fill="{LEAF_LIGHT}"/><rect x="32" y="62" width="192" height="84" rx="26" fill="{LEAF}"/>
<path d="M76 64v80M180 64v80" stroke="{YELLOW}" stroke-width="13" stroke-linecap="butt"/><path d="M98 90h60M106 116h46" fill="none" stroke-width="6"/></g>
<path d="M66 176v18c0 40 72 40 72 0v-18z" fill="{LEAF}"/><ellipse cx="102" cy="176" rx="36" ry="25" fill="{PAPER}"/>
<path d="M148 180v18c0 40 72 40 72 0v-18z" fill="{LEAF}"/><ellipse cx="184" cy="180" rx="36" ry="25" fill="{PAPER}"/>''',
    # A wide bowl of porridge with a spoon, fried dough and spring onion.
    'Food_Bubur': f'''{steam((84, 66), (120, 56))}<path d="M172 108 214 34" fill="none" stroke-width="24"/><path d="M172 108 214 34" fill="none" stroke="{GLASS}" stroke-width="8"/>
<path d="M18 116h220c0 62-40 104-110 104S18 178 18 116z" fill="{BLUE}"/><ellipse cx="128" cy="116" rx="110" ry="33" fill="{PAPER}"/>
<rect x="66" y="98" width="42" height="20" rx="9" fill="{FRIED}" stroke-width="7" transform="rotate(-14 87 108)"/><rect x="92" y="114" width="42" height="20" rx="9" fill="{FRIED}" stroke-width="7" transform="rotate(12 113 124)"/>
<path d="M156 112v.1M176 124v.1M150 130v.1" stroke="{LEAF}" stroke-width="13"/><path d="M78 218h100" stroke-width="20"/>''',
    # Three fritters in a woven basket, and a chilli.
    'Food_Gorengan': f'''<path d="M34 142c-6-44 24-70 56-62 30 8 40 34 34 62z" fill="{FRIED}"/><path d="M128 142c-4-50 30-76 64-60 28 14 36 38 30 60z" fill="{FRIED}"/>
<path d="M82 128c-10-52 14-88 48-88s56 36 46 88z" fill="{YELLOW}"/><path d="M112 72v.1M138 62v.1M146 92v.1M116 102v.1M62 110v.1M196 110v.1" stroke-width="9"/>
<path d="M14 134h228l-26 78a18 18 0 0 1-17 12H57a18 18 0 0 1-17-12z" fill="#B98553"/><path d="M28 164h200M38 194h180M84 138l10 82M128 138v82M172 138l-10 82" fill="none" stroke-width="6"/>
<path d="M174 48c26 2 48-6 62-28 6 34-20 58-60 50z" fill="{RED}" stroke-width="8"/><path d="M174 58 158 48" stroke="{INK}" stroke-width="9"/>''',
    # A plain straight glass with a tea bag hanging over the rim.
    'Drink_Teh': f'''<g transform="translate(-20)"><path d="M66 40h124l-14 180a14 14 0 0 1-14 12H94a14 14 0 0 1-14-12z" fill="{GLASS}"/><path d="M71 92h114l-10 124a10 10 0 0 1-10 9H91a10 10 0 0 1-10-9z" fill="#D08436" stroke-width="7"/>
<path d="M108 128h42v52h-42z" fill="{PAPER}" stroke-width="7"/><path d="M129 128V34c0-18 82-20 86 14v30" fill="none" stroke-width="6"/><path d="M194 78h42v46h-42z" fill="{LEAF}" stroke-width="8"/><path d="M206 108c0-14 8-18 18-18 0 12-6 18-18 18z" fill="{PAPER}" stroke-width="4"/></g>''',
    # A low round cup on a saucer, with steam and a coffee bean.
    'Drink_Kopi': f'''{steam((78, 82), (112, 72), (146, 82))}<path d="M184 116c58-14 60 62-8 58" fill="none" stroke-width="30"/><path d="M184 116c58-14 60 62-8 58" fill="none" stroke="{WHITE}" stroke-width="11"/>
<ellipse cx="112" cy="206" rx="102" ry="24" fill="{WHITE}"/><path d="M30 106h164c0 66-24 98-82 98s-82-32-82-98z" fill="{WHITE}"/><ellipse cx="112" cy="106" rx="82" ry="21" fill="#5A3A28"/>
<g transform="rotate(-35 206 216)"><ellipse cx="206" cy="216" rx="33" ry="22" fill="#7A4E33" stroke-width="8"/><path d="M176 216c20-12 40 12 60 0" fill="none" stroke-width="6"/></g>''',
    # A milk bottle with a cap, beside a small full glass.
    'Drink_Susu': f'''<path d="M58 54h60v30c0 18 26 28 26 58v72a18 18 0 0 1-18 18H50a18 18 0 0 1-18-18v-72c0-30 26-40 26-58z" fill="{WHITE}"/><rect x="50" y="24" width="76" height="34" rx="10" fill="{BLUE}"/>
<path d="M32 146h112v48H32z" fill="{BLUE}"/><path d="M88 154c12 14 14 20 14 24a14 14 0 0 1-28 0c0-4 2-10 14-24z" fill="{WHITE}" stroke-width="5"/>
<path d="M158 128h78l-9 92a12 12 0 0 1-12 12h-36a12 12 0 0 1-12-12z" fill="{GLASS}"/><path d="M162 154h70l-6 62a9 9 0 0 1-9 9h-40a9 9 0 0 1-9-9z" fill="{WHITE}" stroke-width="6"/>''',
    # A glass mug with a handle and steam, and a knobbly ginger root in front.
    'Drink_JaheHangat': f'''{steam((78, 52), (112, 42), (146, 52))}<path d="M174 96c62-10 62 82-4 76" fill="none" stroke-width="28"/><path d="M174 96c62-10 62 82-4 76" fill="none" stroke="{GLASS}" stroke-width="9"/>
<path d="M42 62h140v138a18 18 0 0 1-18 18H60a18 18 0 0 1-18-18z" fill="{GLASS}"/><path d="M50 90h124v106a14 14 0 0 1-14 14H64a14 14 0 0 1-14-14z" fill="{YELLOW}" stroke-width="7"/>
<path d="M88 206c-14-26 18-44 38-28 0-34 44-36 44-4 16-26 56-16 48 14 30-2 34 38 4 44-22 12-46 8-62 2-24 10-62 6-72-28z" fill="#D9B27A"/><path d="M126 190c8 4 12 10 12 18M172 188c-2 8 0 14 6 20M202 206c6 0 12 2 14 6" fill="none" stroke-width="6"/>''',
}

if __name__ == '__main__':
    out = Path(sys.argv[1] if len(sys.argv) > 1 else Path(__file__).parent)
    for name, body in ICONS.items():
        (out / f'Icon_{name}_01.svg').write_text(
            '<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="0 0 256 256">'
            f'<g stroke="{INK}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round">{body}</g></svg>\n')
