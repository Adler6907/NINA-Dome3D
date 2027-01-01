using System;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;

// Exercise the real WPF scene, not just the angle calculation.
internal static class SlitCheck {
    private static void Check(bool ok,string message) {
        if (!ok) throw new InvalidOperationException(message);
    }

    private static MeshGeometry3D Mesh(Model3DGroup group,int index) =>
        (MeshGeometry3D)((GeometryModel3D)group.Children[index]).Geometry;

    internal static void Run() {
        const double r=1340, wall=1360, h=405;
        var legacy=new DomeAppearance(wall,760,15,14,18,50,false,false,false,Colors.Gray,"Segoe UI",180);
        var look=legacy with { SlitBottom=h };
        Check(legacy.SlitBottom==0 && look!=legacy,"Profile default / cache key");
        Check(DomeScene.MaxSlitBottom(r,760,15)==1284,"Corner limit");
        Check(DomeScene.MaxSlitBottom(r,760,-80)<h,"Early stop limit");
        bool rejected=false;
        try { _=new DomeScene(r,look with { SlitBeyondZenith=-80 }); }
        catch (ArgumentOutOfRangeException) { rejected=true; }
        Check(rejected,"Invalid slit must be rejected");

        var old=new DomeScene(r,legacy);
        var dome=new DomeScene(r,look);
        var origin=new Point3D(0,0,wall);
        Vector3D Ray(double x,double z) => new Vector3D(x,-Math.Sqrt(r*r-x*x-z*z),z);
        Vector3D At(double deg) => new Vector3D(0,-Math.Cos(deg*Math.PI/180),Math.Sin(deg*Math.PI/180));
        old.Update(0,"ShutterOpen");
        dome.Update(0,"ShutterOpen");
        Check(old.Meet(origin,Ray(0,1))==Obstacle.None,"Legacy bottom");
        foreach(double x in new[]{-379.0,-250,0,250,379}) {
            Check(dome.Meet(origin,Ray(x,h-.1))==Obstacle.Cover,"Below sill");
            Check(dome.Meet(origin,Ray(x,h+.1))==Obstacle.None,"Above sill");
        }
        Check(dome.Meet(origin,Ray(381,h+2))==Obstacle.Cover,"Outside slit width");
        Check(dome.Meet(origin,At(104))==Obstacle.None && dome.Meet(origin,At(106))==Obstacle.Cover,"Zenith stop");
        var high=new DomeScene(r,look with { SlitBeyondZenith=85 });
        high.Update(0,"ShutterOpen");
        Check(high.Meet(origin,At(170))==Obstacle.None,"Only the front has a sill");
        Check(dome.Meet(origin,At(-1))==Obstacle.Wall,"Wall unchanged");

        // A 405 mm pupil, looking horizontally from 405 mm above the ring.
        var view=ApertureView.Render(dome,new OpticalAxis(0,0,0,405),new Vector3D(0,0,wall+h),0,0,0,405,0);
        Check(Math.Abs(view.Centre-.5)<.01 && view.Blocked[2] && !view.Blocked[1],"Half pupil at the sill");
        var front=dome.Source.Children.OfType<Model3DGroup>().Last();
        var shell=Mesh(front,0);
        var edge=shell.TriangleIndices.Distinct().Select(i=>shell.Positions[i])
            .Where(p=>p.Y<0 && Math.Abs(p.X)<380.001 && Math.Abs(p.Z-wall-h)<1e-6).ToList();
        Check(edge.Count==17 && edge.Min(p=>p.X)<-379.99 && edge.Max(p=>p.X)>379.99,"Level shell edge");
        int openParts=front.Children.Count;
        dome.Update(0,"ShutterClosed");
        var panel=Mesh(front,openParts);
        Check(Math.Abs(panel.Bounds.Z-wall-h)<1e-6 &&
            panel.Positions.Count(p=>Math.Abs(p.Z-wall-h)<1e-6)==17,"Panel touches sill");
        Check(dome.Meet(origin,At(25))==Obstacle.Shutter && dome.Meet(origin,At(5))==Obstacle.Cover,"Closed");
        foreach(string state in new[]{"ShutterOpening","ShutterClosing","ShutterError","ShutterNone"}) {
            dome.Update(0,state);
            Check(dome.Meet(origin,At(57))==Obstacle.None && dome.Meet(origin,At(64))==Obstacle.Shutter,"Half travel "+state);
            Check(Mesh(front,openParts).Bounds.Z>wall+h,"Half panel "+state);
            dome.StopBlink();
        }
        dome.Update(90,"ShutterOpen");
        Check(front.Children.Count==openParts,"Panel removed");
        Check(dome.Meet(origin,new Vector3D(-1,0,.4))==Obstacle.None &&
            dome.Meet(origin,new Vector3D(-1,0,.2))==Obstacle.Cover,"Rotated dome");
        var south=new DomeScene(r,look with { SouthernHemisphere=true });
        south.Update(0,"ShutterOpen");
        Check(south.Meet(origin,new Vector3D(0,1,.4))==Obstacle.None &&
            south.Meet(origin,new Vector3D(0,1,.2))==Obstacle.Cover,"South");
    }
}
