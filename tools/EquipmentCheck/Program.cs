using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;

internal static class Program {
    [STAThread]
    private static int Main() {
        string dir=Path.Combine(AppContext.BaseDirectory,"Resources");
        int failures=0, groups=0;
        void RunGroup(string name, Action check) {
            ++groups;
            try {
                check();
                Console.WriteLine($"PASS {name}");
            } catch (Exception ex) {
                failures++;
                Console.Error.WriteLine($"FAIL {name} - {ex}");
            }
        }

        // Report independent failures in one run. A single failure still
        // blocks the release before the Git push and package upload.
        RunGroup("Compass", OptionsCheck.CheckDisc);
        RunGroup("WPF editor", OptionsCheck.CheckEditor);
        RunGroup("Options navigation", NavigationCheck.Run);
        RunGroup("Localized hints", NavigationCheck.CheckHelp);
        RunGroup("Preview", () => PreviewCheck.Run(Path.Combine(dir,"RitcheyChretien.obj")));
        RunGroup("Roll-off roof", () => RoofCheck.Run(Path.Combine(dir,"RitcheyChretien.obj")));
        RunGroup("Telescope view", () => ViewCheck.Run(Path.Combine(dir,"RitcheyChretien.obj")));
        RunGroup("Horizontal slit bottom", SlitCheck.Run);
        RunGroup("Mounting and imaging train angles", () => AngleCheck.Run(dir));
        RunGroup("Equipment", () => CheckEquipment(dir));
        Console.WriteLine($"WPF checks · {failures} failed groups out of {groups}");
        return failures == 0 ? 0 : 1;
    }

