using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;

internal static class Program {
    [STAThread]
    private static int Main() {
        string dir=Path.Combine(AppContext.BaseDirectory,"Resources");
        int failures=0;
        void RunGroup(string name, Action check) {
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
        RunGroup("Preview", () => PreviewCheck.Run(Path.Combine(dir,"RitcheyChretien.obj")));
        RunGroup("Equipment", () => CheckEquipment(dir));
        Console.WriteLine($"WPF checks · {failures} failed groups out of 4");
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
        Console.WriteLine($"Passed {count} WPF equipment assemblies.");
    }
}
