"""Seven characters for Hotel Juragan, each with their own face, hair, body and clothes. Front is -Y. About 1.65 m tall."""
import math
COLOURS.update({"Kulit 5":"F0C7A2","Kulit 6":"A6724C","Pirang":"D9A651","Tembaga":"A8542E","Putih Kain":"F4F1E8","Biru Muda":"8FBFD9","Lavender":"B9A3D6","Zaitun":"7A8450","Peach":"F2B48C","Mint":"9FD0B5","Koper":"3E8E8A","Kulit 1":"D0986D","Kulit 2":"C08A5E","Kulit 3":"DBA67C","Kulit 4":"B37D54","Bibir":"9A4A3C","Pipi":"D98268","Mata":"241E1C","Putih Mata":"FFFDF7","Hitam":"26211F","Uban":"A9A6A0","Cokelat":"4B3022","Jingga":"E08A2E","Topi":"F0C64A","Biru RT":"3E6C93","Hijab":"E79AA8","Toska":"2F9A94","Ungu":"6E5AA6","Merah Muda":"D9608A","Krem":"EFE3C8","Jins":"3B4F70","Hijau":"3F7D5E","Marun":"8A2F3B","Kuning":"EDBE3C","Abu":"6B6F75","Tas":"C8553D","Merah":"C23A3F","Malam":"2C3148","Karamel":"8A5A34","Blazer":"74304A","Koral":"F2705B"})
class Body(Part):
    def __init__(s,name): super().__init__(name); s.materials=[]
    def m(s,c):
        if c not in s.materials: s.materials.append(c)
        return s.materials.index(c)
    def lathe(s,at,profile,c,sides=18,wide=1.0,deep=1.0,turn=(0,0,0)):
        p=bmesh.new(); rings=[[p.verts.new((math.cos(math.tau*i/sides)*r*wide,math.sin(math.tau*i/sides)*r*deep,z)) for i in range(sides)] for r,z in profile]
        for a,b in zip(rings,rings[1:]):
            for i in range(sides): p.faces.new((a[i],a[(i+1)%sides],b[(i+1)%sides],b[i]))
        p.faces.new(rings[0][::-1]); p.faces.new(rings[-1]); return s._merge(p,at,0,turn,s.m(c))
    def egg(s,at,size,c,turn=(0,0,0),cols=16,rows=10,keep=None):
        p=bmesh.new(); bmesh.ops.create_uvsphere(p,u_segments=cols,v_segments=rows,radius=1)
        if keep:
            bad=[f for f in p.faces if not keep(f.calc_center_median())]; bmesh.ops.delete(p,geom=bad,context="FACES")
        for v in p.verts: v.co=Vector((v.co.x*size[0]/2,v.co.y*size[1]/2,v.co.z*size[2]/2))
        return s._merge(p,at,0,turn,s.m(c))
    def limb(s,a,b,r1,r2,c,sides=10):
        a,b=Vector(a),Vector(b); d=b-a; q=d.to_track_quat("Z","Y").to_matrix().to_4x4(); p=bmesh.new()
        bmesh.ops.create_cone(p,cap_ends=True,segments=sides,radius1=r1,radius2=r2,depth=d.length)
        for f in p.faces: f.material_index=s.m(c)
        return s._join(p,Matrix.Translation((a+b)/2)@q)
    def curve(s,points,r,c):
        for a,b in zip(points,points[1:]): s.limb(a,b,r,r,c,6)
        for p in points: s.egg(p,(r*2,)*3,c,cols=6,rows=4)
        return s
def smooth(p,n=5):
    p=[Vector(q) for q in p]; q=[p[0]]+p+[p[-1]]; out=[]
    for a,b,c,d in zip(q,q[1:],q[2:],q[3:]):
        for k in range(n): t=k/n; out.append(.5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t**3))
    return out+[p[-1]]
def lock(b,points,radii,colours,n=5,sides=10):
    """One smooth, tapered lock of hair."""
    p=smooth(points,n); m=len(p)-1; R=smooth([(x,0,0) for x in radii],n); rings=[]; bm=bmesh.new()
    for i,c in enumerate(p):
        d=(p[min(i+1,m)]-p[max(i-1,0)]).normalized(); u=d.cross(Vector((0,1,0))).normalized(); v=d.cross(u)
        rings.append([bm.verts.new(c+(u*math.cos(math.tau*k/sides)*1.25+v*math.sin(math.tau*k/sides)*.8)*R[i].x) for k in range(sides)])
    for i,(a,c) in enumerate(zip(rings,rings[1:])):
        for k in range(sides): f=bm.faces.new((a[k],a[(k+1)%sides],c[(k+1)%sides],c[k])); f.material_index=b.m(colours(i/m))
    for q,i in((rings[0][::-1],0),(rings[-1],1)): f=bm.faces.new(q); f.material_index=b.m(colours(i))
    bm.normal_update(); bmesh.ops.recalc_face_normals(bm,faces=bm.faces[:]); return b._join(bm,Matrix())