    private static void CheckEquipment(string dir) {
        var scene = new EquipmentScene();
        int count=0;
        foreach (var name in new[]{"Default","Reflector","Refractor","RitcheyChretien","RitcheyChretienTruss","SchmidtCassegrain"}) {
            string path=Path.Combine(dir,name+".obj");
            var spec=new RigSettings(1000,300,0,330,110,0,0,0,0,-51.18,Colors.Red,Color.FromRgb(232,235,238),path);
            foreach (var setup in new[] {
                spec,
                spec with { Height=800, PierPaint=Colors.Teal, Camera=100, Diameter=280, Length=700, Tilt=-22 },
                spec with { Height=1400, PierPaint=Colors.DarkOrange, Top=320, Foot=640, Camera=135, Tilt=-74, Rise=390, Axis=450, Lateral=20 },
                spec with { Round=true, Foot=600 },
                spec with { Round=true, Arm=860, ArmWidth=265, Tilt=-47 },
                spec with { Arm=600, ArmWidth=240, Tilt=-47 },
                spec with { Arm=300, ArmWidth=160, Tilt=0, Top=600, Height=300, Rise=260 },
                spec with { Side=SideTube.Place(Path.Combine(dir,"Refractor.obj"),Colors.White,0,0,110,150,270,false) },
                spec with { Diameter=565, Length=1100, Axis=700, Lateral=20, Side=SideTube.Place(Path.Combine(dir,"Reflector.obj"),Colors.Navy,900,225,90,146,269,true) },
                spec with { Shift=-180, Train=600, Side=SideTube.Place(Path.Combine(dir,"Refractor.obj"),Colors.White,0,0,110,150,270,false,220,150) },
                spec with { Piggy=new PiggyTube(Path.Combine(dir,"Refractor.obj"),Colors.White,400,80,90,-60,200) },
                spec with { Shift=50, Side=SideTube.Place(Path.Combine(dir,"Refractor.obj"),Colors.White,0,0,110,150,270,false,-80),
                    Piggy=new PiggyTube(Path.Combine(dir,name+".obj"),Colors.Navy,0,0,110,0,245,true) },
                spec with { Arm=1500, ArmWidth=300, Tilt=-65, Height=1500, Rise=650 },
                spec
            }) {
                var rig=scene.Build(setup);
                OptionsCheck.CheckPaint(rig.Stand,rig.Tube,setup);
                foreach(var group in new[]{rig.Stand,rig.Drive,rig.Tube}) {
                    if(!group.IsFrozen || group.Bounds.IsEmpty || !double.IsFinite(group.Bounds.SizeX))
                        throw new Exception("Invalid WPF scene for "+name);
                    foreach (GeometryModel3D part in group.Children) {
                        var mesh=(MeshGeometry3D)part.Geometry;
                        if(mesh.Positions.Count!=mesh.Normals.Count || mesh.TriangleIndices.Count%3!=0)
                            throw new Exception("Invalid geometry for "+name);
                    }
                }
                if(Math.Abs(rig.Stand.Bounds.Z+EquipmentScene.PivotHeight(setup.Height,setup.Rise,setup.Arm,setup.Tilt))>.01)
                    throw new Exception("Unexpected pier foot height for "+name);
                ++count;
            }
        }
        // An angle cap used to leave one edge buried by 64.48 mm and the
        // other floating. Check both edges of the actual shaft, not the base plate.
        foreach (bool round in new[]{false,true}) {
            foreach (var (h,w,lat) in new[]{(300d,600d,51.18),(500d,1000d,51.18),
                    (1000d,300d,85d),(1000d,300d,51.18),(1000d,300d,0d)}) {
                var bent=new RigSettings(h,300,w,330,110,0,0,0,0,-lat,Colors.Red,Colors.Teal,
                    Path.Combine(dir,"RitcheyChretien.obj"),Arm:600,ArmWidth:240,Round:round);
                var stand=scene.Build(bent).Stand;
                double floor=-EquipmentScene.PivotHeight(h,330,600,-lat);
                if (Math.Abs(stand.Bounds.Z-floor)>1e-5) throw new Exception($"Bent pier below floor at {lat}");
                // The first pier-coloured model is the shaft. Its contact
                // ring must cover both halves of the footing.
                double centre=930*Math.Cos(lat*Math.PI/180)-h*Math.Sin(lat*Math.PI/180);
                bool front=false, back=false;
                foreach (GeometryModel3D model in stand.Children) {
                    if (model.Material is not MaterialGroup g || g.Children[0] is not DiffuseMaterial d ||
                        d.Brush is not SolidColorBrush paint || paint.Color!=Colors.Teal) continue;
                    foreach (var p in ((MeshGeometry3D)model.Geometry).Positions) {
                        var v=model.Transform.Transform(p);
                        if (!double.IsFinite(v.Z) || v.Z<floor-1e-5) throw new Exception("Invalid shaft");
                        if (Math.Abs(v.Z-floor)>1e-5) continue;
                        front |= v.Y<centre-w*.49;
                        back |= v.Y>centre+w*.49;
                    }
                    break;
                }
                if (!front || !back) throw new Exception($"Missing floor contact at {lat}, round={round}");
            }
        }
        // RC 565 mm and SCT 225 mm on a common plate: both rest on the same
        // plane. The axes are 415 mm apart sideways and 229 mm in height.
        var pair=new RigSettings(1000,300,0,330,110,1100,565,700,0,-47,Colors.Red,Colors.Teal,
            Path.Combine(dir,"RitcheyChretien.obj"),
            Side:SideTube.Place(Path.Combine(dir,"SchmidtCassegrain.obj"),Colors.White,900,225,110,146,269,false));
        double gap=scene.TubeGap(pair);
        if(gap<68 || gap>76) throw new Exception("Unexpected tube gap "+gap);
        if(scene.TubeGap(pair with { Side=pair.Side.Value with { X=-100 } })>=0) throw new Exception("Missed overlap");
        var both=scene.Build(pair).Tube.Bounds;
        if(Math.Abs(both.X+269+112.5)>4 || Math.Abs(both.X+both.SizeX-146-282.5)>4)
            throw new Exception("Unexpected side-by-side extent "+both);
        // A piggyback telescope raises the top and never widens the check
        // against the tube that carries it.
        var rider=new PiggyTube(Path.Combine(dir,"Refractor.obj"),Colors.White,400,100,90);
        if(!double.IsPositiveInfinity(scene.TubeGap(pair with { Side=null, Piggy=rider }))) throw new Exception("Unexpected single gap");
        if(Math.Abs(scene.TubeGap(pair with { Piggy=rider })-gap)>1e-6) throw new Exception("Unexpected piggyback gap");
        if(scene.TubeGap(pair with { Piggy=rider with { OnSecond=true, Diameter=300 } })>=gap) throw new Exception("Missed piggyback neighbour");
        var carried=scene.Build(pair with { Piggy=rider }).Tube.Bounds;
        if(carried.Z+carried.SizeZ<both.Z+both.SizeZ+100 || Math.Abs(carried.X-both.X)>.01) throw new Exception("Unexpected piggyback position");
        // The shift moves the telescope only. A longer train moves the camera
        // back by the difference and leaves the front of the tube in place.
        foreach (var name in new[]{"Refractor","Reflector"}) {
            var plain=new RigSettings(1000,300,0,330,110,0,0,0,0,-47,Colors.Red,Colors.Teal,Path.Combine(dir,name+".obj"));
            var start=scene.Build(plain).Tube.Bounds;
            var moved=scene.Build(plain with { Shift=150 }).Tube.Bounds;
            if(Math.Abs(moved.Y-start.Y+150)>.01) throw new Exception("Unexpected shift for "+name);
            foreach (double train in new[]{100.0,245,700}) {
                var b=scene.Build(plain with { Train=train }).Tube.Bounds;
                double back=name=="Reflector" ? b.Z+b.SizeZ-start.Z-start.SizeZ : b.Y+b.SizeY-start.Y-start.SizeY;
                if(Math.Abs(b.Y-start.Y)>.01 || Math.Abs(back-train+245)>.01) throw new Exception("Unexpected train for "+name+" "+back);
            }
        }
        Console.WriteLine($"Passed {count} WPF equipment assemblies.");
    }
}
