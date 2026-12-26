"""Draws the pictures inside the phone's apps as 256 x 256 SVG files, in the style of the breakfast icons.

Run: python3 phone_pictures.py [folder]. render.js in this folder turns the SVG files into PNG files.
"""
import math
import sys
from pathlib import Path

INK, PAPER, WHITE = '#2B2F36', '#FBF6EA', '#FFFFFF'
YELLOW, CORAL, BLUE, RED = '#F0C64A', '#F2705B', '#2F7FB8', '#C23A3F'
LEAF, LEAF_LIGHT, CLAY, FRIED, GLASS = '#4E8B63', '#7DB88E', '#B5573A', '#D9923B', '#DCEEF5'
WOOD, GREY, SKY, KRAFT = '#B98553', '#D9DBDD', '#7FB4CF', '#D9B27A'
SKIN, SKIN_DARK, HAIR = '#D0986D', '#C08A5E', '#26211F'


# Small parts that several pictures share.
def line(d, w=10, colour=INK):
    return f'<path d="{d}" fill="none" stroke="{colour}" stroke-width="{w}"/>'


def bar(d, w, colour):
    """A thick coloured line with an ink edge."""
    return line(d, w + 18) + line(d, w, colour)


def shape(d, fill, w=10):
    return f'<path d="{d}" fill="{fill}" stroke-width="{w}"/>'


def box(x, y, w, h, fill, r=8, s=10):
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="{fill}" stroke-width="{s}"/>'


def dot(x, y, r, fill, s=10):
    return f'<circle cx="{x}" cy="{y}" r="{r}" fill="{fill}" stroke-width="{s}"/>'


def flat(d, fill):
    """A coloured area without an edge."""
    return f'<path d="{d}" fill="{fill}" stroke="none"/>'


def move(body, x=0, y=0, scale=1, turn=0):
    return f'<g transform="translate({x} {y}) rotate({turn}) scale({scale})">{body}</g>'


def star(x, y, r, fill=YELLOW, w=9):
    p = ' '.join(f'{x + math.sin(math.pi * i / 5) * (r if i % 2 == 0 else r * .48):.1f},'
                 f'{y - math.cos(math.pi * i / 5) * (r if i % 2 == 0 else r * .48):.1f}' for i in range(10))
    return f'<polygon points="{p}" fill="{fill}" stroke-width="{w}"/>'


def coin(x, y, r):
    return dot(x, y, r, YELLOW) + dot(x, y, r * .58, 'none', 6) + line(f'M{x} {y - r * .22}v{r * .44}', 8)


def note(x, y, w=170, h=96, turn=0):
    """A banknote around the point x, y."""
    return move(box(-w / 2, -h / 2, w, h, LEAF_LIGHT, 12) + dot(0, 0, h * .25, PAPER)
                + line(f'M{-w / 2 + 24} 0v.1M{w / 2 - 24} 0v.1', 14), x, y, turn=turn)


def person(x, y, s, shirt, skin=SKIN, hair=HAIR, extra=''):
    return move(f'{shape("M-58 92v-12c0-36 24-56 58-56s58 20 58 56v12z", shirt)}{dot(0, -20, 42, skin)}'
                f'{shape("M-43-22c-4-34 16-54 43-54s47 20 43 54c-18-6-24-16-28-24-12 12-34 20-58 24z", hair)}{extra}', x, y, s)


def tick(x, y, r=42, fill=LEAF):
    return dot(x, y, r, fill) + line(f'M{x - r * .42} {y + r * .04}l{r * .32} {r * .34} {r * .54}-{r * .64}', r * .3, WHITE)


def cross(x, y, r=42, fill=RED):
    a = r * .36
    return dot(x, y, r, fill) + line(f'M{x - a} {y - a}l{2 * a} {2 * a}M{x + a} {y - a}l{-2 * a} {2 * a}', r * .3, WHITE)


def slash():
    """The red bar over something that does not work."""
    return bar('M34 34 222 222', 16, RED)


def door(colour, x=28, y=14, w=140, h=222):
    """A closed door in its frame."""
    return (box(x, y, w, h, PAPER, 8) + box(x + 20, y + 22, w - 40, h - 22, colour, 4)
            + box(x + 38, y + 42, w - 76, 50, GLASS, 4, 7) + line(f'M{x + w - 38} {y + 128}v.1', 16))


def bolt(x, y, s=1, fill=YELLOW):
    return move(shape('M14-62-40 12h32l-14 50L42-14H8z', fill), x, y, s)


def drop(x, y, s=1, fill=BLUE):
    return move(shape('M0-40c22 26 30 38 30 52a30 30 0 0 1-60 0c0-14 8-26 30-52z', fill), x, y, s)


def leaf(x, y, turn, s=1, fill=LEAF):
    """A leaf that grows upwards from the point x, y."""
    return move(shape('M0 0C-34-24-32-66 0-96 32-66 34-24 0 0z', fill) + line('M0 0v-58', 6), x, y, s, turn)


def pot(x, y, s=1, fill=CLAY):
    """A flower pot whose rim is at the point x, y."""
    return move(shape('M-40 10h80l-12 72h-56z', fill) + box(-48, -10, 96, 26, fill, 7), x, y, s)


def flower(x, y, r, fill):
    petals = ''.join(f'<circle cx="{x + math.sin(a) * r:.1f}" cy="{y - math.cos(a) * r:.1f}" r="{r * .66:.1f}" fill="{fill}" stroke-width="8"/>'
                     for a in (math.pi * 2 * i / 5 for i in range(5)))
    return petals + dot(x, y, r * .62, YELLOW, 7)


def parcel(x, y, w, h, fill=KRAFT):
    return box(x, y, w, h, fill, 7) + shape(f'M{x + w * .38} {y}h{w * .24}v{h * .36}h{-w * .24}z', YELLOW, 7)


def wheel(x, y, r=26):
    return dot(x, y, r, INK) + dot(x, y, r * .4, GREY, 0)


def broom():
    return (bar('M214 26 138 112', 10, WOOD) + shape('M112 82l56 48-22 26-58-50z', CORAL)
            + shape('M86 104l62 52c-8 40-34 72-62 82-34-6-62-30-72-58 30-12 58-38 72-76z', YELLOW) + line('M88 138 54 196M118 160 88 214', 8))


def wrench(fill=SKY):
    return shape('M236 74a62 62 0 0 1-84 60L70 224a26 26 0 0 1-38-38l90-82A62 62 0 0 1 184 20l-36 38 8 34 34 8 38-36c4 4 6 6 8 10z', fill) + line('M52 204v.1', 13)


