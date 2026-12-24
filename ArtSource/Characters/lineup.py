"""Draws the character pictures. Needs Blender's Python and ArtSource/Rooms/kamar_01.py (pull request 6).

blender -b -P lineup.py -- first|special|everyday [faces] OUTPUT_FOLDER
"""
import sys
from pathlib import Path
HERE=Path(__file__).resolve().parent; OUT=Path(sys.argv[-1]).resolve()
src=open(HERE.parent/'Rooms'/'kamar_01.py').read().replace('\n\nmain()\n','\n'); exec(src)
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
for c in list(bpy.data.collections): bpy.data.collections.remove(c)
build_view(); bpy.data.objects["Preview ground"].hide_render=True
W=group("World"); S=bpy.context.scene
exec(open(HERE/'people.py').read())
COLOURS["Latar"]="E9DFC6"
Part("Floor","Latar").box((0,0,-.1),(40,40,.1)).place(W); 
MODE=[a for a in sys.argv if a in("first","special","everyday")][0]
MAIN=["Pemilik","Pak RT","Bu Sri","Sari","Mbak Wulan","Mas Bagus","Mbak Nia"]
NEW=[k for k in PEOPLE if k not in MAIN]
if MODE=="everyday":
    for n in range(16): PEOPLE[f"Tamu {n+1:02d}"]=everyday(n)
NAMES={"first":MAIN,"special":NEW,"everyday":[f"Tamu {n+1:02d}" for n in range(16)]}[MODE]
X=dict(zip(NEW,(-4.0,-2.85,-1.75,-.75,-.12,.45,1.55,2.65,3.8)))
objs={k:person(k,(X[k],0,0) if MODE=="special" else ((i-3)*.9,0,0) if MODE=="first" else ((i%8-3.5)*.88+(.22 if i<8 else -.22),2.1 if i<8 else -.6,0),6*(-1)**i) for i,k in enumerate(NAMES)}
for k,o in objs.items(): o.data.calc_loop_triangles(); print("TRI",k,len(o.data.loop_triangles),"height",round(o.dimensions.z,2))
bpy.data.objects["Sun"].rotation_euler=(math.radians(48),0,math.radians(-28))
S.world.node_tree.nodes["Background"].inputs[0].default_value=(.85,.8,.7,1)
c=S.camera; S.cycles.samples=32
def shot(name,f,dist,down,fov,w,h):
    d=math.radians(down); c.location=Vector(f)+dist*Vector((0,-math.cos(d),math.sin(d))); c.rotation_euler=(math.pi/2-d,0,0); c.data.angle=math.radians(fov)
    S.render.resolution_x,S.render.resolution_y=w,h; S.render.filepath=str(OUT/f"{name}.png"); bpy.ops.render.render(write_still=True)
if "faces" in sys.argv:
    S.render.film_transparent=True; bpy.data.objects["Floor"].hide_render=True
    for k,o in objs.items():
        for q in objs.values(): q.hide_render=q is not o
        o.rotation_euler.z=math.radians(10); z=1.24*PEOPLE[k].get("height",1)+.02
        shot("face-"+k.replace(" ","-").lower(),(o.location.x,0,z),6,4,8.6,480,480)
elif MODE=="first": shot("lineup",(0,0,.88),9,8,16.5,2100,800)
elif MODE=="special": shot("line-special",(0,0,.9),11,8,14.6,2600,800)
else: shot("line-everyday",(0,.7,.85),13,24,17.2,2400,1100)
