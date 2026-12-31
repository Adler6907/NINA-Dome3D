using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;
using NINA.Dome3D.Controls;

internal static class OptionsCheck {
    private static void Check(bool success, string detail) {
        if (!success) throw new InvalidOperationException(detail);
    }

    private static Color FirstColour(GeometryModel3D part) {
        Material m=part.Material;
        if (m is MaterialGroup group) m=group.Children[0];
        return ((SolidColorBrush)((DiffuseMaterial)m).Brush).Color;
    }

    internal static void CheckPaint(Model3DGroup stand, Model3DGroup tube, RigSettings spec) {
        var colours=stand.Children.Cast<GeometryModel3D>().Select(FirstColour).ToArray();
        Check(colours.Count(c=>c==spec.PierPaint)==3, "Paint the body, foot and cover only");
        Check(colours.Contains(Color.FromRgb(177,189,198)), "Missing metal finish");
        var ota=tube.Children.Cast<GeometryModel3D>().Select(FirstColour).ToArray();
        Check(ota.Contains(spec.Paint) && !ota.Contains(spec.PierPaint),"Check tube and pier paint isolation");
    }

    internal static void CheckDisc() {
        var mesh=CompassDisc.Mesh;
        Check(mesh.IsFrozen && mesh.TriangleIndices.Count==3*CompassDisc.Segments,"Incomplete disc");
        for (int i=1;i<mesh.Positions.Count;i++) {
            var p=mesh.Positions[i];
            var uv=mesh.TextureCoordinates[i];
            Check(Math.Abs(p.X*p.X+p.Y*p.Y-1000000)<1e-6 && p.Z==0, "Outside circular outline");
            Check(Math.Abs(uv.X-(.5-p.X/2000))<1e-9 && Math.Abs(uv.Y-(.5+p.Y/2000))<1e-9, "Compass orientation");
        }
        for (int i=0;i<mesh.TriangleIndices.Count;i+=3) {
            var a=mesh.Positions[mesh.TriangleIndices[i]];
            var b=mesh.Positions[mesh.TriangleIndices[i+1]];
            var c=mesh.Positions[mesh.TriangleIndices[i+2]];
            Check(Vector3D.CrossProduct(b-a,c-a).Z>0,"Reversed compass triangle");
        }
        // Fixed expectations in mm. The small-dome inset is 0.5%, with a
        // 1000 mm maximum radius. Include both sides of the crossover.
        var mat = new DiffuseMaterial(Brushes.White);
        mat.Freeze();
        foreach (var (radius, target) in new[] {
            (650d, 646.75d), (1000d, 995d), (1005d, 999.975d),
            (1006d, 1000d), (1300d, 1000d), (double.PositiveInfinity, 1000d)
        }) {
            var disc = CompassDisc.Create(mat, radius);
            string label = $"Compass R={radius:R} mm";
            Check(disc != null, $"{label} · model missing");
            Check(ReferenceEquals(disc.Material, mat), $"{label} · unexpected front material");
            Check(ReferenceEquals(disc.BackMaterial, mat), $"{label} · unexpected back material");
            Check(ReferenceEquals(disc.Geometry, mesh), $"{label} · unexpected mesh");
            Check(mesh.Positions.Count == CompassDisc.Segments + 1, $"{label} · invalid vertex count");

            // Measure the rendered geometry directly. Apply the model transform
            // exactly once to each vertex, including the centre. Retain the WPF
            // bounding box in diagnostics so differences are visible.
            const double toleranceMm = 1e-6;
            var modelToWorld = disc.Transform.Value;
            double minX = double.PositiveInfinity, minY = double.PositiveInfinity;
            double maxX = double.NegativeInfinity, maxY = double.NegativeInfinity;
            for (int i = 0; i < mesh.Positions.Count; ++i) {
                var point = modelToWorld.Transform(mesh.Positions[i]);
                double angle = 2 * Math.PI * (i - 1) / CompassDisc.Segments;
                var expected = i == 0 ? new Point3D(0,0,0)
                    : new Point3D(target * Math.Cos(angle), target * Math.Sin(angle), 0);
                double error = (point - expected).Length;
                Check(double.IsFinite(error) && error <= toleranceMm,
                    $"{label} · vertex {i}, expected {expected}, actual {point}, deviation {error:R} mm");
                minX = Math.Min(minX, point.X);
                maxX = Math.Max(maxX, point.X);
                minY = Math.Min(minY, point.Y);
                maxY = Math.Max(maxY, point.Y);
            }
            double width = maxX - minX, depth = maxY - minY;
            Console.WriteLine($"{label} · XY {width:R} x {depth:R} mm · expected diameter {2*target:R} mm · WPF SizeX {disc.Bounds.SizeX:R} mm");
            Check(Math.Abs(width - 2*target) <= toleranceMm && Math.Abs(depth - 2*target) <= toleranceMm,
                $"{label} · wrong diameter {width:R} x {depth:R} mm, expected {2*target:R} mm");
        }
    }

