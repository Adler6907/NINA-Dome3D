"""Dome3D original preview assets, GPL-3.0. Python 3.9+, no libraries or CAD input.
Units: mm. X transverse, -Y towards the sky, Z towards the tube from the saddle.
Each OBJ object has a motion group and a finish. The loader reads global v//vn
indices, never MTL files. Curved surfaces share normals except across shoulders.
"""
from pathlib import Path
from math import sin, cos, tan, pi, sqrt
from collections import defaultdict

ROOT = Path(__file__).resolve().parents[1] / 'Dome3D' / 'Resources'
X,Y,Z=(1,0,0),(0,1,0),(0,0,1)
O=(0,0,0)
def add(a,b): return tuple(x+y for x,y in zip(a,b))
def sub(a,b): return tuple(x-y for x,y in zip(a,b))
def mul(a,s): return tuple(x*s for x in a)
def dot(a,b): return sum(x*y for x,y in zip(a,b))
def cross(a,b): return (a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0])
def unit(a): return mul(a,1/sqrt(dot(a,a)))
def plane(d):
    u=unit(cross(Y if abs(d[1])<.9 else Z,d))
    return u,cross(d,u)
def radial(phi): return (cos(phi),0,sin(phi))
def vec(a): return tuple(round(v,6)+0.0 for v in a)
def stringify(v): return ' '.join(('%0.6f'%x).rstrip('0').rstrip('.') for x in v)

class Mesh:
    def __init__(self,name,params=()):
        self.name=name
        self.params=params
        self.v={}; self.n={}; self.parts=defaultdict(list)
    def tri(self,k,a,b,c,n=None):
        d=cross(sub(b,a),sub(c,a))
        if dot(d,d)<1e-14: return   # pole of a revolved solid
        ns=[unit(d)]*3 if n is None else n
        assert min(dot(d,t) for t in ns)>0,(self.name,k,a,b,c,n)
        ids=[]
        for p,q in zip((a,b,c),ns):
            i=self.v.setdefault(vec(p),len(self.v)+1)
            j=self.n.setdefault(vec(q),len(self.n)+1)
            ids.append(f'{i}//{j}')
        self.parts[k].append('f '+' '.join(ids))
    def quad(self,k,a,b,c,d,na=None,nb=None):
        self.tri(k,a,b,c, None if na is None else (na,nb,nb))
        self.tri(k,a,c,d, None if na is None else (na,nb,na))
    def save(self):
        lines=['# Original Dome3D geometry | GPL-3.0 | mm','# D3 2 '+stringify(self.params)]
        lines+=['v '+stringify(a) for a in self.v]
        lines+=['vn '+stringify(a) for a in self.n]
        for k,faces in self.parts.items():
            lines.append('o '+k)
            lines.extend(faces)
        (ROOT/(self.name+'.obj')).write_bytes(('\n'.join(lines)+'\n').encode('ascii'))
        print(self.name,len(self.v),sum(map(len,self.parts.values())),len(self.parts))

def turn(k,base,d,profile,n=48,phase=0,smooth=True):
    # Section runs from lower to upper station along the outside, then back inside.
    d=unit(d); u,v=plane(d)
    R=[add(mul(u,cos(phase+i*2*pi/n)),mul(v,sin(phase+i*2*pi/n))) for i in range(n)]
    for (a,r),(b,s) in zip(profile,profile[1:]):
        if r==s==0: continue
        def p(t,j,h): return add(add(base,mul(d,t)),mul(R[j],h))
        def normal(j): return unit(add(mul(R[j],b-a),mul(d,r-s)))
        for j in range(n):
            l=(j+1)%n
            na,nb=(normal(j),normal(l)) if smooth and a!=b else (None,None)
            M.quad(k,p(a,j,r),p(a,l,r),p(b,l,s),p(b,j,s),na,nb)
def wheel(k,base,d,a,b,r,inner=0,n=48,e=0,phase=0):
    e=min(e,(b-a)*.48,(r-inner)*.48)
    outline=[(a,inner),(a,r-e)]
    if e: outline.extend([(a+e,r),(b-e,r)])
    outline.extend([(b,r-e),(b,inner),(a,inner)])
    turn(k,base,d,outline,n,phase,n>10)
