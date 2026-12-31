using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;
using NINA.Dome3D.Helpers;
using NINA.Dome3D.TelescopeModel;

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
        var pierRig=new RigSettings(1000,300,0,330,110,0,0,0,0,-47,Colors.White,Colors.Silver,path);
        bool Inside(RoofSettings building, bool southern=false, double east=0, double northShift=0, double arm=0) {
            double sign=southern ? -1 : 1;
            var profile=new PreviewMountGeometry(building.Wall,sign*east,sign*northShift,0,0,0,true);
            var layout=PreviewMountGeometry.Place(profile,pierRig.Height,pierRig.Rise,pierRig.Tilt,arm);
            var pivot=layout.Pivot+building.PierShift(southern);
            return building.ContainsPierCentre(pivot,pierRig with { Arm=arm },southern);
        }
        foreach (bool southern in new[]{false,true}) {
            Verify(Inside(spec with { PierAlong=1999, PierAcross=-1499 },southern),"Just inside");
            Verify(!Inside(spec with { PierAcross=1500, Azimuth=37 },southern),"On the rotated wall");
            Verify(!Inside(spec with { PierAcross=1400 },southern,east:200),"Profile moves pier outside");
            Verify(Inside(spec with { PierAcross=1600 },southern,east:-200),"Profile brings pier inside");
            Verify(!Inside(spec with { PierAlong=1900, Azimuth=90 },southern,east:200),"Opening to the east");
            Verify(!Inside(spec with { PierAcross=-1400, Azimuth=90 },southern,northShift:200),"Across after rotation");
        }
        Verify(!Inside(spec with { PierAlong=1950 },arm:600),"Bent pier foot beyond the wall");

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

        // The slider moves a section plane from the viewer to the far side.
        static void Pieces(Model3D model,Matrix3D outer,Action<GeometryModel3D,Matrix3D> action) {
            var m=model.Transform.Value;
            m.Append(outer);
            if (model is Model3DGroup group) foreach (var child in group.Children) Pieces(child,m,action);
            else if (model is GeometryModel3D part) action(part,m);
        }
        var eye=new Point3D(-3000,-7000,4000);
        // Visible area, and the depth of the nearest visible point.
        (double Area,double Front,double Back) See(EnclosureScene scene) {
            double area=0, front=1e9, back=-1e9;
            var box=Rect3D.Empty;
            Pieces(scene.Source,Matrix3D.Identity,(part,m)=>{ foreach (var p in ((MeshGeometry3D)part.Geometry).Positions) box.Union(m.Transform(p)); });
            var view=new Point3D(box.X+box.SizeX/2,box.Y+box.SizeY/2,box.Z+box.SizeZ/2)-eye;
            view.Normalize();
            Pieces(scene.Model,Matrix3D.Identity,(part,m)=>{
                var mesh=(MeshGeometry3D)part.Geometry;
                if (part.Material==null && part.BackMaterial==null) return;
                for (int i=0;i<mesh.TriangleIndices.Count;i+=3) {
                    var a=m.Transform(mesh.Positions[mesh.TriangleIndices[i]]);
                    var b=m.Transform(mesh.Positions[mesh.TriangleIndices[i+1]]);
                    var c=m.Transform(mesh.Positions[mesh.TriangleIndices[i+2]]);
                    area+=Vector3D.CrossProduct(b-a,c-a).Length/2;
                    foreach (var p in new[]{a,b,c}) {
                        double d=Vector3D.DotProduct(p-eye,view);
                        front=Math.Min(front,d); back=Math.Max(back,d);
                    }
                }
            });
            return (area,front,back);
        }
        foreach (var scene in new EnclosureScene[]{new RoofScene(spec with { Azimuth=20 },look),new DomeScene(1400,look)}) {
            scene.ViewFrom(eye);
            foreach (var state in new[]{"ShutterClosed","ShutterOpen","ShutterOpening"}) {
                scene.Fade=0;
                scene.Update(35,state);
                var whole=See(scene);
                Verify(scene.Model.Children.Count==1 && scene.Model.Children[0]==scene.Source,"Complete enclosure at 0");
                scene.Fade=.01;
                // Slicing alone must not lose or duplicate any surface.
                Verify(Math.Abs(See(scene).Area/whole.Area-1)<.001,"Area of the slices "+state);
                double limit=whole.Area*1.001;
                for (double fade=10;fade<100;fade+=10) {
                    scene.Fade=fade;
                    var rest=See(scene);
                    Verify(rest.Area<limit+1 && rest.Back>whole.Back-1,"Cut from the front "+state+" "+fade);
                    limit=rest.Area;
                }
                Verify(See(scene).Front>whole.Front+(whole.Back-whole.Front)*.5,"The near part is gone");
                scene.Fade=100;
                Verify(See(scene).Area<whole.Area*.001,"Nothing left at 100");
                // The cut follows the camera.
                scene.Fade=50;
                var before=See(scene).Front;
                scene.ViewFrom(new Point3D(3000,7000,4000));
                Verify(Math.Abs(See(scene).Front-before)>100,"Cut turns with the view");
                scene.ViewFrom(eye);
            }
            scene.Fade=100;
            scene.Update(35,"ShutterError");
            Verify(See(scene).Area>1e6,"A warning stays complete");
            scene.StopBlink();
        }
        Verify(Cutaway.Opacity(0,0)==1 && Cutaway.Opacity(1,1)==0 && Cutaway.Opacity(.2,.5)==0 && Cutaway.Opacity(.9,.5)==1,"Soft edge");

        // The part beyond the wall top is drawn first, without duplicates.
        var view=new RoofScene(spec,look);
        int count=view.Source.Children.Count;
        var last=view.Source.Children[count-1];
        view.ViewFrom(new Point3D(0,0,100));
        Verify(view.Source.Children.Count==count && view.Source.Children[count-1]!=last,"Order from below");
        view.ViewFrom(new Point3D(0,0,5000));
        Verify(view.Source.Children[count-1]==last,"Order from above");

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
