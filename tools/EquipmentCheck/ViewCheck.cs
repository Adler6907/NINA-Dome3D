using System;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;
using NINA.Dome3D.Helpers;
using NINA.Dome3D.TelescopeModel;

internal static class ViewCheck {
    private static void Verify(bool value,string label) {
        if (!value) throw new InvalidOperationException(label);
    }

    // Spherical astronomy against the drawn tube, on both hemispheres.
    private static void CheckPointing() {
        Verify(MountPose.HasCoordinates(0,-90,24,90) && MountPose.HasCoordinates(24,90,0,-90),"Coordinate limits");
        Verify(!MountPose.HasCoordinates(double.NaN,0,10,48) && !MountPose.HasCoordinates(3,91,10,48) &&
               !MountPose.HasCoordinates(3,0,double.NegativeInfinity,48) && !MountPose.HasCoordinates(3,0,10,double.NaN),
               "Missing or invalid pointing");
        const double rad=Math.PI/180;
        foreach (double lat in new[]{70,47,5,0,-5,-33,-70.0})
            foreach (bool west in new[]{false,true})
                for (double dec=-85;dec<=85;dec+=17)
                    for (double ha=0;ha<360;ha+=15) {
                        var (x,y)=MountPose.Angles(dec,ha,lat,west);
                        var tube=ApertureView.Turn(0,-1,0,x,y,-Math.Abs(lat));
                        double up=Math.Sin(lat*rad)*Math.Sin(dec*rad)+Math.Cos(lat*rad)*Math.Cos(dec*rad)*Math.Cos(ha*rad);
                        double north=Math.Cos(lat*rad)*Math.Sin(dec*rad)-Math.Sin(lat*rad)*Math.Cos(dec*rad)*Math.Cos(ha*rad);
                        double east=-Math.Cos(dec*rad)*Math.Sin(ha*rad);
                        // North is -Y and east is -X, turned by 180 degrees in the south.
                        double s=lat<0 ? 1 : -1;
                        Verify(Math.Abs(tube.X-s*east)+Math.Abs(tube.Y-s*north)+Math.Abs(tube.Z-up)<1e-9,
                            $"Pointing at latitude {lat}, HA {ha}, DEC {dec}");
                        // Normal pointing state: tube east of the pier at the
                        // meridian and above the counterweight in the west.
                        var saddle=ApertureView.Turn(0,0,1,x,y,-Math.Abs(lat));
                        if (ha==0) Verify(saddle.X*s*(west ? -1 : 1)>.999,"Pier side at latitude "+lat);
                        if (ha==(west ? 270 : 90) && Math.Abs(lat)<80) Verify(saddle.Z>.3,"Counterweight at latitude "+lat);
                    }
    }