def steam(*spots):
    return ''.join(f'<path d="M{x} {y}c-10-10 10-18 0-30" fill="none" stroke-width="8"/>' for x, y in spots)


def awning(x, y, w, h, stripes=5, colours=(CORAL, PAPER)):
    """A striped cloth roof with round ends."""
    s = w / stripes
    return ''.join(shape(f'M{x + i * s:.1f} {y}h{s:.1f}v{h}a{s / 2:.1f} {s / 2:.1f} 0 0 1-{s:.1f} 0z', colours[i % 2], 9) for i in range(stripes))


def face(fill, mouth, extra=''):
    return dot(128, 128, 114, fill) + line('M90 104v14M166 104v14', 22) + mouth + extra


def bubble(fill):
    return shape('M46 18h164a30 30 0 0 1 30 30v104a30 30 0 0 1-30 30h-76l-60 56v-56H46a30 30 0 0 1-30-30V48a30 30 0 0 1 30-30z', fill)


def scooter(body):
    """A motorbike that drives to the right."""
    return (wheel(62, 198, 34) + wheel(202, 198, 34)
            + bar('M182 84l20 110', 8, GREY) + line('M160 78h30', 14)
            + shape('M30 178c0-34 18-46 44-46h64c8 0 12 6 16 14l8 18 18-70 22 4 4 42c-20 10-32 32-34 60h-72c0-26-16-38-36-38-14 0-26 6-34 16z', body)
            + box(62, 114, 82, 22, INK, 11) + dot(196, 104, 11, YELLOW, 8))


PRICE_TAG = f'''{shape('M22 26h92a20 20 0 0 1 14 6l104 104a20 20 0 0 1 0 28l-68 68a20 20 0 0 1-28 0L28 128a20 20 0 0 1-6-14z', CORAL)}{dot(66, 70, 17, PAPER)}{coin(144, 148, 44)}{line('M62 66C40 40 30 24 12 14', 7)}'''

