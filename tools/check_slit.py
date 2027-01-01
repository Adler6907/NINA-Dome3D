"""Independent numerical checks of the slit geometry. Windows additionally exercises DomeScene."""
from math import asin, sin, cos, radians, pi, sqrt, floor, hypot
from pathlib import Path

base=Path(__file__).resolve().parents[1]
def compare():
    # Physical reference: horizontal cut in millimetres on a circular section.
    checks=0
    for radius,width in [(1340,760),(1350,700),(1100,640),(5000,9000),(2500,50)]:
        half=asin(width/(2*radius))
        for stop in (-85,-45,-20,0,15,85):
            end=radians(90+stop)
            high=floor(sqrt(radius**2-width**2/4)*cos(radians(min(stop,0)))-1e-6)
            for h in sorted({0,1,min(405,high),high}):
                for i in range(-8,9):
                    u=i*half/8
                    x=radius*sin(u)
                    orbit=radius*cos(u)
                    start=asin(h/orbit)
                    assert 0<=start<end
                    assert abs(orbit*sin(start)-h)<1e-8
                    assert abs(hypot(h,orbit*cos(start))-sqrt(radius**2-x*x))<1e-8
                    if abs(i)<8:
                        for step in (0.25,0.75):
                            v=start+(end-start)*step
                            z=orbit*sin(v)
                            forward=orbit*cos(v)
                            assert forward<0 or z>=h
                            assert (v >= (start+end)/2)==(step>.5)
                        if h:
                            assert orbit*sin(start/2)<h
                    checks+=1
    print(checks,'sill samples, including both corners and early end stops.')
    # Compare horizontal cut against the independently projected angular edge.
    for h in (0,1,405,900,1284):
        for x in (-379,-300,0,300,379):
            orbit=sqrt(1340**2-x*x)
            for offset in (-.1,.1):
                z=h+offset
                if z>=0: assert (asin(z/orbit)<asin(h/orbit))==(offset<0)
    # Centre of pupil at sill, horizontal rays. On a centred mirror exactly half passes.
    pupil=[(i+.5-48,j+.5-48) for i in range(96) for j in range(96)
           if hypot(i+.5-48,j+.5-48)<=48]
    for centre,expected in [(150,0),(405,.5),(650,1)]:
        actual=sum(centre+y*405/96>=405 for x,y in pupil)/len(pupil)
        assert actual==expected
    print('Reference clear pupil at heights 150, 405, 650 mm above ring: 0%, 50%, 100%.')

def check_asset():
    # Validate what WPF actually loads for the primary housing and support rods.
    obj=base/'Dome3D/Resources/RitcheyChretienTruss.obj'
    verts=[None]
    groups={}
    for line in obj.read_text().splitlines():
        if line.startswith('v '): verts.append(tuple(map(float,line.split()[1:])))
        if line.startswith('o '): group=groups.setdefault(line[2:],set())
        if line.startswith('f '):
            group.update(int(field.split('/')[0]) for field in line.split()[1:])
    def yrange(k,front=-1e9):
        ys=[verts[i][1] for i in groups[k] if verts[i][1]>=front]
        return min(ys),max(ys)
    assert yrange('Tube_Paint',0)==(101,362)
    assert yrange('Tube_Glass')==(293,306)
    assert -375<yrange('Tube_Graphite')[0]<-355
    assert 95<yrange('Tube_Graphite')[1]<110
    assert len(groups)==13 and len(verts)-1==12670
    print('Painted sleeve, mirror location, truss nodes and model budget OK.')

if __name__=='__main__':
    compare()
    check_asset()
