"""Draws the nine app icons of the phone as 256 x 256 SVG files."""
import math
INK,PAPER,CORAL,YEL,GREEN,BLUE,ORANGE,WHITE,RED,WOOD='#2B2F36','#FBF6EA','#F2705B','#F0C64A','#4E8B63','#2F7FB8','#F4A340','#FFFFFF','#C23A3F','#B98553'
def star(x,y,r,fill=YEL,w=9):
    p=' '.join(f'{x+math.sin(math.pi*i/5)*(r if i%2==0 else r*.48):.1f},{y-math.cos(math.pi*i/5)*(r if i%2==0 else r*.48):.1f}' for i in range(10))
    return f'<polygon points="{p}" fill="{fill}" stroke-width="{w}"/>'
def person(x,y,s,shirt,skin,hair,extra=''):
    return f'<g transform="translate({x} {y}) scale({s})"><path d="M-58 92v-12c0-36 24-56 58-56s58 20 58 56v12z" fill="{shirt}"/><circle cx="0" cy="-20" r="42" fill="{skin}"/><path d="M-43-22c-4-34 16-54 43-54s47 20 43 54c-18-6-24-16-28-24-12 12-34 20-58 24z" fill="{hair}"/>{extra}</g>'
ICONS={
'uang':f'''<rect x="22" y="52" width="196" height="112" rx="16" fill="{GREEN}" transform="rotate(-8 120 108)"/>
<rect x="24" y="82" width="202" height="116" rx="16" fill="#7DB88E"/><circle cx="118" cy="140" r="31" fill="{PAPER}"/><path d="M52 112v.1M52 168v.1M198 112v.1" stroke-width="15"/>
<circle cx="190" cy="188" r="47" fill="{YEL}"/><circle cx="190" cy="188" r="28" fill="none" stroke-width="7"/><path d="M190 175v26" stroke-width="10"/>''',
'ulasan':f'''<path d="M52 30h152a30 30 0 0 1 30 30v92a30 30 0 0 1-30 30h-74l-52 46v-46H52a30 30 0 0 1-30-30V60a30 30 0 0 1 30-30z" fill="{PAPER}"/>{star(128,108,62)}''',
'terlewat':f'''<path d="M74 78V54a20 20 0 0 1 20-20h36a20 20 0 0 1 20 20v24" fill="none" stroke-width="13"/><rect x="24" y="76" width="176" height="138" rx="24" fill="{ORANGE}"/><path d="M66 78v134M158 78v134" stroke-width="9"/>
<path d="M62 226v4M162 226v4" stroke-width="20"/><path d="M118 126h62v-30l56 50-56 50v-30h-62z" fill="{WHITE}"/>''',
'saran':f'''<path d="M128 20a78 78 0 0 0-46 141c10 8 14 17 14 29h64c0-12 4-21 14-29A78 78 0 0 0 128 20z" fill="{YEL}"/><path d="M104 104l24 20 24-20M128 124v62" fill="none" stroke-width="9"/><rect x="92" y="188" width="72" height="24" rx="10" fill="#D9DBDD"/><path d="M106 214h44c0 14-10 22-22 22s-22-8-22-22z" fill="{INK}"/><path d="M18 98h14M224 98h14M38 28l11 11M218 28l-11 11" stroke-width="12"/>''',
'usaha':f'''<rect x="22" y="164" width="60" height="68" rx="9" fill="#7FB4CF"/><rect x="98" y="122" width="60" height="110" rx="9" fill="{BLUE}"/><rect x="174" y="80" width="60" height="152" rx="9" fill="{CORAL}"/>
{star(204,42,31,YEL,8)}<path d="M26 126 104 58" fill="none" stroke-width="15"/><path d="M62 48h48v48" fill="none" stroke-width="15"/>''',
'tim':person(68,122,.8,BLUE,'#C08A5E','#26211F')+person(188,122,.8,YEL,'#DBA67C','#4B3022')+person(128,134,1.06,CORAL,'#D0986D','#26211F'),
'kamar':f'''<path d="M24 52v174M232 142v84" stroke-width="20"/><path d="M34 144h188v52H34z" fill="{WOOD}"/><path d="M34 112h188a10 10 0 0 1 10 10v32H34z" fill="{WHITE}"/><path d="M108 104h92a32 32 0 0 1 32 32v34H108z" fill="{GREEN}"/><path d="M108 128h122" stroke="{PAPER}" stroke-width="9"/><rect x="40" y="82" width="62" height="40" rx="17" fill="{PAPER}"/>''',
'belanja':f'''<path d="M66 116 100 34M190 116 156 34" fill="none" stroke-width="15"/><path d="M150 100c-6-40 14-64 44-70 4 34-8 58-30 72z" fill="{GREEN}"/><rect x="78" y="62" width="50" height="60" rx="10" fill="{WHITE}"/><path d="M30 120h196l-20 92a22 22 0 0 1-22 18H72a22 22 0 0 1-22-18z" fill="{CORAL}"/><rect x="16" y="102" width="224" height="34" rx="15" fill="{YEL}"/><path d="M92 160v42M128 160v42M164 160v42" stroke-width="12"/>''',
'bank':f'''<path d="M128 20 236 80v20H20V80z" fill="{YEL}"/><circle cx="128" cy="68" r="14" fill="{PAPER}" stroke-width="8"/><rect x="40" y="100" width="30" height="92" fill="{PAPER}"/><rect x="113" y="100" width="30" height="92" fill="{PAPER}"/><rect x="186" y="100" width="30" height="92" fill="{PAPER}"/><rect x="28" y="190" width="200" height="22" rx="6" fill="#D9DBDD"/><rect x="16" y="210" width="224" height="26" rx="8" fill="{BLUE}"/>''',
}
if __name__=='__main__':
    from pathlib import Path; import sys
    out=Path(sys.argv[1] if len(sys.argv)>1 else Path(__file__).parent)
    for n,body in ICONS.items():
        (out/f'{n}.svg').write_text(f'<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="0 0 256 256"><g stroke="{INK}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round">{body}</g></svg>\n')