ICONS = {
    # ---- Storage and orders ----
    # A green pump bottle with a pink bar of soap and bubbles.
    'Soap': f'''{line('M92 60V26H46', 16)}{box(66, 56, 52, 34, PAPER)}{shape('M52 90h80a24 24 0 0 1 24 24v104a18 18 0 0 1-18 18H46a18 18 0 0 1-18-18V114a24 24 0 0 1 24-24z', LEAF)}
{box(28, 130, 128, 58, PAPER, 0)}{drop(76, 160, .55)}{box(104, 170, 140, 66, CORAL, 30)}{line('M138 192h70', 9, PAPER)}{dot(196, 128, 22, GLASS, 8)}{dot(222, 82, 16, GLASS, 8)}{dot(180, 76, 11, GLASS, 8)}''',
    # A toilet roll with a loose sheet.
    'Paper': f'''{shape('M80 26h96c30 0 52 30 52 72v138l-22-14-22 14-22-14-22 14V98H80z', WHITE)}<ellipse cx="80" cy="98" rx="56" ry="72" fill="{WHITE}"/><ellipse cx="80" cy="98" rx="21" ry="29" fill="{WOOD}"/>
{line('M160 140h.1M184 140h.1M208 140h.1', 8, SKY)}{line('M152 180h64', 6, SKY)}''',
    # A pile of folded sheets with a fold on the right.
    'Sheet': f'''{box(18, 172, 220, 62, SKY, 26)}{line('M20 203h150', 7)}{box(26, 110, 204, 62, WHITE, 26)}{line('M28 141h140', 7)}{box(18, 48, 220, 62, BLUE, 26)}{line('M20 79h150', 7)}{line('M194 66v26M206 128v26M194 190v26', 9, PAPER)}''',
    # Wrapped rice (nasi bungkus), opened on its paper with leaf, egg and chilli.
    'Food': f'''{shape('M10 150 60 96h136l50 54-30 84H40z', KRAFT)}{shape('M30 156c30-34 166-34 196 0-20 54-176 54-196 0z', LEAF)}{shape('M56 152c-4-66 34-110 72-110s76 44 72 110c-26 20-118 20-144 0z', WHITE)}
{line('M104 84v.1M140 76v.1M122 108v.1M158 108v.1', 8)}<ellipse cx="82" cy="166" rx="38" ry="28" fill="{WHITE}"/>{flat('M66 168a18 15 0 1 0 36 0 18 15 0 1 0-36 0z', '#F4A340')}
{shape('M126 184c36 10 66-4 84-44 18 46-34 88-84 44z', RED, 9)}{line('M210 142c0-12 6-18 14-22', 14)}{line('M210 142c0-12 6-18 14-22', 5, LEAF_LIGHT)}''',
    # A water gallon (galon) with a full glass.
    'Drink': f'''{box(66, 14, 60, 34, BLUE)}{shape('M70 48h52v16c0 14 50 14 50 48v108a16 16 0 0 1-16 16H36a16 16 0 0 1-16-16V112c0-34 50-34 50-48z', GLASS)}{flat('M25 132h142v86a12 12 0 0 1-12 12H37a12 12 0 0 1-12-12z', SKY)}
{line('M20 132h152M42 172h70M42 200h50', 8)}{shape('M148 150h92l-10 78a10 10 0 0 1-10 8h-52a10 10 0 0 1-10-8z', GLASS)}{shape('M153 178h82l-7 48a8 8 0 0 1-8 7h-52a8 8 0 0 1-8-7z', BLUE, 7)}''',
    # A towel on a rail.
    'Towel': f'''{line('M14 34h228', 18)}{line('M14 20v28M242 20v28', 16)}{shape('M146 34h60v150h-60z', RED)}{shape('M48 30h118v204H48z', CORAL)}{line('M53 160h108M53 188h108', 14, PAPER)}{line('M48 30v204M166 30v204M48 234h118', 10)}{line('M64 236v8M86 236v8M108 236v8M130 236v8M150 236v8', 7)}''',
    # Shelves with a box, a roll, a bottle and sheets.
    'Storage': f'''{box(18, 14, 220, 226, WOOD, 10)}{box(36, 32, 184, 84, PAPER, 4, 8)}{box(36, 132, 184, 88, PAPER, 4, 8)}{parcel(48, 56, 78, 60)}{box(148, 46, 24, 18, BLUE, 4, 8)}{box(140, 62, 40, 54, LEAF, 8, 8)}
{box(48, 188, 92, 30, SKY, 12, 8)}{box(48, 158, 92, 30, WHITE, 12, 8)}{dot(182, 190, 28, WHITE, 8)}{dot(182, 190, 9, WOOD, 7)}''',
    # A courier with a green helmet and a parcel in his arms.
    'Courier': f'''{shape('M34 240v-26c0-44 34-72 94-72s94 28 94 72v26z', LEAF)}{dot(128, 92, 56, SKIN)}{shape('M66 88c-4-48 22-76 62-76s66 28 62 76c-30-12-94-12-124 0z', LEAF)}{line('M66 90c30-14 94-14 124 0', 14)}{line('M128 14v56', 12, PAPER)}
{line('M108 104v6M148 104v6', 12)}{line('M112 128c10 8 22 8 32 0', 8)}{parcel(74, 164, 108, 76)}{shape('M58 196h28v28H58zM170 196h28v28h-28z', SKIN)}''',
    # A pickup truck with boxes in the back.
    'Truck': f'''{parcel(18, 82, 66, 66)}{parcel(66, 46, 60, 50, FRIED)}{box(80, 96, 48, 52, KRAFT)}{shape('M142 70h50c10 0 16 6 20 14l18 38c14 4 18 14 18 26v50H8v-60h134z', BLUE)}{shape('M160 88h30l16 36h-46z', GLASS, 8)}{line('M142 72v124M160 148h18', 8)}{line('M8 142h134', 10)}{line('M236 156v10', 12, YELLOW)}{wheel(66, 202, 32)}{wheel(194, 202, 32)}''',
    # A fast motorbike with a box, a bolt and speed lines.
    'Express': f'''{move(scooter(CORAL), 34, 22, .86)}{move(parcel(0, 0, 84, 72, YELLOW), 60, 48)}{bolt(102, 88, .5, PAPER)}{line('M10 74h36M18 108h30M8 142h34', 12)}''',
    # A warehouse with a rolling door and goods in front.
    'Supplier': f'''{shape('M20 236V92L128 20l108 72v144z', PAPER)}{shape('M8 96 128 14l120 82-14 22L128 46 22 118z', BLUE)}{box(62, 122, 132, 114, INK, 4)}{box(62, 118, 132, 34, GREY, 4)}{line('M70 135h116', 6)}{parcel(72, 186, 60, 50)}{parcel(130, 186, 60, 50, FRIED)}{parcel(100, 142, 58, 46)}''',
    # Two arrows that go round a box.
    'Auto': f'''{line('M34 150a96 96 0 0 1 126-112M222 106a96 96 0 0 1-126 112', 34)}{line('M34 150a96 96 0 0 1 126-112M222 106a96 96 0 0 1-126 112', 15, LEAF_LIGHT)}{shape('M170 12 216 74l-72 6z', LEAF_LIGHT)}{shape('M86 244 40 182l72-6z', LEAF_LIGHT)}{parcel(84, 92, 88, 76)}''',
    # A small screen with a play button.
    'Ad': f'''{line('M128 186v44', 26)}{box(10, 28, 236, 162, BLUE, 24)}{box(30, 48, 196, 122, GLASS, 10, 8)}{dot(128, 109, 46, CORAL)}{flat('M112 84v50l42-25z', WHITE)}{line('M72 234h112', 20)}''',
    # ---- Money ----
    # A coin and a green arrow that go into the wallet.
    'MoneyIn': f'''{coin(72, 64, 46)}{shape('M156 14h44v58h34l-56 60-56-60h34z', LEAF)}{shape('M34 118h188a18 18 0 0 1 18 18v84a18 18 0 0 1-18 18H34a18 18 0 0 1-18-18v-84a18 18 0 0 1 18-18z', CLAY)}{line('M34 142h148', 7)}{box(166, 156, 78, 44, KRAFT, 14)}{line('M190 178v.1', 14)}''',
    # Banknotes and a red arrow that leave the wallet.
    'MoneyOut': f'''{shape('M156 150V72h-34l56-60 56 60h-34v78z', RED)}{note(76, 92, 116, 80, -12)}{shape('M34 118h188a18 18 0 0 1 18 18v84a18 18 0 0 1-18 18H34a18 18 0 0 1-18-18v-84a18 18 0 0 1 18-18z', CLAY)}{line('M34 142h148', 7)}{box(166, 156, 78, 44, KRAFT, 14)}{line('M190 178v.1', 14)}''',
    # A clay hen as a money box (celengan ayam), with a coin above the slot.
    'Savings': f'''{coin(112, 44, 34)}{shape('M14 60c14 4 24 12 30 24 0-14 4-24 14-34 16 18 24 42 26 76h54c8-34 26-52 48-52 24 0 36 16 36 38 0 60-26 110-94 110-72 0-118-60-114-162z', CLAY)}{shape('M164 80c-6-20 6-30 16-20 4-16 20-14 20 0 12-6 22 6 14 22-16-8-34-8-50-2z', RED, 8)}{shape('M220 98l26 12-24 14z', YELLOW, 8)}{line('M190 104v.1', 15)}{shape('M76 152c14 34 58 34 74 0z', FRIED, 8)}{line('M92 124h36', 13)}{box(84, 220, 90, 20, FRIED, 6)}{shape('M210 128c12 6 10 24 0 26-8-4-10-18 0-26z', RED, 7)}''',
    # A plant that grows out of coins, with a coin as its flower.
    'Interest': f'''{line('M128 178V96', 13)}{leaf(128, 160, -62, .86)}{leaf(128, 160, 62, .86, LEAF_LIGHT)}{coin(128, 56, 42)}{box(66, 206, 124, 30, YELLOW, 14)}{box(74, 176, 108, 30, YELLOW, 14)}{line('M100 191h.1M128 191h.1M156 191h.1M92 221h.1M128 221h.1M164 221h.1', 8)}''',
    # An official paper with a rubber stamp.
    'Tax': f'''{box(20, 24, 154, 212, PAPER, 10)}{line('M48 62h96M48 92h96M48 122h52', 10)}{dot(82, 184, 30, 'none', 8).replace('stroke-width', f'stroke="{RED}" stroke-width')}{star(82, 184, 14, RED, 0)}{shape('M166 92a28 28 0 1 1 40 0c-4 18 4 30 18 40v22h-76v-22c14-10 22-22 18-40z', WOOD)}{box(132, 152, 108, 38, RED, 8)}''',
    # An envelope with pay in it.
    'Wage': f'''{note(128, 78, 168, 116)}{shape('M16 96l112 78 112-78v126a16 16 0 0 1-16 16H32a16 16 0 0 1-16-16z', KRAFT)}{line('M24 230l78-74M232 230l-78-74', 9)}{dot(128, 186, 26, CORAL)}''',
    # A till receipt with a torn edge and a coin.
    'Receipt': f'''{shape('M42 14h148v216l-24-16-25 22-25-22-25 22-25-22-24 16z', WHITE)}{line('M70 52h92M70 84h92M70 116h56', 10)}{line('M70 160h40', 14, LEAF)}{coin(190, 172, 50)}''',
    # Coloured bars with a line above them.
    'Chart': f'''{box(12, 18, 232, 220, PAPER, 18)}{box(40, 146, 44, 66, SKY, 6)}{box(106, 114, 44, 98, YELLOW, 6)}{box(172, 84, 44, 128, LEAF, 6)}{line('M46 106l70-38 40 8 52-34', 11, CORAL)}{line('M28 212h200', 9)}''',
    # ---- States of a room ----
    'RoomReady': f'''{door(LEAF_LIGHT)}{tick(186, 184, 52)}{shape('M212 28l8 22 22 8-22 8-8 22-8-22-22-8 22-8z', YELLOW, 8)}''',
    'RoomTaken': f'''{door(BLUE)}{person(182, 168, .78, CORAL)}''',
    'RoomDirty': f'''{door(WOOD)}{flat('M66 190c10-8 26 0 22 10s-26 8-22-10zM98 160c6-6 16 0 12 8s-16 2-12-8z', INK)}{move(broom(), 106, 98, .58)}''',
    'RoomBroken': f'''{door(RED)}{line('M62 44l26 24-16 20 24 24-14 26 20 30', 8)}{move(wrench(YELLOW), 98, 86, .6)}''',
    # Brick opening with a striped barrier in front and a hammer.
    'RoomBuilding': f'''{box(28, 14, 140, 222, CLAY, 8)}{line('M34 54h128M34 94h128M34 134h128M96 20v34M62 54v40M132 54v40M96 94v40M62 134v40M132 134v40', 7)}{box(56, 76, 84, 160, GREY, 4)}{line('M28 170v66M214 170v66', 16)}{box(14, 150, 216, 50, YELLOW, 8)}
{flat('M50 155h30l-26 40H24zM112 155h30l-26 40H86zM174 155h30l-26 40h-30z', INK)}{box(14, 150, 216, 50, 'none', 8)}{bar('M190 122l24-56', 8, WOOD)}{shape('M180 32l58 26-12 28-58-26z', GREY)}''',
    'RoomBooked': f'''{door(YELLOW)}{box(122, 132, 118, 104, WHITE, 12)}{shape('M134 132h94a12 12 0 0 1 12 12v24H122v-24a12 12 0 0 1 12-12z', CORAL)}{line('M150 118v26M212 118v26', 12)}{line('M158 200l18 18 30-32', 13, BLUE)}''',
    # A price tag with a coin on it.
    'Price': PRICE_TAG,
    # The same tag, dearer and cheaper.
    'PriceUp': move(PRICE_TAG, 0, 28, .88) + shape('M196 128V74h-30l46-64 40 64h-26v54z', LEAF_LIGHT),
    'PriceDown': move(PRICE_TAG, 0, 28, .88) + shape('M196 10v54h-30l46 64 40-64h-26V10z', SKY),
    # A hanging board with a house on it, and two lamps.
    'NameSign': f'''{line('M22 24h212', 18)}{line('M66 28v44M190 28v44', 9)}{box(10, 72, 236, 134, WOOD, 16)}{box(28, 90, 200, 98, PAPER, 8, 7)}{shape('M88 140l40-34 40 34v34H88z', CORAL, 8)}{star(54, 140, 17, YELLOW, 6)}{star(202, 140, 17, YELLOW, 6)}{line('M88 206v24M168 206v24', 9)}{dot(88, 234, 9, YELLOW, 7)}{dot(168, 234, 9, YELLOW, 7)}''',
    # ---- Things for the rooms ----
    'Fan': f'''{line('M128 150v70', 16)}{box(72, 216, 112, 26, BLUE, 13)}{dot(128, 96, 84, GLASS)}{''.join(move(shape('M0-8C-34-20-36-62-6-68c28-4 32 36 6 60z', SKY, 8), 128, 96, 1, a) for a in (0, 90, 180, 270))}{dot(128, 96, 17, YELLOW)}{dot(128, 178, 11, CORAL, 8)}''',
    'Ac': f'''{box(12, 36, 232, 104, WHITE, 20)}{line('M16 104h224', 9)}{line('M52 122h152', 9)}{line('M196 72h.1', 16, LEAF)}{line('M40 70h70', 8, GREY)}{line('M66 164c-18 22 18 32 0 58M128 164c-18 22 18 32 0 58M190 164c-18 22 18 32 0 58', 14, BLUE)}''',
    # A striped mattress on the floor with a pillow.
    'Mattress': f'''{box(10, 128, 236, 92, WHITE, 24)}{line('M52 136v76M92 136v76M132 136v76M172 136v76M212 136v76', 14, SKY).replace('stroke=', 'stroke-linecap="butt" stroke=')}{line('M14 174h228', 8)}{shape('M34 84c-4-14 6-24 20-20 28 8 56 8 84 0 14-4 24 6 20 20-4 12-4 22 0 34 2 10-6 16-20 14-28-6-56-6-84 0-14 2-22-4-20-14 4-12 4-22 0-34z', YELLOW)}''',
    # A thick mattress cut open, with its springs.
    'SpringBed': f'''{box(12, 60, 232, 50, GLASS, 20)}{line('M54 84v.1M91 84v.1M128 84v.1M165 84v.1M202 84v.1', 12, BLUE)}{box(24, 110, 208, 74, YELLOW, 0)}{''.join(line(f'M{x - 14} 122l28 12-28 12 28 12-28 12', 8) for x in (56, 104, 152, 200))}{box(12, 182, 232, 38, CORAL, 12)}{line('M42 226v12M214 226v12', 18)}''',
    # A wide bed from the front with a high soft headboard.
    'ModernBed': f'''{box(26, 24, 204, 120, LEAF, 22)}{line('M94 30v84M162 30v84', 8)}{box(44, 94, 78, 48, WHITE, 16)}{box(134, 94, 78, 48, WHITE, 16)}{box(18, 134, 220, 82, PAPER, 18)}{shape('M18 160h220v40a16 16 0 0 1-16 16H34a16 16 0 0 1-16-16z', BLUE)}{line('M24 180h208', 9, YELLOW)}{line('M44 220v14M212 220v14', 18)}''',
    # A toilet and a shower on blue tiles.
    'Bathroom': f'''{box(12, 12, 232, 228, GLASS, 18)}{line('M18 88h220M18 164h220M88 18v216M166 18v216', 5, SKY)}{line('M210 236V52a22 22 0 0 0-44 0v12', 12)}{shape('M138 86a28 24 0 0 1 56 0z', YELLOW, 9)}{line('M148 108v14M166 108v26M184 108v14', 9, BLUE)}
{box(30, 84, 44, 72, WHITE)}{shape('M30 156h112c0 32-18 46-36 50v32H56v-30c-16-10-26-26-26-52z', WHITE)}{line('M74 146h66', 13)}''',
    # ---- Places to build ----
    # A piece of empty land with pegs and rope, and a flag.
    'Land': f'''{shape('M12 148v32l116 60 116-60v-32z', CLAY)}{shape('M128 84 244 148 128 210 12 148z', LEAF_LIGHT)}{line('M66 152l8-12M128 188l8-12M176 152l8-12', 8, LEAF)}{line('M112 150V18', 13)}{shape('M116 22l84 28-84 32z', CORAL)}''',
    # A house of two floors with an arrow up.
    'Upstairs': f'''{shape('M34 236V104h140v132z', PAPER)}{shape('M14 104 104 26l90 78z', CLAY)}{line('M34 172h140', 12)}{box(56, 120, 36, 34, YELLOW, 3, 8)}{box(116, 120, 36, 34, YELLOW, 3, 8)}{box(56, 190, 40, 46, WOOD, 3, 8)}{box(116, 190, 36, 28, GLASS, 3, 8)}{shape('M194 224v-84h-24l37-50 37 50h-24v84z', LEAF)}''',
    # A tent stall with a counter and a steaming bowl.
    'Restaurant': f'''{line('M36 70v130M220 70v130', 13)}{steam((106, 124), (138, 120))}{shape('M74 128h96c0 28-18 44-48 44s-48-16-48-44z', BLUE)}{line('M150 124l26-30', 9)}{box(20, 170, 216, 62, WOOD)}{line('M84 176v50M172 176v50', 7)}{awning(13, 24, 230, 24, 5)}''',
    # A glass case with breakfast in it.
    'BreakfastCase': f'''{shape('M44 24h168l24 116H20z', GLASS)}{line('M34 84h188', 8)}{shape('M66 80c0-28 40-28 40 0zM116 80c0-28 40-28 40 0z', FRIED, 8)}{shape('M162 80l18-36 18 36z', YELLOW, 8)}{shape('M46 136c0-32 48-32 48 0z', YELLOW, 8)}{box(104, 114, 48, 24, LEAF, 10, 8)}{shape('M162 118h48c0 14-10 20-24 20s-24-6-24-20z', CORAL, 8)}{box(12, 140, 232, 28, YELLOW)}{box(24, 168, 208, 68, WOOD, 6)}{line('M94 174v56M162 174v56', 7)}''',
    # A roof on posts over the front door, in the rain.
    'Canopy': f'''{box(84, 116, 88, 120, LEAF, 4)}{line('M152 180v.1', 15)}{line('M34 104v132M222 104v132', 14)}{shape('M44 60h168l34 48H10z', BLUE)}{line('M86 64 72 104M128 64v40M170 64l14 40', 7)}{line('M52 16l-8 22M104 16l-8 22M156 16l-8 22M208 16l-8 22', 11, SKY)}{line('M12 238h232', 11)}''',
    # A car in a marked parking bay.
    'Parking': f'''{box(10, 14, 236, 228, '#5A5F66', 20)}{line('M34 34v188M222 34v188M34 34h188', 12, PAPER)}{line('M78 206v20M178 206v20', 24)}{shape('M76 132l14-52a16 16 0 0 1 15-12h46a16 16 0 0 1 15 12l14 52z', GLASS)}{shape('M72 130h112a18 18 0 0 1 18 18v56H54v-56a18 18 0 0 1 18-18z', CORAL)}{dot(80, 164, 11, YELLOW, 7)}{dot(176, 164, 11, YELLOW, 7)}{line('M108 180h40', 11)}''',
    # ---- Guests and reviews ----
    'Happy': face(LEAF_LIGHT, shape('M74 144h108c-4 38-26 54-54 54s-50-16-54-54z', PAPER)),
    'Okay': face(YELLOW, line('M88 166h80', 13)),
    'Unhappy': face(CORAL, line('M82 186c18-34 74-34 92 0', 13), line('M72 78l30 12M184 78l-30 12', 11)),
    # An angry red speech bubble.
    'Complaint': f'''{bubble(RED)}{line('M70 62l36 20M186 62l-36 20', 13, PAPER)}{line('M96 98v.1M160 98v.1', 22, PAPER)}{line('M92 152c14-26 58-26 72 0', 13, PAPER)}''',
    # An open book with a heart.
    'Story': f'''{shape('M12 74h232v152H140c-6 0-10 8-12 8s-6-8-12-8H12z', CLAY)}{shape('M128 78c-24-20-62-24-98-20v144c36-4 74 0 98 20z', PAPER)}{shape('M128 78c24-20 62-24 98-20v144c-36-4-74 0-98 20z', PAPER)}{line('M50 92c20 0 38 4 54 12M50 124c20 0 38 4 54 12M50 156c20 0 38 4 54 12', 8)}{shape('M178 168c-40-24-36-62-14-62 8 0 14 8 14 14 0-6 6-14 14-14 22 0 26 38-14 62z', CORAL, 9)}''',
    # A target with an arrow in the middle.
    'Quest': f'''{dot(114, 142, 98, CORAL)}{dot(114, 142, 64, PAPER)}{dot(114, 142, 30, CORAL)}{line('M114 142 200 56', 13)}{shape('M190 66l2-36 28-20 4 24 24 4-20 28z', YELLOW)}''',
    # Two guests with a suitcase.
    'Guests': f'''{person(178, 122, 1, YELLOW, SKIN_DARK, '#4B3022')}{person(92, 134, 1.12, BLUE)}{line('M176 176v-18h36v18', 9)}{box(152, 176, 86, 62, CORAL, 12)}{line('M176 180v54M214 180v54', 7)}''',
    'Trophy': f'''{line('M72 52H28c0 50 18 72 58 76M184 52h44c0 50-18 72-58 76', 32)}{line('M72 52H28c0 50 18 72 58 76M184 52h44c0 50-18 72-58 76', 13, YELLOW)}{line('M128 152v44', 30)}{shape('M64 24h128v52c0 50-24 82-64 82S64 126 64 76z', YELLOW)}{star(128, 82, 34, CORAL, 8)}{box(76, 192, 104, 42, WOOD)}''',
    'Star': star(128, 136, 120, YELLOW, 11) + line('M96 128l12-30', 12, PAPER),
    'Gift': f'''{shape('M128 78C96 78 58 72 60 42c2-28 52-26 68 36zM128 78c32 0 70-6 68-36-2-28-52-26-68 36z', YELLOW)}{box(28, 126, 200, 112, CORAL)}{box(14, 78, 228, 52, CORAL)}{box(106, 78, 44, 160, YELLOW, 0)}''',
    'Lock': f'''{line('M70 118V80a58 58 0 0 1 116 0v38', 38)}{line('M70 118V80a58 58 0 0 1 116 0v38', 18, GREY)}{box(30, 110, 196, 130, YELLOW, 24)}{line('M128 164v34', 14)}{dot(128, 160, 14, INK)}''',
    # ---- Work ----
    'Broom': broom() + line('M196 178v.1M222 206v.1M186 226v.1', 18, WOOD),
    'Wrench': wrench(),
    # A pan on a gas flame.
    'Cooking': f'''{steam((78, 70), (112, 58), (146, 70))}{line('M188 108l48-24', 22)}{shape('M58 90c0-20 24-26 34-14 10-16 38-14 44 2 14-12 38-2 36 16z', YELLOW)}{shape('M18 94h194c0 52-38 78-97 78S18 146 18 94z', '#5A5F66')}{line('M48 116c4 14 14 24 28 28', 9, GREY)}
{shape('M62 232c-14-24 6-30 4-50 18 8 22 20 22 28 6-8 22-20 22-36 24 12 28 28 26 38 8-4 12-14 14-26 18 16 22 32 12 46z', CORAL)}{line('M36 238h158', 11)}''',
    # A washing machine with water and bubbles.
    'Washing': f'''{box(26, 14, 204, 226, WHITE, 18)}{line('M30 70h196', 9)}{line('M58 42h50', 14, SKY)}{dot(164, 42, 10, CORAL, 7)}{dot(196, 42, 10, YELLOW, 7)}{dot(128, 154, 66, GLASS)}{shape('M66 148c20-18 40 14 62 0s42-14 62 0a62 62 0 0 1-124 0z', BLUE, 8)}{dot(114, 122, 9, WHITE, 6)}{dot(146, 112, 12, WHITE, 6)}''',
    # ---- Trouble ----
    'PowerCut': f'''<g transform="translate(-22 0)">{shape('M128 14a78 78 0 0 0-46 141c10 8 14 17 14 29h64c0-12 4-21 14-29A78 78 0 0 0 128 14z', GREY)}{box(92, 184, 72, 26, WHITE)}{shape('M106 210h44c0 18-10 28-22 28s-22-10-22-28z', INK)}{line('M104 98l24 22 24-22M128 120v58', 9)}</g>{move(slash(), -14)}{bolt(218, 60, .66)}''',
    'WaterCut': f'''{line('M92 62h84M134 62v30', 18)}{shape('M12 92h40v14h122c36 0 58 22 58 62h-50c0-14-8-20-20-20H52v14H12z', GREY)}{move(slash(), 256).replace('scale(1)', 'scale(-1 1)')}{drop(206, 206, .84)}''',
    'WifiCut': f'''{line('M28 108c56-58 144-58 200 0', 36)}{line('M28 108c56-58 144-58 200 0', 17, BLUE)}{line('M64 150c36-36 92-36 128 0', 36)}{line('M64 150c36-36 92-36 128 0', 17, BLUE)}{dot(128, 200, 25, BLUE)}{slash()}''',
    # A loudspeaker with sound waves.
    'Noise': f'''{shape('M20 94h48l68-58v184l-68-58H20z', YELLOW)}{line('M68 98v60', 8)}{line('M168 90c20 22 20 54 0 76M200 58c40 40 40 100 0 140', 17, RED)}''',
    # A smiling house with sparkles.
    'AllGood': f'''{shape('M46 234V112h164v122z', YELLOW)}{shape('M16 122 128 28l112 94z', LEAF)}{line('M100 152v8M156 152v8', 17)}{shape('M88 180h80c-4 26-20 34-40 34s-36-8-40-34z', PAPER, 9)}{shape('M42 16l7 20 20 7-20 7-7 20-7-20-20-7 20-7zM216 20l6 16 16 6-16 6-6 16-6-16-16-6 16-6z', YELLOW, 7)}''',
    # ---- Signs ----
    'Calendar': f'''{box(18, 34, 220, 204, WHITE, 20)}{shape('M38 34h180a20 20 0 0 1 20 20v38H18V54a20 20 0 0 1 20-20z', RED)}{line('M76 14v42M180 14v42', 16)}{line('M66 126h.1M108 126h.1M150 126h.1M66 162h.1M108 162h.1M192 162h.1M66 198h.1M108 198h.1M150 198h.1', 20, SKY)}{line('M192 126h.1', 20, SKY)}{dot(150, 162, 19, CORAL, 8)}''',
    'Message': f'''{shape('M100 82h118a26 26 0 0 1 26 26v66a26 26 0 0 1-26 26v36l-42-36h-76a26 26 0 0 1-26-26v-66a26 26 0 0 1 26-26z', LEAF_LIGHT)}{shape('M38 16h128a26 26 0 0 1 26 26v64a26 26 0 0 1-26 26H82l-40 36v-36h-4a26 26 0 0 1-26-26V42a26 26 0 0 1 26-26z', WHITE)}{line('M58 74v.1M102 74v.1M146 74v.1', 22, BLUE)}''',
    'Yes': tick(128, 128, 112),
    'No': cross(128, 128, 112),
    # A house with a guest in every window and a no entry sign.
    'Full': f'''{shape('M28 236V96h180v140z', PAPER)}{shape('M10 98 118 18l108 80z', CLAY)}{''.join(box(x, y, 46, 48, YELLOW, 3, 8) + flat(f'M{x + 8} {y + 44}c0-26 30-26 30 0z', INK) + f'<circle cx="{x + 23}" cy="{y + 18}" r="10" fill="{INK}" stroke="none"/>' for x, y in ((52, 112), (126, 112), (52, 176)))}{dot(188, 186, 54, RED)}{line('M162 186h52', 20, WHITE)}''',
    # A guest who frowns at a price tag.
    'TooExpensive': f'''{person(82, 122, 1.22, BLUE)}{line('M66 98v6M98 98v6', 11)}{line('M68 130c8-12 24-12 32 0', 9)}{move(PRICE_TAG, 112, 98, .54)}{line('M176 22v36', 18, RED)}{line('M176 84v.1', 20, RED)}''',
    # An outline where the air conditioner should be, with a red cross.
    'NoFacility': f'''{box(14, 30, 228, 104, GREY, 20).replace('/>', ' stroke-dasharray="24 19"/>')}{line('M44 100h168', 9)}{line('M66 158c-14 18 14 28 0 48', 12, SKY)}{cross(166, 178, 60)}''',
    # A guest who leaves with a suitcase.
    'WalkAway': f'''{bar('M84 162 58 226M92 162l34 26 0 42', 16, INK)}{shape('M58 90c10-14 48-14 56 4l8 74H54z', CORAL)}{dot(96, 44, 32, SKIN)}{shape('M66 50c-8-36 22-50 48-36 10 4 14 10 12 18-14 2-24 0-32-4-2 12-10 20-28 22z', HAIR)}{line('M112 42v6', 11)}{bar('M88 104l22 38 36 8', 14, CORAL)}{line('M136 164v-14h36v14', 9)}{box(118, 164, 74, 60, BLUE, 10)}{line('M140 168v52M170 168v52', 7)}{shape('M156 78h40V54l50 42-50 42v-24h-40z', YELLOW)}''',
    # ---- Outside and furniture ----
    'Garden': f'''{shape('M26 196c-26-34 0-70 28-66 4-42 64-46 72-8 14-12 44-2 40 24 34-8 58 24 36 50z', LEAF)}{line('M196 196v-70', 12)}{flower(196, 92, 25, CORAL)}{flower(78, 146, 18, PAPER)}{''.join(shape(f'M{x} 238v-54l17-18 17 18v54z', WOOD, 9) for x in (14, 62, 110, 158, 206))}''',
    'Bench': f'''{line('M46 150v88M210 150v88', 18)}{line('M40 60v90M216 60v90', 16)}{box(14, 42, 228, 32, WOOD)}{box(14, 88, 228, 32, WOOD)}{box(8, 144, 240, 34, FRIED)}''',
    # A string of coloured lamps.
    'Lights': f'''{line('M10 40c50 60 186 60 236 0', 10)}{''.join(move(box(-14, 0, 28, 24, INK, 4) + shape('M-12 24h24c26 18 22 72-12 72s-38-54-12-72z', c), x, y, 1.06) for x, y, c in ((52, 66, YELLOW), (128, 82, CORAL), (204, 66, LEAF_LIGHT)))}{line('M20 178l-6 14M52 184v16M96 204l-6 14M128 206v18M160 204l6 14M204 184v16M236 178l6 14', 10, YELLOW)}''',
    # A tin of paint with a brush.
    'Paint': f'''{line('M40 104c0-90 136-90 136 0', 9)}{shape('M22 104h172v116a18 18 0 0 1-18 18H40a18 18 0 0 1-18-18z', GREY)}{shape('M24 112c14 14 30 16 46 18v44a13 13 0 0 0 26 0v-42h26v18a13 13 0 0 0 26 0v-22c18-2 32-8 46-16v-6c-40 26-130 26-170 0z', BLUE, 8)}<ellipse cx="108" cy="104" rx="86" ry="26" fill="{BLUE}"/>{move(box(-13, -92, 26, 66, WOOD, 11) + box(-27, -34, 54, 28, YELLOW, 5) + shape('M-25-6h50v44c-16 12-34 12-50 0z', CORAL), 196, 118, 1, 24)}''',
    # A roofed terrace with a chair and a table.
    'Terrace': f'''{line('M40 90v112M216 90v112', 15)}{shape('M52 30h152l42 60H10z', CLAY)}{line('M30 62h196', 7)}{line('M62 120v80M62 164h48v36', 13)}{line('M166 156v44', 13)}{line('M138 152h56', 17)}{box(154, 122, 26, 26, YELLOW, 5, 8)}{box(12, 202, 232, 34, WOOD)}{line('M70 206v26M128 206v26M186 206v26', 7)}''',
    # A signpost by the road with two arms.
    'RoadSign': f'''{bar('M124 22v210', 14, WOOD)}{shape('M40 36h152l46 34-46 34H40z', YELLOW)}{shape('M206 122H70l-46 32 46 32h136z', LEAF_LIGHT)}{shape('M64 70l26-22 26 22v20H64z', CORAL, 7)}{line('M136 70h52M90 154h84', 10)}{line('M70 238h112', 13)}''',
    # A window with curtains.
    'Curtains': f'''{box(42, 40, 172, 172, SKY, 4)}{line('M128 44v164M46 130h164', 8)}{shape('M22 34h84c0 60-14 96-44 114 14 22 18 48 14 84H22z', CORAL)}{shape('M234 34h-84c0 60 14 96 44 114-14 22-18 48-14 84h54z', CORAL)}{line('M48 40v96M206 40v96M46 168v58M210 168v58', 7)}{line('M24 150h48M232 150h-48', 13, YELLOW)}{line('M12 28h232', 18)}''',
    # Round stepping stones through grass.
    'YardStone': f'''{box(12, 12, 232, 232, LEAF_LIGHT, 34)}<ellipse cx="88" cy="196" rx="54" ry="32" fill="{GREY}"/><ellipse cx="166" cy="136" rx="46" ry="27" fill="{PAPER}"/><ellipse cx="96" cy="88" rx="38" ry="22" fill="{GREY}"/><ellipse cx="160" cy="48" rx="28" ry="16" fill="{PAPER}"/>{line('M36 60l8-16M50 62l2-16M196 206l8-18M212 210l2-18M36 140l8-16M212 86l6-16', 8, LEAF)}''',
    # Three clay pots with small plants.
    'Pots': f'''{leaf(62, 150, -28, .62)}{leaf(62, 150, 28, .62)}{leaf(194, 150, -28, .62, LEAF_LIGHT)}{leaf(194, 150, 28, .62, LEAF_LIGHT)}{pot(62, 160, .92)}{pot(194, 160, .92, FRIED)}{line('M128 150V92', 11)}{flower(128, 62, 27, CORAL)}{leaf(128, 152, -58, .5)}{leaf(128, 152, 58, .5)}{pot(128, 156, 1.02, BLUE)}''',
    # An open door with light behind it.
    'Doorway': f'''{box(28, 12, 150, 226, WOOD, 6)}{box(50, 34, 106, 204, YELLOW, 2)}{shape('M156 34l76 26v178l-76-6z', LEAF)}{line('M210 146v14', 14)}{line('M178 78l32 10v34l-32-6z', 7)}{shape('M58 206h90l22 32H36z', CORAL, 8)}''',
    # A gate with two pillars and lamps.
    'Entrance': f'''{shape('M58 112c30-24 50-28 70-28s40 4 70 28v116H58z', LEAF_LIGHT)}{line('M128 88v140M82 100v126M105 92v134M151 92v134M174 100v126M60 164h136', 9)}{box(14, 92, 48, 146, PAPER)}{box(194, 92, 48, 146, PAPER)}{box(8, 72, 60, 26, CLAY)}{box(188, 72, 60, 26, CLAY)}{dot(38, 42, 25, YELLOW)}{dot(218, 42, 25, YELLOW)}{box(112, 150, 32, 28, YELLOW, 6, 8)}''',
    # A batik shirt.
    'Uniform': f'''{shape('M88 24 34 44 8 112l44 20 12-24v128h128V108l12 24 44-20-26-68-54-20c-12 24-68 24-80 0z', BLUE)}{shape('M88 24l40 46 40-46-14-6h-52z', PAPER, 9)}{line('M128 74v158', 8)}{''.join(move(shape('M0-18 16 0 0 18-16 0z', YELLOW, 6), x, y) for x, y in ((94, 106), (94, 156), (94, 206), (162, 156), (162, 206)))}{box(146, 92, 34, 24, WHITE, 4, 7)}{line('M34 86l12 6M222 86l-12 6', 9, YELLOW)}''',
    # A receptionist behind the counter with a bell.
    'Reception': f'''{person(104, 92, 1.06, LEAF)}{line('M92 70v5M118 70v5', 10)}{line('M96 92c6 6 12 6 18 0', 7)}{shape('M166 150a32 32 0 0 1 64 0z', YELLOW)}{line('M198 112v-6', 13)}{box(8, 150, 240, 30, FRIED)}{box(22, 180, 212, 58, WOOD, 4)}{star(128, 210, 19, YELLOW, 7)}''',
    # A desk with a drawer, a lamp and a chair-side leg.
    'Desk': f'''{line('M56 104V62l44-30', 13)}{shape('M84 14l54 34-16 24-62-30z', CORAL)}{box(30, 98, 56, 18, CORAL, 8)}{box(142, 82, 76, 34, SKY, 5)}{line('M156 98h40', 7)}{box(8, 116, 240, 28, WOOD)}{line('M32 148v90', 18)}{box(142, 144, 90, 92, FRIED, 4)}{line('M146 190h82', 8)}{line('M187 168v.1M187 214v.1', 15)}''',
    # One big plant with broad leaves in a white pot.
    'Plant': f'''{leaf(128, 164, -76, .98, LEAF_LIGHT)}{leaf(128, 164, 76, .98, LEAF_LIGHT)}{leaf(128, 164, -38, 1.24)}{leaf(128, 164, 38, 1.24)}{leaf(128, 164, 0, 1.52, LEAF_LIGHT)}{pot(128, 162, .98, WHITE)}{line('M98 206h60', 9, BLUE)}''',
    'Wardrobe': f'''{line('M56 230v10M200 230v10', 20)}{box(30, 24, 196, 206, WOOD, 6)}{box(16, 12, 224, 28, FRIED)}{line('M128 40v190M34 184h188', 9)}{box(50, 60, 56, 104, GLASS, 4, 8)}{line('M66 96l22-20', 8, WHITE)}{box(150, 60, 56, 104, FRIED, 4, 8)}{line('M114 124v14M142 124v14', 10)}{line('M80 208h.1M176 208h.1', 14)}''',
    # A television on a low cabinet, with a hill and a sun.
    'Television': f'''{line('M128 152v24', 24)}{box(12, 18, 232, 142, INK, 14)}{box(28, 34, 200, 110, SKY, 4, 6)}{dot(180, 66, 16, YELLOW, 6)}{shape('M30 142c30-60 66-70 96-28 22-30 60-26 100 28z', LEAF, 7)}{box(20, 178, 216, 48, WOOD)}{line('M128 184v38', 8)}{line('M104 202h.1M152 202h.1', 13)}{line('M44 232v8M212 232v8', 16)}''',
    'Fridge': f'''{line('M76 232v8M180 232v8', 20)}{box(48, 12, 160, 220, SKY, 20)}{line('M52 90h152', 10)}{line('M78 42v26M78 116v46', 13)}{shape('M160 126c-22-14-20-34-8-34 4 0 8 4 8 8 0-4 4-8 8-8 12 0 14 20-8 34z', CORAL, 6).replace('<path', '<path transform="translate(0 26)"')}{line('M178 38v14', 9, WHITE)}''',
    # A dashed empty square with a plus.
    'EmptyPlace': f'''{box(16, 16, 224, 224, PAPER, 26).replace('/>', ' stroke-dasharray="30 21.5"/>')}{bar('M128 76v104M76 128h104', 24, LEAF_LIGHT)}''',
    # A folded map with a road and a pin.
    'Map': f'''{shape('M14 66l76-26 76 26 76-26v166l-76 26-76-26-76 26z', PAPER)}{flat('M94 46l68 24v156l-68-24z', LEAF_LIGHT)}{line('M40 188c40-50 60 20 92-30', 11, CORAL)}{line('M90 40v166M166 66v166', 8)}{shape('M166 160c-36-46-52-66-52-92a52 52 0 0 1 104 0c0 26-16 46-52 92z', RED)}{dot(166, 68, 19, PAPER, 8)}''',
    # A small clinic with a green cross.
    'Clinic': f'''{shape('M22 238V104h212v134z', WHITE)}{box(10, 82, 236, 30, LEAF)}{box(74, 14, 108, 108, PAPER, 16)}{shape('M116 32h24v24h24v24h-24v24h-24V80H92V56h24z', LEAF, 8)}{box(100, 156, 56, 82, SKY, 3)}{line('M128 160v74', 7)}{box(42, 146, 36, 38, YELLOW, 3, 8)}{box(178, 146, 36, 38, YELLOW, 3, 8)}''',
}

if __name__ == '__main__':
    out = Path(sys.argv[1] if len(sys.argv) > 1 else Path(__file__).parent)
    for name, body in ICONS.items():
        (out / f'{name}.svg').write_text(
            '<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="0 0 256 256">'
            f'<g stroke="{INK}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round">{body}</g></svg>\n')