def rod(k,a,b,r,n=12):
    delta=sub(b,a)
    wheel(k,a,delta,0,sqrt(dot(delta,delta)),r,n=n)
def block(k,center,size,axes=(X,Y,Z),bevel=0):
    # Eight-sided outline extruded along local z, suitable for clamps and drives.
    u,v,w=axes
    x,y,z=(s/2 for s in size)
    e=min(bevel,x*.8,y*.8)
    outline=[(-x+e,-y),(x-e,-y),(x,-y+e),(x,y-e),(x-e,y),(-x+e,y),(-x,y-e),(-x,-y+e)] if e else [(-x,-y),(x,-y),(x,y),(-x,y)]
    def corner(i,h):
        a,b=outline[i]
        return add(center,add(mul(w,h),add(mul(u,a),mul(v,b))))
    for i in range(len(outline)):
        M.quad(k,corner(i-1,-z),corner(i,-z),corner(i,z),corner(i-1,z))
    for j in range(2,len(outline)):
        M.tri(k,corner(0,z),corner(j-1,z),corner(j,z))
        M.tri(k,corner(0,-z),corner(j,-z),corner(j-1,-z))

def bolts(k,base,d,at,radius,r=3,num=6,phase=0):
    u,v=plane(d)
    for i in range(num):
        t=phase+i*2*pi/num
        c=add(base,add(mul(u,radius*cos(t)),mul(v,radius*sin(t))))
        wheel(k,c,d,at-.35,at+2.4,r,n=6)

# Tube diameter, distance from pivot to front and rear, rail depth below tube,
# nominal GEM axis length and optional side camera station. The RC shell keeps
# the approved 630 x 224 dimensions, 338 mm forward of the saddle centre.
SPECS={
    'Default':(196,278,222,31,285,0),
    'Reflector':(250,488,392,38,327,-337),
    'Refractor':(120,352,268,40,246,0),
    'RitcheyChretien':(224,338,292,35.57,295,0),
    'RitcheyChretienTruss':(336,427,383,36,365,0),
    'SchmidtCassegrain':(250,301,239,34,306,0),
}
def ring(k,a,b,r,inner=0,e=0,n=56):
    wheel('Tube_'+k,O,Y,a,b,r,inner,n,e)
def vanes(y,r,newton=False):
    for i in range(4):
        t=i*pi/2
        u=radial(t)
        block('Tube_Shadow',add(mul(Y,y),mul(u,r/2)),(r,10,2.4),(u,Y,cross(u,Y)))
    s=r*(.23 if newton else .335)
    ring('Black',y-19,y+13,s,e=2)
    ring('Metal',y-22,y-18,s*.74,e=1)
    bolts('Tube_Black',O,mul(Y,-1),-y+22,s*.45,2.7,3)
    if newton:
        # The diagonal and the focuser base follow the Newtonian imaging train.
        wheel('Focus_Glass',(0,y+26,0),unit(add(Y,mul(Z,-1))),-3,3,s*1.12,n=32)
    else:
        turn('Tube_Shadow',O,Y,[(y+12,s*.92),(y+44,s*1.10),(y+44,s*1.10-3),(y+12,s*.92-3),(y+12,s*.92)])
def rear_cell(r,b):
    ring('Black',b-22,b,r,r*.44,2)
    ring('Metal',b-1,b,r*.48,0,1)
    ring('Shadow',b-17,b-4,r*.96,0)
    bolts('Tube_Metal',O,Y,b,r*.84,3.8,6,pi/6)
    for i in range(3):
        q=radial(i*2*pi/3+pi/2)
        c=mul(q,.70*r)
        wheel('Tube_Metal',c,Y,b-.5,b+3,9,n=18,e=.8)
        wheel('Tube_Shadow',c,Y,b+3,b+6,5,n=6)