Z=1.27; HW,HD,HH=.50,.46,.52   # head centre and size
def face_point(x,z,out=0.0,hw=None,hh=None):
    """A point on the front of the head."""
    a=(x/((hw or HW)/2))**2+(z/((hh or HH)/2))**2
    return Vector((x,-(HD/2)*math.sqrt(max(0,1-a))-out,Z+z))
def person(kind,at=(0,0,0),turn=0,coll=None):
    b=Body(kind); K=PEOPLE[kind]; sk=K["skin"]; hw=HW*K.get("face",(1,1))[0]; hh=HH*K.get("face",(1,1))[1]
    O=lambda x,z,o=0:face_point(x,z,o,hw,hh)
    w=K.get("wide",1); top,bottom=K["top"],K["bottom"]
    # legs and shoes
    if K.get("skirt"):
        b.lathe((0,0,.1),[(.21*w,0),(.19*w,.3),(.155*w,.5)],bottom,20,1,.86)
    else:
        for x in(-1,1):
            if K.get("shorts"): b.limb((x*.09*w,0,.06),(x*.088*w,0,.34),.05,.062,sk,12); b.limb((x*.092*w,0,.29),(x*.085*w,0,.55),.092,.1,bottom,12)
            else: b.limb((x*.09*w,0,.06),(x*.085*w,0,.55),.075,.095,bottom,12)
    for x in(-1,1): b.egg((x*.09*w,-.035,.05),(.13,.23,.1),K.get("shoes","Cokelat"))
    # torso
    belly=K.get("belly",0)
    b.lathe((0,-belly*.25,.46),[(.17*w,0),(.2*w+belly,.08),(.195*w+belly*.8,.22),(.185*w,.36),(.15*w,.47),(.07,.54)],top,20,1,.8+belly)
    b.limb((0,0,.95),(0,0,1.08),.065,.065,sk)
    for x in(-1,1):
        sh=Vector((x*.165*w,0,.9)); el=Vector((x*.265*w,-.02,.7)); ha=Vector((x*.25*w,-.09,.52))
        if K.get("raise") and x==1: el=Vector((.29*w,-.1,.8)); ha=Vector((.33*w,-.24,.98))
        b.egg(sh,(.14,.14,.14),top,cols=10,rows=6); b.limb(el,sh,.055,.066,top)
        b.limb(ha,el,.04,.05,top if K.get("long") else sk); b.egg(el,(.105,)*3,top if K.get("long") else sk,cols=10,rows=6); b.egg(ha,(.1,.1,.12),sk,cols=10,rows=6)
    # head
    b.egg((0,0,Z),(hw,HD,hh),sk,cols=24,rows=16)
    j=K.get("jaw")
    if j: b.egg((0,-.03,Z-hh*.25),(hw*j,HD*.85,hh*.5),sk,cols=20,rows=10)
    if not K.get("scarf"):
        for x in(-1,1): b.egg((x*hw*.49,0,Z-.015),(.07,.09,.12),sk,cols=10,rows=6)
    # eyes
    ex,ez,es=K.get("eyes",(.095,.0,1.0)); style=K.get("eye","round")
    for x in(-1,1):
        p=O(x*ex,ez,-.004)
        if style=="smile":
            b.curve([O(x*ex+dx*es,ez+dz*es,.004) for dx,dz in((-.038,-.008),(-.02,.014),(0,.02),(.02,.014),(.038,-.008))],.0085,"Mata")
        else:
            tall={"round":1.25,"big":1.3,"narrow":.72}[style]
            b.egg(p,(.062*es,.03,.062*es*tall),"Putih Mata" if style=="big" else "Mata",cols=12,rows=8)
            if style=="big": b.egg(O(x*ex*.97,ez-.003,.006),(.043*es,.026,.06*es),"Mata",cols=12,rows=8)
            b.egg(O(x*ex+.011*es,ez+.017*es,.02 if style=="big" else .011),(.017*es,.012,.017*es),"Putih Mata",cols=8,rows=6)
        if K.get("lashes"):
            b.curve([O(x*(ex-.03),ez+.04*es,.006),O(x*ex,ez+.049*es,.006),O(x*(ex+.034),ez+.036*es,.006),O(x*(ex+.05),ez+.045*es,.006)],.006,"Mata")
        # brows
        bz,br,bl,bs=K.get("brow",(.075,.009,.045,0)); c=K.get("browcolour",K["hair"])
        b.curve([O(x*(ex-bl),ez+bz-bs*.5,.005),O(x*ex,ez+bz+.012,.006),O(x*(ex+bl),ez+bz+bs*.5-.004,.004)],br,c)
        if K.get("blush"): b.egg(O(x*(ex+.045),ez-.075,-.006),(.075,.02,.045),"Pipi",cols=12,rows=6)
        for k in range(K.get("freckles",0)): b.egg(O(x*(ex-.02+.027*k),ez-.058-.014*(k%2),0),(.012,.01,.012),"Bibir",cols=6,rows=4)
    # nose
    nw,nh=K.get("nose",(.05,.05)); b.egg(O(0,-.05,.012),(nw,.06,nh),K.get("nosecolour",sk),cols=12,rows=8)
    if nw>.065:
        for x in(-1,1): b.egg(O(x*nw*.42,-.06,.004),(nw*.5,.04,nh*.6),sk,cols=8,rows=6)
    # mouth
    mz,mw,mc,mo=K.get("mouth",(-.12,.05,.018,False)); mout=.036 if K.get("beard") else .003
    pts=[O(mw*t,mz+mc*(t*t-1)+mc,mout) for t in[k/8-1 for k in range(17)]]
    if mo: b.egg(O(0,mz,-.006),(mw*1.7,.03,.055),"Bibir",cols=14,rows=8); b.egg(O(0,mz+.013,.004),(mw*1.25,.022,.017),"Putih Mata",cols=12,rows=6)
    else: b.curve(pts,.0085,"Pipi" if K.get("beard") else "Bibir")
    if K.get("mole"): x,z=K["mole"]; b.egg(O(x,z,0),(.02,.015,.02),"Mata",cols=8,rows=6)
    if K.get("moustache"):
        for x in(-1,1): b.egg(O(x*.042,-.092,.012),(.1,.035,.036),K["moustache"],(0,x*14,0),12,6)
    if K.get("beard"):
        b.egg((0,-.006,Z-.135),(hw*.9,HD*.98,hh*.64),K["beard"],cols=26,rows=16)
    if K.get("glasses"):
        r,c=K["glasses"]
        for x in(-1,1):
            q=O(x*ex,ez,.03); b.ring(q,r,.0075,b.m(c),20,(90,0,0)); b.limb(q+Vector((x*r,0,0)),(x*hw*.49,.0,Z+.02),.006,.006,c,6)
        b.limb(O(-ex+r,ez+.01,.03),O(ex-r,ez+.01,.03),.0065,.0065,c,6)
    h=K["hair"]; H=K["style"]
    def cap(c,s=1.05,up=.05,back=.045): b.egg((0,back,Z+up),(hw*s,HD*s,hh*s*.98),c,cols=44,rows=26)
    if H=="short": 
        cap(h)
        for x,z,t,l in((-.13,.165,28,.15),(-.05,.185,12,.15),(.05,.19,-10,.17),(.14,.165,-30,.15)): b.egg(O(x,z,-.0),(.13,.075,l*.62),h,(0,t,0),12,6)
    if H=="grey": cap(h,1.03,.03,.05)
    if H=="bun":
        cap(h,1.06,.06,.04); b.egg((0,.17,Z+.24),(.24,.24,.22),h); b.egg((.1,.08,Z+.29),(.075,.075,.075),"Kuning",cols=8,rows=6)
        for i in range(5): a=math.tau*i/5; b.egg((.1+math.cos(a)*.045,.075,Z+.29+math.sin(a)*.045),(.055,.03,.055),"Putih Mata",cols=8,rows=6)
    if H=="curly":
        cap(h,1.03,.05,.05); rnd=random.Random(4)
        for i in range(46):
            a=i*2.39996; z=.18+.82*(i/46); rr=math.sqrt(1-min(1,z*z)); x,y=math.cos(a)*rr,math.sin(a)*rr
            if y<-.45 and z<.5: continue
            b.egg((x*hw*.52,y*HD*.52+.01,Z+z*hh*.52),(.13+rnd.random()*.04,)*3,h,cols=8,rows=6)
        for i in range(9):
            a=math.radians(20+i*17.5); b.egg((math.cos(a)*hw*.5,math.sin(a)*HD*.5,Z-.02),(.12,)*3,h,cols=8,rows=6)
    if H=="ponytail":
        cap(h,1.06,.05,.045)
        for i in range(7): x=-.15+i*.05; b.egg(O(x,.155-.012*abs(i-3),.004),(.07,.05,.12),h,(0,-x*60,0),10,6)
        b.egg((0,.235,Z+.15),(.1,.1,.1),"Merah Muda",cols=10,rows=6); b.curve([(0,.27,Z+.14),(0,.34,Z+.04),(0,.35,Z-.1),(0,.31,Z-.24)],.07,h)
    if H in("long","sweep"):
        tip=K.get("tips",h); cap(h,1.05,.07,.055)
        b.egg((0,.12,Z-.16),(hw*1.0,.25,.62),h,cols=18,rows=12); b.egg((0,.15,Z-.4),(hw*.92,.2,.34),tip,cols=16,rows=8)
        for x in(-1,1):
            front=H=="long" or x==-1
            p=[(x*hw*.47,-.03,Z+.08),(x*hw*.5,-.05,Z-.06),(x*hw*.46,-.09,Z-.2),(x*.17,-.165,Z-.36),(x*.15,-.185,Z-.5)] if front else [(x*hw*.47,.0,Z+.08),(x*hw*.5,.03,Z-.06),(x*hw*.46,.09,Z-.2)]
            lock(b,p,(.02,.05,.058,.05,.012)[:len(p)] if front else (.02,.05,.03),lambda t:tip if t>.55 else h)
    if K.get("band"):
        b.curve([(math.cos(a)*hw*.545,.02,Z+.07+math.sin(a)*hh*.52) for a in[math.pi*i/14 for i in range(15)]],.02,K["band"])
    if K.get("clip"):
        for i in range(5): a=math.tau*i/5; b.egg((hw*.47+.02,-.07+math.cos(a)*.035,Z+.15+math.sin(a)*.035),(.04,.045,.045),K["clip"],cols=8,rows=6)
        b.egg((hw*.47+.035,-.07,Z+.15),(.04,.04,.04),"Kuning",cols=8,rows=6)
    if H=="slick":
        cap(h,1.05,.06,.05)
        for i in range(7):
            x=-.15+i*.05; lock(b,[O(x,.215-3*x*x,-.01),(x*1.0,-.1,Z+.3-x*x*3),(x*.9,.06,Z+.315-x*x*3),(x*.7,.18,Z+.22-x*x*2)],(.02,.034,.034,.01),lambda t:h)
    if H=="crop":
        cap(h,1.08,.05,.04)
        for x in(-1,1): lock(b,[(x*.02,-.13,Z+.25),(x*.13,-.19,Z+.185),(x*hw*.47,-.1,Z+.08),(x*hw*.52,-.04,Z-.05),(x*hw*.47,-.03,Z-.17)],(.03,.05,.05,.05,.012),lambda t:h)
    if K.get("scarf"):
        c=K["scarf"]
        b.egg((0,.075,Z+.012),(hw*1.16,HD*1.17,hh*1.13),c,cols=32,rows=20)
        b.lathe((0,.005,.8),[(.27,0),(.25,.06),(.2,.17),(.17,.27)],c,22,1,.85)
    if K.get("hat")=="caping":
        b.lathe((0,.02,Z+.1),[(.44,0),(.445,.02),(.3,.09),(.24,.12),(.215,.25),(.15,.29)],"Topi",28); b.lathe((0,.02,Z+.2),[(.262,0),(.25,.05)],"Marun",28)
    if H=="buzz": cap(h,1.015,.045,.05)
    if H=="fringe":
        cap(h,1.07,.06,.045); lock(b,[(.12,-.12,Z+.24),(.02,-.21,Z+.19),(-.12,-.2,Z+.13),(-.2,-.12,Z+.05)],(.03,.055,.05,.012),lambda t:h); lock(b,[(.1,-.12,Z+.25),(.16,-.17,Z+.16),(.22,-.09,Z+.06)],(.03,.045,.012),lambda t:h)
    if H=="twin":
        cap(h,1.06,.06,.045)
        for x in(-1,1): b.egg((x*.24,.03,Z+.12),(.07,.07,.07),K.get("ties","Koral"),cols=8,rows=6); lock(b,[(x*.24,.03,Z+.12),(x*.34,.03,Z+.05),(x*.34,.0,Z-.1),(x*.3,-.02,Z-.2)],(.03,.06,.055,.01),lambda t:h)
    if H=="spiky":
        cap(h,1.04,.05,.05)
        for i in range(16):
            a=i*2.39996; q=.45+.55*i/16; rr=math.sqrt(1-min(1,q*q)); x,y=math.cos(a)*rr,math.sin(a)*rr*.9+.05; b.limb((x*hw*.4,y*HD*.4,Z+.05+q*hh*.38),(x*hw*.7,y*HD*.7,Z+.05+q*hh*.68),.085,.008,h,8)
    if K.get("hat")=="bucket": c=K["hatcolour"]; b.lathe((0,.025,Z+.13),[(.345,-.05),(.345,-.035),(.262,.05),(.245,.2),(.2,.235)],c,28)
    if K.get("hat")=="sun": c=K["hatcolour"]; b.lathe((0,.03,Z+.12),[(.42,-.02),(.425,0),(.26,.045),(.245,.14),(.18,.23)],c,28); b.lathe((0,.03,Z+.17),[(.262,0),(.252,.05)],K.get("ribbon","Merah"),28)
    if K.get("hat")=="cap": c=K["hatcolour"]; b.egg((0,.01,Z+.075),(hw*1.09,HD*1.1,hh*.9),c,cols=26,rows=16,keep=lambda v:v.z>.08); b.box((0,-.3,Z+.1),(.3,.2,.025),b.m(c),.02,segments=2)
    if K.get("headphones"):
        c=K["headphones"]; b.curve([(math.cos(a)*hw*.6,-.01,Z+.02+math.sin(a)*hh*.655) for a in[math.pi*i/14 for i in range(15)]],.02,c)
        for x in(-1,1): b.egg((x*hw*.6,-.02,Z-.01),(.1,.19,.21),c,cols=14,rows=8)
    if K.get("hat")=="peci": b.lathe((0,.015,Z+.12),[(.247,0),(.243,.2),(.2,.215)],"Hitam",26,1,.93)
    if K.get("rims"):
        c=K["rims"]
        for x in(-1,1):
            q=[O(x*(ex+dx),ez+dz,.03) for dx,dz in((-.062,.036),(.062,.036),(.058,-.02),(.03,-.04),(-.035,-.04),(-.06,-.018),(-.062,.036))]
            b.curve(q[:2],.0095,"Hitam"); b.curve(q[1:],.0045,c); b.limb(q[1],(x*hw*.5,-.02,Z+.03),.006,.006,"Hitam",6)
        b.limb(O(-ex+.062,ez+.034,.03),O(ex-.062,ez+.034,.03),.007,.007,"Hitam",6)
    e=K.get("extra",())
    if "batik" in e:
        prof=[(.17*w,.46),(.2*w+belly,.54),(.195*w+belly*.8,.68),(.185*w,.82),(.15*w,.93)]
        for row,z in enumerate((.55,.65,.75,.85)):
            (r0,z0),(r1,z1)=[(p,q) for p,q in zip(prof,prof[1:]) if p[1]<=z<=q[1]][0]; r=r0+(r1-r0)*(z-z0)/(z1-z0)
            for i in range(9):
                a=math.tau*(i+.5*(row%2))/9; b.egg((math.cos(a)*r,math.sin(a)*r*(.8+belly)-belly*.25,z),(.045,.018,.055),K["dots"],(0,0,math.degrees(a)+90),6,4)
    if "flowers" in e:
        for i,(x,z) in enumerate(((-.12,.62),(.1,.56),(.02,.72),(-.1,.83),(.13,.76),(-.02,.5))):
            y=-(.2*w+belly*.7)*(.8+belly)*math.sqrt(max(0,1-(x/(.215*w))**2))-belly*.25+(.012 if z>.8 else 0)
            for q in range(5): t=math.tau*q/5+i; b.egg((x+math.cos(t)*.026,y,z+math.sin(t)*.026),(.034,.022,.034),K["dots"],cols=6,rows=4)
            b.egg((x,y-.008,z),(.022,.02,.022),K.get("heart","Kuning"),cols=6,rows=4)
    if "collar" in e:
        for x in(-1,1): b.limb((x*.085,-.075,.985),(x*.02,-.165,.875),.03,.012,K.get("collar","Putih Mata"),8)
    if "buttons" in e:
        for z in(.58,.68,.78,.88): b.egg((0,-.158*(w if z<.85 else .85*w)-belly*.95,z),(.024,.02,.024),"Putih Mata",cols=8,rows=6)
    if "apron" in e:
        b.lathe((0,-.016,.4),[(.2*w,0),(.212*w,.12),(.205*w,.28),(.165*w,.42)],K["apron"],48,.82,.86)
    if "backpack" in e:
        b.box((0,.23,.52),(.32,.2,.42),b.m("Tas"),.05,segments=2); b.box((0,.34,.56),(.22,.06,.18),b.m("Cokelat"),.02)
        for x in(-1,1): b.curve([(x*.115,-.13,.62),(x*.115,-.155,.78),(x*.12,-.08,.945),(x*.12,.08,.93)],.02,"Cokelat")
    if "trekpack" in e:
        c=K.get("pack","Hijau"); b.box((0,.27,.46),(.4,.26,.62),b.m(c),.06,segments=2); b.box((0,.43,.52),(.28,.09,.26),b.m("Kuning"),.03,segments=2)
        b.limb((-.25,.27,1.16),(.25,.27,1.16),.085,.085,"Biru RT",14); b.limb((-.13,.27,1.16),(-.1,.27,1.16),.09,.09,"Cokelat",14); b.limb((.1,.27,1.16),(.13,.27,1.16),.09,.09,"Cokelat",14)
        for x in(-1,1): b.curve([(x*.115,-.13,.6),(x*.115,-.155,.78),(x*.12,-.08,.945),(x*.12,.08,.93)],.023,"Cokelat")
    if "tie" in e: c=K["tie"]; b.limb((0,-.115,.945),(0,-.145,.9),.028,.02,c,8); b.limb((0,-.158,.62),(0,-.128,.9),.036,.016,c,8); 
    if "briefcase" in e: b.box((-.29*w,-.09,.2),(.09,.34,.24),b.m("Cokelat"),.02); b.box((-.34*w-.0,-.09,.31),(.02,.06,.05),b.m("Kuning"),.004); b.curve([(-.29*w,-.16,.44),(-.29*w,-.14,.5),(-.29*w,-.04,.5),(-.29*w,-.02,.44)],.012,"Hitam")
    if "lanyard" in e: b.curve([(-.08,-.1,.95),(-.05,-.17,.78),(0,-.185,.68)],.009,"Koral"); b.curve([(.08,-.1,.95),(.05,-.17,.78),(0,-.185,.68)],.009,"Koral"); b.box((0,-.19,.57),(.09,.015,.12),b.m("Biru Muda"),.004)
    if "camera" in e:
        for x in(-1,1): b.curve([(x*.09,-.07,.97),(x*.1,-.16,.82),(x*.07,-.2,.7)],.011,"Cokelat")
        b.box((0,-.235,.62),(.19,.09,.12),b.m("Hitam"),.015); b.limb((0,-.28,.68),(0,-.34,.68),.045,.042,"Abu",14); b.limb((0,-.34,.68),(0,-.345,.68),.032,.032,"Biru Muda",14); b.box((.05,-.235,.74),(.05,.05,.025),b.m("Abu"),.005)
    if "selfie" in e:
        b.limb((.33*w,-.24,.93),(.44,-.5,1.3),.013,.011,"Abu",8); b.box((.44,-.52,1.27),(.1,.02,.2),b.m("Hitam"),.01); b.box((.44,-.507,1.285),(.08,.004,.17),b.m("Biru Muda"),.001)
    if "suitcase" in e:
        c=K.get("case","Koper"); X=.46; b.box((X,.02,.06),(.3,.18,.44),b.m(c),.04,segments=2)
        for z in(.16,.28,.4): b.box((X,-.075,z),(.24,.012,.015),b.m("Putih Mata"),.002)
        for x in(-.1,.1): b.egg((X+x,.02,.035),(.05,.05,.07),"Hitam",cols=8,rows=6); b.limb((X+x*.8,.05,.5),(X+x*.8,.05,.72),.01,.01,"Abu",6)
        b.limb((X-.08,.05,.72),(X+.08,.05,.72),.016,.016,"Hitam",8)
    if "toy" in e: b.egg((-.27*w,-.16,.6),(.15,.12,.16),"Karamel",cols=10,rows=6); b.egg((-.27*w,-.18,.71),(.13,.11,.12),"Karamel",cols=10,rows=6); [b.egg((-.27*w+x,-.17,.77),(.05,.04,.05),"Karamel",cols=8,rows=6) for x in(-.045,.045)]; [b.egg((-.27*w+x,-.235,.72),(.016,.012,.018),"Mata",cols=6,rows=4) for x in(-.025,.025)]
    if "jacket" in e:
        b.lathe((0,-.03,.5),[(.196,0),(.194,.16),(.186,.3),(.155,.4)],K["inner"],40,.42,.82)
    if "stripes" in e:
        for z in(.56,.66,.76): b.lathe((0,0,z),[(.207*w if z<.7 else .198*w,0),(.207*w if z<.7 else .196*w,.035)],K["stripe"],22,1,.81)
    if "bag" in e: b.curve([(-.15,-.04,.93),(0,-.165,.78),(.17,-.1,.6)],.014,"Cokelat").box((.23,-.02,.42),(.08,.2,.2),b.m("Hijau"),.02)
    o=b.place(coll or W,at,True); o.location.z+=at[2]*0; o.rotation_euler.z=math.radians(turn); o.scale=(K.get("height",1),)*3; return o
