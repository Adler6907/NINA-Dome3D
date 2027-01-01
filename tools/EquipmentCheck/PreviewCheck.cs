using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;
using NINA.Dome3D.Controls;
using NINA.Dome3D.TelescopeModel;

internal static class PreviewCheck {
    private static void Verify(bool value,string label) {
        if (!value) throw new InvalidOperationException(label);
    }

    internal static void Run(string path) {
        foreach (var size in new[]{new Size(1418,995),new Size(980,610),new Size(770,630),new Size(560,480)}) {
            var (left,view)=SettingsLayout.Regions(size);
            var whole=new Rect(new Point(),size);
            Verify(whole.Contains(left) && whole.Contains(view) && !left.IntersectsWith(view),"Overlapping controls");
            Verify(size.Width>=910 ? left.Right<view.Left : view.Bottom<left.Top,"Bad layout");
        }
        var profile=new PreviewMountGeometry(1300,20,-30,30,340,12,true);
        var rig=PreviewMountGeometry.Place(profile,0,330,-51.18);
        Verify(rig.Height==1000 && rig.Axis==340 && rig.Lateral==12 &&
            rig.Pivot==new Vector3D(-20,30-EquipmentScene.PierNorthSouthOffset(-51.18),1330),"Profile geometry");
        Verify(PreviewMountGeometry.Place(null,0,330,-51.18).Height==1000,"Automatic height offline");
        foreach (double offset in new[]{-260.0,0,100,260}) {
            var manual=PreviewMountGeometry.Place(profile with {UpDown=offset},1200,330,-51.18);
            Verify(manual.Height==1200 && manual.Pivot.Z==1530,"Manual height");
            var calibrated=PreviewMountGeometry.Place(profile with {UpDown=offset},0,330,-51.18);
            Verify(calibrated.Pivot.Z-calibrated.Height-330==0,"Pier must stand on fixed floor");
            Verify(calibrated.Pivot.Z==1300+offset,"Calibrated vertical offset");
        }
        // Bent pier: the intersection stays at the profile offsets at any latitude.
        foreach (double lat in new[]{0.0,30,47,51.18,65}) {
            double c=Math.Cos(lat*Math.PI/180), lift=(600+330)*Math.Sin(lat*Math.PI/180);
            var bent=PreviewMountGeometry.Place(profile,1000,330,-lat,600);
            Verify(bent.Pivot.X==-20 && bent.Pivot.Y==30 && Math.Abs(bent.Pivot.Z-1000*c-lift)<1e-6,"Bent pier pivot");
            var auto=PreviewMountGeometry.Place(profile with {WallHeight=2000},0,330,-lat,600);
            Verify(Math.Abs(auto.Pivot.Z-2030)<1e-6 && Math.Abs(auto.Height*c-(2030-lift))<1e-6,"Bent pier automatic height");
        }
        var spec=new RigSettings(1000,300,0,330,110,1100,550,340,12,-51.18,Colors.White,Colors.Silver,path);
        var appearance=new DomeAppearance(1300,600,15,14,50,50,true,true,false,
            Color.FromRgb(123,156,174),"Segoe UI",180);
        // The rear edge of the opening, also for a shutter that stops before the zenith.
        foreach (double end in new[]{-85.0,-20,0,15,85}) {
            var round=new DomeScene(1400,appearance with { SlitBeyondZenith=end });
            round.Update(0,"ShutterClosed");
            var front=(Model3DGroup)round.Source.Children[round.Source.Children.Count-3];
            var panel=(MeshGeometry3D)((GeometryModel3D)front.Children[front.Children.Count-1]).Geometry;
            double rear=double.NegativeInfinity;
            foreach (var p in panel.Positions) if (Math.Abs(p.X)<1e-6) rear=Math.Max(rear,p.Y);
            Verify(Math.Abs(rear-1401*Math.Sin(end*Math.PI/180))<1e-6,"Slit end "+end+" "+rear);
        }
        var viewModel=new SettingsScene();
        var material=new DiffuseMaterial(Brushes.White);
        viewModel.Resize(835,590);
        viewModel.Apply(spec,rig.Pivot,-52,45,appearance,1400,true,48,"ShutterClosed",material,"Test");
        Verify(viewModel.DomeModel!=null && viewModel.GroundZ==0 && viewModel.DomeGroundCompass!=null,"Missing scene");
        Verify(viewModel.DomeStatusText=="Test" && viewModel.Model.Children.Count>0,"Model and status");
        var cards=new TelescopeCards();
        cards.SetBinding(FrameworkElement.DataContextProperty,
            new Binding(nameof(SettingsScene.TelescopeViews)) { Source=viewModel,Mode=BindingMode.OneWay });
        Verify(cards.Visibility==Visibility.Collapsed && viewModel.Axes.Count==1,"Overlay blocks the 3D camera");
        var views=TelescopeViewRenderer.Build(viewModel.Enclosure,viewModel.Axes,false,
            viewModel.MountTranslation,viewModel.XAxis,viewModel.YAxis,viewModel.RigTilt,
            new[]{(406.0,false,1.25)},CultureInfo.GetCultureInfo("de-DE"),key=>key);
        viewModel.ShowViews(views);
        Verify(cards.Visibility==Visibility.Visible && cards.Cards.Items.Count==1,"Preview did not switch");
        Verify(views[0].Image.IsFrozen && views[0].Optics.Contains("1,25°") &&
            views[0].Name=="MainTelescope" && views[0].Light.Contains("ImageCorner"),"Optics or translated labels");
        foreach (var size in new[]{new Size(128,96),new Size(96,190),new Size(640,350)}) {
            cards.Measure(size);
            cards.Arrange(new Rect(size));
            Verify(cards.RenderSize.Width<=size.Width && cards.RenderSize.Height<=size.Height,"Clipped telescope view");
        }
        viewModel.ShowViews(Array.Empty<TelescopeView>());
        Verify(cards.Visibility==Visibility.Collapsed && cards.Cards.Items.Count==0,"Return to 3D");
        var tube=viewModel.Model;
        var dome=viewModel.DomeModel;
        var saved=viewModel.Position;
        viewModel.Resize(500,740);
        Verify(viewModel.Position!=saved && double.IsFinite(viewModel.LookDirection.Length),"Resize");
        viewModel.Position=new Point3D(-4000,0,2500);
        viewModel.Apply(spec,rig.Pivot,-12,56,appearance,1400,true,270,"ShutterOpen",null,"",fade:65);
        Verify(viewModel.Enclosure.Fade==65 && viewModel.Position.X==-4000,"Preview fade reset the camera");
        Verify(tube==viewModel.Model && dome==viewModel.DomeModel && viewModel.DomeGroundCompass==null,
            "Unnecessary rebuild or stale compass");
        viewModel.Apply(spec with {Height=1200},rig.Pivot+new Vector3D(0,0,200),-12,56,appearance with {DomeOpacity=64},
            1400,true,270,"ShutterClosed",material,"");
        Verify(tube!=viewModel.Model && dome!=viewModel.DomeModel && viewModel.GroundZ==0,"Stale setup");
        Verify(viewModel.Position.X==-4000,"Lost private camera position");
        viewModel.ResetView();
        Verify(viewModel.Position.X!=-4000,"Reset failed");
        viewModel.ShowViews(views);
        viewModel.Apply(spec,rig.Pivot,-52,45,appearance,1400,false,48,"ShutterOpen",null,"");
        Verify(viewModel.Enclosure==null && cards.Visibility==Visibility.Collapsed,"Stale view without enclosure");
        Verify(viewModel.DomeModel==null && viewModel.SupportModel!=null,"Equipment-only view");
        viewModel.Stop();
        Console.WriteLine("Passed preview, profile, resizing, camera and layer checks.");
    }
}