def rail(r,f,b,depth,rings=False,top=False):
    # Recessed plate and dovetail share the saddle centre at y=0.
    a=f+36; z=b-30
    if rings: a,z=max(a,-193),min(z,153)
    for sign in ([1,-1] if top else [-1]):
        gap=depth if sign<0 else depth*.76
        outer=(r+gap)*sign
        mat='Tube_Bronze' if sign<0 else 'Tube_Black'
        for t in (a+16,z-16):
            block('Tube_Black',(0,t,sign*(r+gap/2-6)),(60,30,gap+2),bevel=4)
            if rings:
                ring('Black',t-11,t+11,r+9,r-2,1.8)
                for i in (-1,1):
                    block('Tube_Metal',(i*(r+5),t,0),(15,19,17),bevel=3)
        block(mat,(0,(a+z)/2,outer-sign*7.5),(70,z-a,15),bevel=4)
        block('Tube_Black',(0,(a+z)/2,outer-sign*16.5),(49,z-a-10,4),bevel=2)
        for side in (-1,1):
            block('Tube_Metal',(side*34,(a+z)/2,outer-sign*4),(4,z-a-6,5))
def camera(base,d,train=242.6):
    # Fan guard fasteners add 2.4 mm, bringing the overall length to 245.
    # Camera length is independent of tube length and width. Its axis can be
    # radial (Newtonian). All ring dimensions below are radii, in mm.
    u,v=plane(d); g='Train_'
    # Keep a generous 100 mm neck and a 110 mm cooled camera body.
    def part(mat,a,b,r,inner=0,e=1,n=42):
        wheel(g+mat,base,d,a,b,r,inner,n,e)
    def local(x,y,h): return add(base,add(mul(d,h),add(mul(u,x),mul(v,y))))
    part('Black',0,14,67,e=2)
    bolts(g+'Metal',base,d,14,60,2.7,8)
    part('Metal',14,20,56)
    part('Black',20,54,54)
    for a in (27,45): part('Graphite',a,a+3,56,52,e=.5)
    part('Bronze',54,59,57)
    part('Graphite',59,108,58,e=3)
    part('Black',108,116,60)
    part('Metal',116,132,50)
    part('Black',132,145,54)
    part('Bronze',145,149,55)
    part('Graphite',149,158,51)
    block(g+'Black',local(50,0,83),(43,46,36),(u,v,d),4)
    block(g+'Graphite',local(82,0,83),(40,47,45),(u,v,d),5)
    wheel(g+'Metal',local(0,0,83),u,102,105,14,n=20,e=1)
    wheel(g+'Bronze',local(0,0,83),u,105,108,9,n=18,e=1)
    part('Black',158,169,57)
    part('Camera',169,train-9,55,e=1.5)
    part('Metal',173,176,56,54,e=.5)
    for a in range(187,231,6):
        part('Camera',a,a+2.8,59,54,e=.55)
    part('Black',train-9,train,55,e=2)
    part('Shadow',train,train+0.15,41,e=0)
    # Recessed fan guard with a hub, radial struts and concentric ribs.
    for r in (16,26,36):
        part('Graphite',train+.12,train+1.6,r,r-2,e=.3,n=32)
    for i in range(2):
        phi=i*pi/2+pi/4
        rod(g+'Graphite',local(-41*cos(phi),-41*sin(phi),train+.8),local(41*cos(phi),41*sin(phi),train+.8),1.4,6)
    part('Metal',train+.1,train+2.4,9,e=.6,n=16)
    bolts(g+'Metal',base,d,train,47,2.5,6)