PEOPLE={
 "Pemilik":dict(skin="Kulit 3",hair="Hitam",style="sweep",top="Blazer",bottom="Malam",long=True,face=(1.03,1.0),eye="big",eyes=(.093,.0,.95),brow=(.08,.0075,.04,-.006),nose=(.066,.045),mouth=(-.128,.062,.02,False),blush=True,clip="Koral",extra=("jacket","collar"),inner="Putih Mata",height=.98),
 "Pak RT":dict(skin="Kulit 2",hair="Hitam",style="slick",top="Biru RT",bottom="Hitam",face=(.96,1.07),wide=1.08,belly=.02,eye="narrow",eyes=(.09,.0,.95),brow=(.088,.0125,.044,-.014),nose=(.08,.06),mouth=(-.142,.055,.012,False),rims="Kuning",extra=("batik",),dots="Krem",height=1.02),
 "Bu Sri":dict(skin="Kulit 3",hair="Hitam",style="crop",top="Merah",bottom="Cokelat",skirt=True,wide=1.16,belly=.02,face=(1.09,1.0),eye="smile",eyes=(.1,.0,1.0),brow=(.07,.0085,.038,-.006),nose=(.075,.052),mouth=(-.13,.055,.02,True),blush=True,extra=("flowers",),dots="Putih Mata",height=.94,shoes="Tas"),
 "Sari":dict(skin="Kulit 1",hair="Cokelat",style="none",scarf="Hijab",top="Kuning",bottom="Hijau",long=True,wide=.95,face=(.96,.95),eye="round",eyes=(.09,-.004,1.0),brow=(.085,.0075,.034,.008),nose=(.045,.04),mouth=(-.115,.05,.024,False),glasses=(.066,"Tas"),blush=True,height=.95,extra=()),
 "Mbak Wulan":dict(skin="Kulit 3",hair="Cokelat",style="long",band="Putih Mata",top="Malam",bottom="Jins",wide=.95,face=(.98,.98),eye="round",eyes=(.092,-.006,.95),lashes=True,brow=(.078,.0075,.034,-.006),nose=(.056,.042),mouth=(-.125,.038,.012,False),blush=True,extra=("flowers",),dots="Merah",heart="Koral",height=.96),
 "Mas Bagus":dict(skin="Kulit 4",hair="Hitam",style="curly",top="Ungu",bottom="Abu",long=True,face=(.94,1.05),eye="round",eyes=(.082,.01,.85),brow=(.068,.015,.04,-.012),nose=(.08,.075),mouth=(-.135,.05,.012,False),beard="Hitam",extra=("jacket","backpack"),inner="Krem",height=1.05),
 "Mas Budi":dict(skin="Kulit 1",hair="Hitam",style="fringe",top="Hijau",bottom="Krem",face=(1.0,1.02),wide=1.02,eye="round",eyes=(.094,.0,.9),brow=(.08,.0125,.042,.012),nose=(.062,.055),mouth=(-.128,.07,.026,False),moustache="Hitam",extra=("collar","buttons"),collar="Zaitun",height=1.03),
 "Backpacker":dict(skin="Kulit 2",hair="Tembaga",style="long",hat="bucket",hatcolour="Zaitun",top="Peach",bottom="Cokelat",shorts=True,wide=.95,face=(.98,1.0),eye="smile",eyes=(.09,-.01,1.0),brow=(.062,.008,.036,-.008),nose=(.05,.045),mouth=(-.125,.065,.024,True),freckles=3,extra=("trekpack",),pack="Koral",height=.99),
 "Ayah":dict(skin="Kulit 2",hair="Hitam",style="buzz",top="Biru Muda",bottom="Jins",wide=1.14,belly=.05,face=(1.06,1.0),eye="smile",eyes=(.095,.0,1.0),brow=(.075,.012,.042,.0),nose=(.08,.06),mouth=(-.13,.065,.022,True),extra=("batik","suitcase"),dots="Biru RT",case="Marun",height=1.04),
 "Ibu":dict(skin="Kulit 3",hair="Cokelat",style="none",scarf="Lavender",top="Ungu",bottom="Malam",skirt=True,long=True,wide=1.02,face=(1.0,.96),eye="big",eyes=(.09,.0,1.0),lashes=True,brow=(.08,.008,.036,.0),nose=(.05,.042),mouth=(-.12,.055,.022,False),blush=True,height=.97,extra=("bag",)),
 "Kakak":dict(skin="Kulit 2",hair="Hitam",style="spiky",top="Kuning",bottom="Biru RT",shorts=True,face=(1.12,1.08),eye="round",eyes=(.1,-.01,1.15),brow=(.085,.01,.036,.006),nose=(.05,.04),mouth=(-.13,.06,.024,True),extra=("stripes",),stripe="Koral",height=.76),
 "Adik":dict(skin="Kulit 3",hair="Cokelat",style="twin",top="Merah Muda",bottom="Lavender",skirt=True,face=(1.16,1.08),eye="big",eyes=(.102,-.015,1.15),brow=(.082,.007,.03,-.004),nose=(.042,.036),mouth=(-.125,.045,.022,False),blush=True,extra=("toy",),height=.62),
 "Pekerja Kantoran":dict(skin="Kulit 3",hair="Hitam",style="slick",top="Putih Kain",bottom="Malam",long=True,wide=.96,face=(.93,1.06),eye="narrow",eyes=(.088,.0,1.05),brow=(.075,.011,.04,-.008),nose=(.056,.06),mouth=(-.14,.042,.006,False),glasses=(.058,"Hitam"),extra=("tie","briefcase","lanyard"),tie="Marun",height=1.05),
 "Vlogger Wisata":dict(skin="Kulit 1",hair="Hitam",tips="Merah Muda",style="long",top="Mint",bottom="Hitam",wide=.92,face=(.97,1.0),eye="big",eyes=(.094,.0,1.15),lashes=True,brow=(.09,.008,.036,-.008),nose=(.046,.042),mouth=(-.125,.07,.03,True),blush=True,headphones="Kuning",extra=("selfie",),height=.98,**{"raise":True}),
 "Turis Asing":dict(skin="Kulit 5",hair="Pirang",style="buzz",hat="sun",hatcolour="Krem",ribbon="Biru RT",top="Koral",bottom="Krem",shorts=True,wide=1.08,belly=.03,face=(.98,1.08),eye="round",eyes=(.09,.01,.9),brow=(.07,.011,.04,.0),nose=(.07,.08),nosecolour="Peach",mouth=(-.14,.065,.022,False),blush=True,beard="Pirang",extra=("flowers","camera","suitcase"),dots="Putih Mata",height=1.1),
 "Mbak Nia":dict(skin="Kulit 3",hair="Hitam",tips="Karamel",style="long",top="Toska",bottom="Krem",wide=.92,face=(.95,1.04),eye="big",eyes=(.09,-.002,1.05),lashes=True,brow=(.088,.007,.038,-.01),nose=(.052,.042),mouth=(-.128,.055,.022,True),height=1.0,extra=("collar",)),
}