    public sealed class Probe {
        private double number=1000;
        public int Writes { get; private set; }
        public double Number {
            get => number;
            set { number=value; Writes++; }
        }
    }

    internal static void CheckEditor() {
        Check(DomeNumberConverter.TryNumber("110,5",System.Globalization.CultureInfo.InvariantCulture,out var number)
              && number==110.5, "Decimal comma");
        Check(!DomeNumberConverter.TryNumber("1.234,5",System.Globalization.CultureInfo.InvariantCulture,out _),
              "Ambiguous number");
        var model=new Probe();
        var field=new TextBox { Language=XmlLanguage.GetLanguage("de-DE") };
        field.SetBinding(TextBox.TextProperty,new Binding(nameof(Probe.Number)) {
            Source=model, Mode=BindingMode.TwoWay, Converter=new DomeNumberConverter(),
            UpdateSourceTrigger=UpdateSourceTrigger.LostFocus
        });
        var binding=field.GetBindingExpression(TextBox.TextProperty);
        var slider=new DomeSlider { Minimum=290, Maximum=5000, TickFrequency=10, SmallChange=10,
            ZeroAtMinimum=true, Editor=field };
        var stack=new StackPanel();
        stack.Children.Add(slider);
        stack.Children.Add(field);
        var win=new Window { Width=340, Height=130, ShowInTaskbar=false, ShowActivated=false,
            Title="Dome3D WPF check", Content=stack };
        Exception failure=null;
        win.ContentRendered+=(sender,e)=>{
            try {
                Check(slider.Value==1000 && model.Writes==0,"Initial binding changed the profile");
                slider.Value=290;
                Check(model.Number==0 && field.Text=="0","Automatic position");
                slider.Value=300;
                Check(model.Number==300,"Minimum height");
                field.SetCurrentValue(TextBox.TextProperty,"1111,5");
                binding.UpdateSource();
                Check(model.Number==1111.5 && slider.Value==1111.5,"Exact decimal");
                var track=(Track)slider.Template.FindName("PART_Track",slider);
                int before=model.Writes;
                track.Thumb.RaiseEvent(new DragStartedEventArgs(0,0){RoutedEvent=Thumb.DragStartedEvent});
                slider.Value=1200;
                slider.Value=1330;
                Check(field.Text=="1330" && model.Writes==before,"Draft during drag");
                track.Thumb.RaiseEvent(new DragCompletedEventArgs(0,0,false){RoutedEvent=Thumb.DragCompletedEvent});
                Check(model.Number==1330 && model.Writes==before+1,"One write per drag");
                model.Number=0;
                binding.UpdateTarget();
                Check(slider.Value==290 && model.Number==0,"Profile reload");
                field.SetCurrentValue(TextBox.TextProperty,"NaN");
                binding.UpdateSource();
                Check(model.Number==0 && Validation.GetHasError(field),"Invalid edit");
                binding.UpdateTarget();
            } catch (Exception ex) { failure=ex; }
            finally { win.Close(); }
        };
        win.ShowDialog();
        if (failure!=null) throw new Exception("WPF control checks failed",failure);
        Console.WriteLine("Passed editor checks.");
    }
}
