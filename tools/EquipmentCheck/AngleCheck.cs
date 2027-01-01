using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;

internal static class AngleCheck {
    private static void Verify(bool valid,string what) {
        if (!valid) throw new InvalidOperationException("Mounting angles: "+what);
    }

    // Independent reference in the plane seen from the rear of the tube.
    private static Point3D Rotated(Point3D p,OpticalAxis pivot,double angle) {
        double a=angle*Math.PI/180, c=Math.Cos(a), s=Math.Sin(a);
        double x=p.X-pivot.X, z=p.Z-pivot.Z;
        return new Point3D(pivot.X+c*x-s*z,p.Y,pivot.Z+s*x+c*z);
    }

    private static Point3D Centre(OpticalAxis a) => new Point3D(a.X,a.Pupil,a.Z);

    // Check actual WPF points after sizing and placement, including the bracket.
    private static void CheckPart(Model3DGroup original,Model3DGroup moved,int index,
            OpticalAxis pivot,double angle,OpticalAxis host=default,double orbit=0) {
        var before=(GeometryModel3D)original.Children[index];
        var after=(GeometryModel3D)moved.Children[index];
        var points=((MeshGeometry3D)before.Geometry).Positions;
        var current=((MeshGeometry3D)after.Geometry).Positions;
        Verify(points.Count==current.Count,"mesh vertex count");
        for (int i=0;i<points.Count;i++) {
            var expected=Rotated(before.Transform.Transform(points[i]),pivot,angle);
            if (orbit!=0) expected=Rotated(expected,host,orbit);
            var actual=after.Transform.Transform(current[i]);
            Verify((actual-expected).Length<1e-6,"part transform");
        }
    }

    internal static void Run(string dir) {
        string newton=Path.Combine(dir,"Reflector.obj");
        string refractor=Path.Combine(dir,"Refractor.obj");
        var parts=LocalObjReader.Load(newton).Parts;
        var scene=new EquipmentScene();
        var main=new RigSettings(1000,310,0,330,110,1000,400,0,37,-48,Colors.Black,Colors.White,
            newton,Shift:115,Train:200);
        var guide=new PiggyTube(refractor,Colors.White,0,0,110,-32,255);
        var setup=main with { Piggy=guide };
        var baseline=scene.Build(setup).Tube;
        var original=scene.Axes;
        Verify(original.Count==2 && original[1].X==original[0].X && original[1].Z>original[0].Z,"defaults");
        foreach (double angle in new double[]{0,37.5,90,180,270,360}) {
            double orbit=angle==360 ? 360 : (angle+90)%360;
            var moved=scene.Build(setup with { TrainAngle=angle, Piggy=guide with { Angle=orbit } }).Tube;
            Verify(scene.Axes[0]==original[0],"main optical axis changed");
            var target=Rotated(Centre(original[1]),original[0],orbit);
            Verify((Centre(scene.Axes[1])-target).Length<1e-6,"guide pupil and longitudinal shift");
            Verify(scene.Axes[1].Diameter==original[1].Diameter,"guide diameter");
            for (int i=0;i<parts.Count;i++)
                CheckPart(baseline,moved,i,original[0],parts[i].Motion=="Tube" ? 0 : angle);
            // The riser immediately follows the main tube. The last clamp part belongs to the guide.
            CheckPart(baseline,moved,parts.Count,original[0],orbit);
            CheckPart(baseline,moved,parts.Count+1,original[0],orbit);
            CheckPart(baseline,moved,moved.Children.Count-1,original[0],orbit);
            CheckPart(baseline,moved,moved.Children.Count-2,original[0],0);
        }

        // Two Newtonians on a common plate. Move a third around the second
        // and turn its train relative to its own saddle. Exercise both sides.
        foreach (bool swap in new[]{false,true}) {
            var side=SideTube.Place(newton,Colors.Red,940,250,90,210,210,swap,-42,300);
            var rider=new PiggyTube(newton,Colors.White,460,100,60,55,120,true);
            var pair=main with { Side=side,Piggy=rider };
            var before=scene.Build(pair).Tube;
            var axes=scene.Axes;
            double towards=swap ? 90 : 270;
            var next=pair with { Side=side with { TrainAngle=135 }, Piggy=rider with { Angle=towards,TrainAngle=70 } };
            var after=scene.Build(next).Tube;
            Verify(scene.Axes[0]==axes[0] && scene.Axes[1]==axes[1],"carrier axes changed");
            Verify((Centre(scene.Axes[2])-Rotated(Centre(axes[2]),axes[1],towards)).Length<1e-6,"second host");
            Verify(scene.TubeGap(next)<scene.TubeGap(pair),"tube gap did not follow guide");
            for (int i=0;i<parts.Count;i++) {
                bool train=parts[i].Motion!="Tube";
                CheckPart(before,after,i,axes[0],0);
                CheckPart(before,after,i+parts.Count,axes[1],train ? 135 : 0);
                // The plate and the riser precede the piggyback tube.
                CheckPart(before,after,i+2*parts.Count+2,axes[2],train ? 70 : 0,axes[1],towards);
            }
        }

        // Switching away from a Newtonian must leave the axial train unchanged.
        var axial=main with { Tube=refractor };
        var fixedTube=scene.Build(axial).Tube;
        var same=scene.Build(axial with { TrainAngle=90 }).Tube;
        for (int i=0;i<fixedTube.Children.Count;i++)
            CheckPart(fixedTube,same,i,scene.Axes[0],0);
    }
}