def tube(name):
    global M
    dims=SPECS[name]
    dia,front,b,drop,axis,side=dims
    r=dia/2; f=-front
    M=Mesh(name,dims)
    if name=='Refractor':
        ring('Paint',f+105,b-55,r,r-4,2)
        ring('Black',f+98,f+132,r+7,r-5,1.5)
        ring('Paint',f,f+108,r+14,r+8,1.5)
        ring('Black',f,f+11,r+15,r+7,1)
        ring('Bronze',f+109,f+114,r+8,r-2)
        ring('Shadow',f+9,f+102,r+8.1,r+5)
        ring('Glass',f+82,f+91,r+5)
        ring('Metal',f+77,f+82,r+6,r+2)
        turn('Tube_Black',O,Y,[(b-60,0),(b-60,r+2),(b-50,r+3),(b-20,48),(b,48),(b,0)])
        ring('Metal',b-15,b-9,50,46)
        rail(r,f,b,drop,True)
    elif name=='RitcheyChretienTruss':
        # Two opposing diagonals at every node. The open cage and primary
        # baffle are real meshes, with no texture simulating the tubes.
        ring('Paint',f,f+58,r,r-12,2)
        ring('Black',f-0.1,f+12,r+1,r-12,1)
        ring('Black',f+50,f+68,r+1,r-13,1)
        # The primary sleeve extends towards the spider. Use the same
        # ring and the same eight rods. Neither optical surface moves.
        cell_front=b-294   # rear housing including both rims, in mm
        joint=cell_front+5
        ring('Paint',cell_front+12,b-21,r,r-10,2)
        ring('Black',cell_front,cell_front+19,r+1,r-13,1)
        for i in range(4):
            t=pi*i/2+pi/4
            high=add(mul(radial(t),r-9),mul(Y,f+64))
            low=add(mul(radial(t-pi/4),r-9),mul(Y,joint))
            for a in (high,low): wheel('Tube_Metal',a,Y,-12,12,13,n=12,e=2)
            for s in (-1,1):
                q=add(mul(radial(t+s*pi/4),r-9),mul(Y,joint))
                rod('Tube_Graphite',high,q,8.5,14)
                for x,y in ((high,q),(q,high)):
                    rod('Tube_Bronze',x,add(x,mul(unit(sub(y,x)),36)),10,14)
        ring('Glass',b-90,b-77,r-12,42)
        ring('Shadow',b-345,b-74,44,39,1)
        for y in range(b-334,b-90,44): ring('Black',y,y+4,48,42)
        vanes(f+30,r-10)
        rear_cell(r,b)
        rail(r,f,b,drop,False,True)
    else:
        newton=name=='Reflector'; sct=name=='SchmidtCassegrain'; rc=name=='RitcheyChretien'
        t=r-4
        ring('Paint',f+8,b-8,t,t-4,1)
        ring('Shadow',f+8,b-16,t-3.8,t-7)
        ring('Black',f,f+(30 if rc else 20),r,r-10,1)
        ring('Metal',f+3,f+5,r+.4,r-2)
        ring('Bronze',b-29,b-23,t+1.5,t-2,.7)
        bolts('Tube_Metal',O,(0,-1,0),-f,r-5,2.1,8,pi/8)
        if sct:
            ring('Glass',f+18,f+22,r-8)
            ring('Black',f+1,f+25,41,e=1.5)
            ring('Graphite',f+1,f+4,34)
            bolts('Tube_Metal',O,(0,-1,0),-f-1,26,3,3)
            for t0 in (0,2*pi/3,4*pi/3):
                q=mul(radial(t0),r-2)
                block('Tube_Black',add(q,mul(Y,f+12)),(12,21,13),bevel=2)
        else:
            ring('Glass',b-61,b-55,r-11,0 if newton else 29)
            if not newton:
                ring('Black',b-210,b-44,32,28,1)
                for k in range(4): ring('Shadow',f+72+76*k,f+75+76*k,t-6,t-13)
            vanes(side-26 if newton else f+36,t-6,newton)
        rear_cell(r,b)
        if newton:
            ring('Graphite',b,b+7,63,e=1)
            ring('Shadow',b+6,b+8,49)
            for i in range(3):
                q=radial(i*pi/3)
                rod('Tube_Metal',add(mul(q,50),mul(Y,b+9)),add(mul(q,-50),mul(Y,b+9)),2.3)
            block('Focus_Black',(0,side,r-5),(77,105,22),bevel=6)
        if sct: wheel('Tube_Metal',(-80,b,0),Y,0,29,12,n=20,e=2)
        rail(r,f,b,drop,not (rc or sct),sct)
    if side: camera((0,side,r+5),Z)
    else: camera((0,b,0),Y)
    M.save()

