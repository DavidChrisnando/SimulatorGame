"""Draws white icons of 128 x 128 for the signs above the doors and the screen. The game gives them their colour."""
import sys
from pathlib import Path

# W is a filled shape, L is a line, K cuts a piece out.
W, L, K = 'fill="#fff"', 'fill="none" stroke="#fff" stroke-linecap="round" stroke-linejoin="round"', 'fill="#000"'
KL = L.replace('#fff', '#000')
ICONS = {
    # A round tick.
    'Free': f'<path d="M24 68l28 28 54-62" {L} stroke-width="20"/>',
    # A person with a neck and shoulders.
    'Occupied': f'<circle cx="64" cy="38" r="25" {W}/><path d="M16 114c0-30 18-44 48-44s48 14 48 44c0 4-3 6-6 6H22c-3 0-6-2-6-6z" {W}/>',
    # A broom with bristles, and dust.
    'Dirty': f'<path d="M108 14 72 58" {L} stroke-width="12"/><path d="M52 48l34 28-9 12-36-30z" {W}/><path d="M36 64l37 30-17 24c-20 0-38-14-46-30z" {W}/><path d="M42 78 28 96M55 88 44 107" {KL} stroke-width="5"/><circle cx="92" cy="110" r="6" {W}/><circle cx="110" cy="98" r="5" {W}/>',
    # An hourglass with sand.
    'Working': f'<path d="M26 14h76M26 114h76" {L} stroke-width="13"/><path d="M34 20h60c0 24-10 32-22 44 12 12 22 20 22 44H34c0-24 10-32 22-44-12-12-22-20-22-44z" {W}/><path d="M46 28h36c-2 8-6 13-10 18H56c-4-5-8-10-10-18zM64 74c8 6 14 11 17 20-10-6-24-6-34 0 3-9 9-14 17-20z" {K}/>',
    # Two folded sheets with a pillow on top.
    'Sheet': f'<path d="M34 18c20 5 40 5 60 0 8 10 8 22 0 32-20-5-40-5-60 0-8-10-8-22 0-32z" {W}/><path d="M22 58h76a14 14 0 0 1 0 28H22c-6 0-10-4-10-8V66c0-4 4-8 10-8zM22 92h84a14 14 0 0 1 0 26H22c-6 0-10-3-10-7v-12c0-4 4-7 10-7z" {W}/><path d="M26 72h66M26 105h72" {KL} stroke-width="5"/>',
    # A wrench.
    'Broken': f'<path d="M116 40a32 32 0 0 1-43 30L36 110a13 13 0 0 1-18-18l40-37A32 32 0 0 1 96 13L78 32l3 15 15 3z" {W}/><circle cx="28" cy="100" r="5" {K}/>',
    # The bell of a reception desk, ringing.
    'Request': f'<path d="M16 88a48 46 0 0 1 96 0z" {W}/><rect x="8" y="95" width="112" height="16" rx="8" {W}/><path d="M64 30v12" {L} stroke-width="8"/><circle cx="64" cy="27" r="9" {W}/><path d="M34 78c2-12 9-20 20-23" {KL} stroke-width="6"/><path d="M22 34 14 24M106 34l8-10" {L} stroke-width="8"/>',
    # A calendar with a tick on the day.
    'Reserved': f'<rect x="12" y="22" width="104" height="96" rx="14" {W}/><path d="M40 10v22M88 10v22" {KL} stroke-width="20"/><path d="M40 12v18M88 12v18" {L} stroke-width="10"/><rect x="23" y="48" width="82" height="59" rx="5" {K}/><path d="M44 78l14 14 27-28" {L} stroke-width="11"/>',
    # A hammer with a claw.
    'Building': f'<path d="M24 112 66 62" {L} stroke-width="17"/><path d="M46 38 66 18c14-10 30-8 40 0-10 0-16 4-18 10l24 24-18 18-20-18-10 8z" {W}/>',
    # A roll seen from its side, with a loose end.
    'Paper': f'<path d="M36 14h56c14 0 24 14 24 32v66l-10-7-10 7-10-7-10 7V46H36z" {W}/><ellipse cx="36" cy="46" rx="24" ry="32" {W}/><ellipse cx="36" cy="46" rx="9" ry="13" {K}/><path d="M66 24c5 14 5 30 0 46" {KL} stroke-width="5"/>',
    # A phone with four apps.
    'Phone': f'<rect x="28" y="6" width="72" height="116" rx="15" {W}/><rect x="38" y="22" width="52" height="78" rx="4" {K}/><rect x="44" y="30" width="17" height="17" rx="5" {W}/><rect x="67" y="30" width="17" height="17" rx="5" {W}/><rect x="44" y="53" width="17" height="17" rx="5" {W}/><rect x="67" y="53" width="17" height="17" rx="5" {W}/><path d="M56 111h16" {KL} stroke-width="6"/>',
    # A speech bubble with a star.
    'Review': f'<path d="M26 12h76a16 16 0 0 1 16 16v48a16 16 0 0 1-16 16H62l-26 26V92H26a16 16 0 0 1-16-16V28a16 16 0 0 1 16-16z" {W}/><path d="M64 22l9 19 21 3-15 14 4 21-19-10-19 10 4-21-15-14 21-3z" {K}/>',
}


def svg(name, body):
    return ('<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">'
            f'<mask id="{name}" maskUnits="userSpaceOnUse" x="0" y="0" width="128" height="128">{body}</mask>'
            f'<rect width="128" height="128" fill="#fff" mask="url(#{name})"/></svg>\n')


if __name__ == '__main__':
    out = Path(sys.argv[1] if len(sys.argv) > 1 else Path(__file__).parent)
    for name, body in ICONS.items():
        (out / f'{name}.svg').write_text(svg(name, body))