# Everyday guests: pick one of each part. The same number always gives the same guest.
HEADS=[dict(style="short"),dict(style="none",scarf="Mint"),dict(style="long"),dict(style="curly"),dict(style="crop"),dict(style="buzz"),dict(style="bun"),dict(style="none",scarf="Biru Muda"),dict(style="fringe"),dict(style="ponytail"),dict(style="slick"),dict(style="none",scarf="Marun"),dict(style="spiky"),dict(style="twin"),dict(style="buzz",hat="peci"),dict(style="buzz",hat="cap")]
MALE={"short","curly","buzz","fringe","slick","spiky"}
SKINS=["Kulit 1","Kulit 3","Kulit 2","Kulit 4","Kulit 5","Kulit 6"]
HAIRS=["Hitam","Cokelat","Hitam","Hitam","Tembaga"]
FACES=[(.94,1.06),(1.08,.98),(1.0,1.0),(1.04,1.05),(.96,.95)]
EYES=[dict(eye="round",eyes=(.09,.0,1.0)),dict(eye="smile",eyes=(.096,.0,1.0)),dict(eye="big",eyes=(.092,.0,1.05)),dict(eye="narrow",eyes=(.09,.0,1.0))]
BROWS=[(.076,.0085,.038,-.008),(.08,.013,.042,.0),(.088,.0075,.036,.008),(.072,.011,.04,-.014)]
NOSES=[(.045,.04),(.078,.056),(.056,.07),(.062,.048)]
MOUTHS=[(-.125,.05,.018,False),(-.128,.06,.022,True),(-.13,.04,.006,False),(-.125,.07,.026,False)]
TOPS=[dict(top="Toska"),dict(top="Koral",extra=("stripes",),stripe="Putih Mata"),dict(top="Biru RT",extra=("batik",),dots="Kuning"),dict(top="Putih Kain",extra=("collar","buttons"),collar="Abu"),dict(top="Ungu",extra=("jacket",),inner="Krem"),dict(top="Mint",extra=("flowers",),dots="Merah"),dict(top="Zaitun",extra=("collar","buttons"),collar="Krem"),dict(top="Marun",extra=("batik",),dots="Peach"),dict(top="Peach",extra=("buttons",)),dict(top="Malam",extra=("stripes",),stripe="Biru Muda")]
BOTTOMS=["Jins","Krem","Hitam","Abu","Cokelat","Malam"]
def everyday(n):
    rnd=random.Random(n*7919+11); head=HEADS[n%len(HEADS)]; K=dict(skin=SKINS[(n+n//4)%6],hair=(HAIRS if (n+n//4)%6==4 else HAIRS[:4])[rnd.randrange(4 if (n+n//4)%6!=4 else 5)],face=FACES[(n*2+n//5)%5],brow=BROWS[(n+n//4)%4],nose=NOSES[(n*3+n//4)%4],mouth=MOUTHS[(n+n//3)%4],extra=(),bottom=BOTTOMS[(n*5+n//6)%6],wide=rnd.choice((.92,1.0,1.08,1.16)),height=rnd.choice((.94,.97,1.0,1.04,1.08)),hatcolour="Hijau",ties="Kuning")
    K.update(EYES[(n+n//4)%4]); K.update(TOPS[(n*3)%10]); K.update(head)
    if head["style"] in MALE:
        x=rnd.random()
        if x<.3: K["moustache"]=K["hair"]
        elif x<.55: K["beard"]=K["hair"]
    else: K["lashes"]=K["eye"]!="smile"; K["blush"]=True; K["skirt"]=n%3==0
    if head.get("scarf"):
        K["long"]=True
    if n%5==2: K["glasses"]=(.062,rnd.choice(("Hitam","Tas","Biru RT")))
    if n%7==3 and head["style"] not in MALE: K["freckles"]=3
    if K["top"]==K.get("scarf"): K["top"]="Peach"
    return K