def pier():
    global M
    M=Mesh('Pier')
    # 1000 mm nominal height, 72 mm plate assembly. Octagon described across
    # flats. Both access openings are cut through the shell, with a return lip.
    slope=tan(pi/8)
    def face(phi,hole):
        q=(cos(phi),sin(phi),0); t=(-sin(phi),cos(phi),0)
        def p(x,h,depth=0):
            return add(add(mul(q,250-h*100/928-depth),mul(t,x)),mul(Z,h))
        def corner(s,h): return p((250-h*100/928)*s*slope,h)
        def section(a,b):
            M.quad('Body_White',corner(-1,a),corner(1,a),corner(1,b),corner(-1,b))
        if hole is None:
            section(0,928)
            return
        z,r,exponent=hole; half=r+12
        section(0,z-half);section(z+half,928)
        for i in range(40):
            a=pi*.05*i; b=pi*.05*(i+1)
            def edge(angle):
                dx,dy=cos(angle),sin(angle)
                s=max(abs(dx),abs(dy))
                return corner(dx/s,z+half*dy/s)
            def rim(angle,d):
                # Use a circular bottom opening and a rounded square on
                # the reverse, as seen in the P300 elevation drawing.
                dx,dy=cos(angle),sin(angle)
                reach=r/(abs(dx)**exponent+abs(dy)**exponent)**(1/exponent)
                return p(dx*reach,z+dy*reach,d)
            M.quad('Body_White',edge(a),edge(b),rim(b,0),rim(a,0))
            M.quad('Body_Metal',rim(a,0),rim(b,0),rim(b,6),rim(a,6))
            M.quad('Body_Shadow',rim(a,6),rim(b,6),rim(b,18),rim(a,18))
            M.tri('Body_Shadow',p(0,z,18),rim(a,18),rim(b,18))
    for i in range(8):
        face(i*pi/4,{6:(164,62,2),2:(757,43,3.8)}.get(i))
    wheel('Foot_White',O,Z,0,9,254/cos(pi/8),n=8,phase=pi/8,e=1)
    wheel('Cap_White',O,Z,922,928,151/cos(pi/8),n=8,phase=pi/8,e=.7)
    for i in range(4):
        t=i*pi/2+pi/4
        p=(122*cos(t),122*sin(t),0)
        wheel('Cap_Metal',p,Z,928,987,8,n=14)
        wheel('Cap_Black',p,Z,928,931,17,n=18)
        wheel('Cap_Graphite',p,Z,931,966,13.8,n=6)
        for z in [966,977]:
            wheel('Cap_Metal',p,Z,z,z+8,15.5,n=6)
    wheel('Cap_Metal',O,Z,984,1000,145,52,64,1.3)
    bolts('Cap_Graphite',O,(0,0,-1),-984,122,10,4,pi/4)
    M.save()