    internal static void Run(string path) {
        CheckPointing();
        // The angles must match the transforms of the viewport.
        foreach (var (dec,ra,tilt) in new[]{(-52.0,45.0,-47.0),(130.0,-200.0,-10.0)}) {
            var m=Matrix3D.Identity;
            m.Rotate(new Quaternion(new Vector3D(0,0,1),dec));
            m.Rotate(new Quaternion(new Vector3D(0,1,0),ra));
            m.Rotate(new Quaternion(new Vector3D(1,0,0),tilt));
            var a=m.Transform(new Point3D(30,-400,200));
            var b=ApertureView.Turn(30,-400,200,dec,ra,tilt);
            Verify((a-new Point3D(b.X,b.Y,b.Z)).Length<1e-6,"Viewport transforms");
        }

        var look=new DomeAppearance(1300,700,15,14,18,50,false,false,false,Colors.Gray,"Segoe UI",180);
        var dome=new DomeScene(1400,look);
        var axis=new OpticalAxis(0,0,0,250);
        // Level polar axis: the tube at DEC 0 points along -Y. Tilt raises it.
        ApertureView See(EnclosureScene scene,double tilt,double field=0,double x=0,double aperture=250) =>
            ApertureView.Render(scene,axis with { X=x },new Vector3D(0,0,1300),0,0,tilt,aperture,field);
        // Negative tilt about X points the front, -Y, up.
        dome.Update(0,"ShutterOpen");
        foreach (bool side in new[]{true,false}) {
            var cards=TelescopeViewRenderer.Build(dome,new[]{axis,axis with {X=350}},side,
                new Vector3D(0,0,1300),0,0,-45,new[]{(250.0,false,2.0),(250.0,true,2.0)},
                System.Globalization.CultureInfo.InvariantCulture,key=>key);
            Verify(cards.Count==2 && cards[1].Name==(side ? "SecondTube" : "Piggyback") &&
                cards[1].Optics.StartsWith("≈") && cards[0].Obstacles.Count==0 &&
                cards[1].Obstacles.Count>0,"Aperture cards and axis order");
        }
        var clear=See(dome,-45,2);
        Verify(clear.Centre==1 && clear.Corner==1 && !clear.Blocked[2],"Clear slit");
        // The optical axis lies on the edge of the slit: half of the beam passes.
        var half=See(dome,-45,2,350);
        Verify(Math.Abs(half.Centre-.5)<.02 && half.Corner<half.Centre-.05 && half.Blocked[2] && !half.Blocked[3],"Half blocked "+half.Centre+" "+half.Corner);
        // Facing north, east (-X) is on the right. The shell covers that half.
        int row=ApertureView.Size/2*ApertureView.Size, sky=ApertureView.Colors[0].R, shell=ApertureView.Colors[2].R;
        var east=See(dome,-45,0,-350);
        Verify(east.Pixels[(row+80)*4+2]==shell && east.Pixels[(row+16)*4+2]==sky,"Left and right");
        // Up is towards the zenith: at the end of the opening the shell is above.
        var top=See(dome,-105);
        Verify(top.Centre>.3 && top.Centre<.7 && top.Blocked[2],"End of the opening "+top.Centre);
        dome.Update(0,"ShutterClosed");
        var closed=See(dome,-45);
        Verify(closed.Centre==0 && closed.Blocked[3],"Closed shutter");
        dome.Update(90,"ShutterOpen");
        Verify(See(dome,-45).Centre==0,"Dome turned away");
        dome.Update(0,"ShutterError");
        Verify(dome.Symbolic,"Unknown state");
        dome.StopBlink();

        var spec=new RoofSettings(4000,3000,1300,RoofType.Gable,30,200,100,80,false,false,
            0,3500,true,0,2,100,Colors.Gray);
        var roof=new RoofScene(spec,look);
        roof.Update(0,"ShutterOpen");
        Verify(See(roof,-80).Centre==1,"Open roof");
        Verify(See(roof,-10).Centre<1,"Parked roof in front");
        roof.Update(0,"ShutterClosed");
        Verify(See(roof,-80).Centre==0,"Closed roof");

        // One axis for each telescope, and a wider field sees the edge earlier.
        var rig=new EquipmentScene();
        var one=new RigSettings(1000,300,0,330,110,0,0,0,0,-47,Colors.White,Colors.Silver,path);
        rig.Build(one);
        Verify(rig.Axes.Count==1 && rig.Axes[0].Pupil>0,"Mirror at the rear");
        string lens=path.Replace("RitcheyChretien","Refractor");
        rig.Build(one with { Shift=100, Side=SideTube.Place(lens,Colors.White,0,0,110,150,270,false),
            Piggy=new PiggyTube(lens,Colors.White,400,80,90) });
        Verify(rig.Axes.Count==3 && rig.Axes[0].X==150 && rig.Axes[1].X==-270 && rig.Axes[1].Pupil<0 &&
            rig.Axes[2].X==150 && rig.Axes[2].Z>rig.Axes[0].Z,"Axes of three telescopes");
        Verify(Math.Abs(ApertureView.Field(6248,4176,3.76,1000)-1.6190)<.001 && double.IsNaN(ApertureView.Field(0,0,3.76,1000)),"Field of view");
        Console.WriteLine("Passed telescope view through dome and roof.");
    }
}
