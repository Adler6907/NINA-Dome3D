using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;
using NINA.Dome3D.Helpers;

internal static class RoofCheck {
    private static void Verify(bool value,string label) {
        if (!value) throw new InvalidOperationException(label);
    }

    private static Rect3D Extent(RoofScene scene) {
        var box=Rect3D.Empty;
        foreach (var p in scene.Outline()) box.Union(p);
        return box;
    }

    internal static void Run(string path) {
        var look=new DomeAppearance(1500,700,15,14,18,50,true,true,false,
            Color.FromRgb(123,156,174),"Segoe UI",180);
        var spec=new RoofSettings(4000,3000,1500,RoofType.Gable,30,200,100,80,false,false,
            0,3500,true,0,2,100,Colors.Gray);
        double peak=1700+1500*Math.Tan(Math.PI/6)+80/Math.Cos(Math.PI/6);

        // North is -Y and east is -X. The southern scene is turned by 180 degrees.
        var north=Extent(new RoofScene(spec,look));
        Verify(Math.Abs(north.Y+5600)<1e-6 && Math.Abs(north.Y+north.SizeY-2100)<1e-6,"Travel to the north "+north);
        Verify(Math.Abs(north.SizeX-3200)<1e-6 && north.Z==0 && Math.Abs(north.SizeZ-peak)<1e-6,"Roof size "+north);
        var east=Extent(new RoofScene(spec with { Azimuth=90 },look));
        Verify(Math.Abs(east.X+5600)<1e-6 && Math.Abs(east.X+east.SizeX-2100)<1e-6,"Travel to the east "+east);
        var south=Extent(new RoofScene(spec,look with { SouthernHemisphere=true }));
        Verify(Math.Abs(south.Y+south.SizeY-5600)<1e-6,"Southern hemisphere "+south);

        // The pier shift turns with the building: roll direction, then to the right.
        void Pier(double azimuth,bool southern,double x,double y) {
            var shift=(spec with { Azimuth=azimuth, PierAlong=300, PierAcross=100 }).PierShift(southern);
            Verify(Math.Abs(shift.X-x)+Math.Abs(shift.Y-y)<1e-9 && shift.Z==0,"Pier shift "+shift);
        }
        Pier(0,false,-100,-300);   // north and east
        Pier(90,false,-300,100);   // east and south
        Pier(0,true,100,300);
        Verify((spec with { PierAlong=1999, PierAcross=-1499 }).PierInside && !(spec with { PierAcross=1500 }).PierInside,"Pier inside the walls");

        Verify(spec.ClearOpening==3400 && spec.ClearPercent==85,"Clear opening");
        Verify((spec with { Travel=9000 }).ClearOpening==4000 && (spec with { Travel=50 }).ClearOpening==0,"Opening limits");
        Verify(spec.Outrigger==3500 && (spec with { TrackLength=2000 }).Outrigger==2000,"Outrigger length");

        foreach (RoofType form in Enum.GetValues<RoofType>())
            foreach (bool turned in new[]{false,true})
                foreach (bool reversed in new[]{false,true})
                    foreach (double pitch in new[]{0.0,25,60})
                        foreach (var size in new[]{spec,spec with { Length=1000, Width=20000, Wall=100, Side=0, Overhang=0, Travel=0, Posts=0, Beam=400 }}) {
                            var scene=new RoofScene(size with { Form=form, Turned=turned, Reversed=reversed, Pitch=pitch },look);
                            foreach (var state in new[]{"ShutterClosed","ShutterOpening","ShutterOpen","ShutterClosing","ShutterError"}) {
                                scene.Update(double.NaN,state);
                                double part=state=="ShutterClosed" ? 0 : state=="ShutterOpen" ? 1 : .5;
                                Verify(scene.Position==size.Travel*part,"Position "+state);
                                Verify(!scene.Model.Bounds.IsEmpty && double.IsFinite(scene.Model.Bounds.SizeX),"Bounds "+form);
                            }
                            scene.StopBlink();
                        }

        // The slider fades surfaces facing the viewer, never the far side or a warning.
        static int Strongest(Model3D model,bool back) => model switch {
            Model3DGroup group => group.Children.Select(m=>Strongest(m,back)).DefaultIfEmpty(0).Max(),
            GeometryModel3D part => (back ? part.BackMaterial : part.Material) switch {
                DiffuseMaterial m => ((SolidColorBrush)m.Brush).Color.A,
                EmissiveMaterial { Brush: SolidColorBrush b } => b.Color.A,
                _ => 0
            },
            _ => 0
        };
        var plain=look with { CardinalLetters=false, AzimuthTicks=false, WallOpacity=80, DomeOpacity=90, ShutterOpacity=100 };
        foreach (var scene in new EnclosureScene[]{new RoofScene(spec with { Track=false },plain),new DomeScene(1400,plain)}) {
            scene.Update(0,"ShutterOpening");
            Verify(Strongest(scene.Model,false)==255 && Strongest(scene.Model,true)==255,"Default without fading");
            scene.Fade=100;
            Verify(Strongest(scene.Model,true)==255,"Far side must keep its opacity");
            if (scene is DomeScene) Verify(Strongest(scene.Model,false)==220,"Near side must fade except the frame");
            scene.Update(0,"ShutterError");
            scene.Fade=50;
            Verify(Strongest(scene.Model,false)>=220,"A warning stays visible");
            scene.StopBlink();
        }

        // The part beyond the wall top is drawn first, without duplicates.
        var view=new RoofScene(spec,look);
        int count=view.Model.Children.Count;
        var last=view.Model.Children[count-1];
        view.ViewFrom(new Point3D(0,0,100));
        Verify(view.Model.Children.Count==count && view.Model.Children[count-1]!=last,"Order from below");
        view.ViewFrom(new Point3D(0,0,5000));
        Verify(view.Model.Children[count-1]==last,"Order from above");

        // Switching the enclosure in the preview replaces only the building.
        var preview=new SettingsScene();
        var rig=new RigSettings(1000,300,0,330,110,0,0,0,0,-47,Colors.White,Colors.Silver,path);
        void Show(RoofSettings? roof,string state) =>
            preview.Apply(rig,new Vector3D(0,0,1330),-52,45,look,1400,true,48,state,null,"",roof);
        preview.Resize(800,600);
        Show(null,"ShutterOpen");
        var dome=preview.DomeModel; var tube=preview.Model;
        Show(spec,"ShutterOpen");
        var house=preview.DomeModel; var camera=preview.Position;
        Verify(house!=dome && tube==preview.Model,"Switch to roof");
        Show(spec,"ShutterClosed");
        Verify(house==preview.DomeModel && camera==preview.Position,"View jumps while closing");
        Show(spec with { Travel=2000 },"ShutterClosed");
        Verify(house!=preview.DomeModel,"Stale roof");
        Show(null,"ShutterClosed");
        Verify(preview.DomeModel!=null,"Switch to dome");
        preview.Stop();
        Console.WriteLine("Passed roll-off roof geometry, states and preview.");
    }
}