def mount():
    global M
    # Base sits on the plate. Fork trunnions are the altitude adjustment axis.
    M=Mesh('MountBase')
    wheel('Base_Black',O,Z,0,12,114,42,e=2)
    wheel('Base_Metal',O,Z,12,16,112,42,e=1)
    wheel('Base_Graphite',O,Z,16,39,106,38,e=3)
    wheel('Base_Black',O,Z,39,46,99,30,e=1.5)
    bolts('Base_Metal',O,Z,39,93,4,8,pi/8)
    for s in (-1,1):
        block('Base_Black',(s*73,1,44),(47,130,26),bevel=10)
        block('Fork_Graphite',(s*81,0,103),(24,114,120),bevel=8)
        block('Fork_Black',(s*93,0,106),(9,84,102),bevel=4)
        block('Fork_Metal',(s*98,0,103),(2,8,79))
        p=(0,0,170)
        for a,b,r,k in [(62,94,58,'Graphite'),(94,103,50,'Black'),(103,108,38,'Metal'),
                        (108,113,35,'Black'),(113,122,17,'Graphite')]:
            wheel('Hub_'+k,p,(s,0,0),a,b,r,n=32,e=2)
        bolts('Hub_Metal',p,(s,0,0),113,26,3.4,6)
        wheel('Base_Metal',(s*82,-73,25),(s,0,0),0,25,6,n=12)
        wheel('Base_Black',(s*82,-73,25),(s,0,0),20,41,12,n=14,e=2)
    M.save()
    M=Mesh('Polar')
    # +Y is the rear / lower end of the polar shaft. Trunnion at station 190.
    for a,b,r,k in [(68,89,61,'Black'),(89,96,72,'Metal'),(96,104,75,'Black'),
                    (104,111,76,'Bronze'),(111,145,79,'Graphite'),(145,223,70,'Black'),
                    (223,247,72,'Graphite'),(247,252,71,'Metal'),(252,275,68,'Black'),
                    (275,291,56,'Graphite'),(291,297,43,'Black')]:
        wheel('Polar_'+k,O,Y,a,b,r,e=1.4)
    bolts('Polar_Metal',O,Y,291,49,3,8)
    wheel('Polar_Metal',O,Y,297,299,28,e=.9)
    wheel('Polar_Black',O,Y,299,303,25,e=1)
    block('Polar_Graphite',(0,189,72),(90,147,44),bevel=10)
    block('Polar_Black',(0,199,95),(77,115,7),bevel=5)
    for i in range(6):
        block('Polar_Graphite',(0,166+i*12,99),(49,5,4),bevel=1)
    M.save()
    M=Mesh('Drive')
    # Housing and counterweights follow RA only. DEC rotates the saddle + OTA.
    for a,b,r,k in [(-104,-85,47,'Black'),(-85,-77,57,'Metal'),(-77,-41,63,'Graphite'),
                    (-41,44,74,'Black'),(44,55,72,'Metal'),(55,78,78,'Graphite'),
                    (78,85,76,'Bronze'),(85,92,77,'Black')]:
        wheel('Drive_'+k,O,Z,a,b,r,e=1.8)
    wheel('Drive_Black',O,Y,-78,-43,59,e=2)
    wheel('Drive_Metal',O,Y,-83,-78,54,e=1.4)
    wheel('Drive_Graphite',O,Y,-87,-83,48,e=1)
    bolts('Drive_Metal',O,mul(Y,-1),87,39,3,8)
    wheel('Drive_Black',O,Y,43,76,59,e=1.8)
    block('Drive_Graphite',(67,0,10),(47,90,120),bevel=12)
    block('Drive_Black',(91,0,10),(6,68,93),bevel=2)
    for i in (-1,1):
        wheel('Drive_Metal',(0,0,10+23*i),X,94,98,12,n=16,e=1)
        wheel('Drive_Shadow',(0,0,10+23*i),X,98,100,8,n=12)
    wheel('Drive_Metal',O,Z,-359,-99,18,n=32,e=1)
    wheel('Drive_Black',O,Z,-372,-356,32,n=24,e=3)
    for i,h in enumerate((-301,-237)):
        wheel('Drive_Black',O,Z,h,h+56,77,18.1,48,4)
        wheel('Drive_Graphite',O,Z,h+11,h+45,78,76,48,.8)
        wheel('Drive_Metal',O,Z,h+48,h+50,77.4,76,48)
        wheel('Drive_Metal',(0,0,h+28),X,76,87,7,n=12)
        wheel('Drive_Black',(0,0,h+28),X,87,105,14,n=16,e=2)
    # Telescoping neck and the saddle's lower face meet at z=126 by default.
    wheel('Neck_Graphite',O,Z,92,126,60,e=2)
    wheel('Clamp_Black',O,Z,126,135,68,e=2)
    block('Clamp_Graphite',(0,0,141),(118,177,12),bevel=10)
    for s in (-1,1):
        block('Clamp_Black',(s*47,0,153),(20,172,18),bevel=5)
        for y in (-53,53):
            wheel('Clamp_Metal',(0,y,151),(s,0,0),55,66,5,n=12)
            wheel('Clamp_Black',(0,y,151),(s,0,0),66,80,11,n=16,e=1)
    M.save()
if __name__=='__main__':
    for name in SPECS: tube(name)
    pier()
    mount()
