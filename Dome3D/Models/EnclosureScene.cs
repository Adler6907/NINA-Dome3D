// Common part of the dome and the roll-off roof: shutter state, warning
// blink and one-sided translucent surfaces. No equipment commands.
using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace NINA.Dome3D.Classes {
    // What a light ray meets on its way to the sky.
    internal enum Obstacle { None, Wall, Cover, Shutter }

    internal abstract class EnclosureScene {
        private readonly Material _warningOn = EmissiveMaterialFor(230, 255, 25, 30);
        private readonly Material _warningOff = EmissiveMaterialFor(85, 180, 0, 0);
        private readonly DispatcherTimer _blinkTimer;
        private bool _blinkOn;
        private string _lastShutter;
        private (string,double) _drawn;
        private readonly Cutaway _cutaway = new();
        private Point3D _camera = new Point3D(0, 0, 1e6);
        private double _fade;

        internal DomeAppearance Appearance { get; }
        // Shown in the viewport: the complete enclosure or its cutaway.
        internal Model3DGroup Model { get; } = new Model3DGroup();
        // The complete enclosure. Scenes build and change this one.
        internal Model3DGroup Source { get; } = new Model3DGroup();
        // Largest circle on the floor inside the walls, for the compass rose.
        internal abstract double FloorRadius { get; }
        // Points enclosing every state, so the view does not jump on opening.
        internal abstract IEnumerable<Point3D> Outline();
        internal abstract void Update(double azimuth, string shutter);
        // Adapts the drawing order and the cutaway to the camera.
        internal void ViewFrom(Point3D camera) {
            if (!Model.CheckAccess()) {
                Model.Dispatcher.BeginInvoke(new Action(() => ViewFrom(camera)));
                return;
            }
            _camera = camera;
            Cut(Arrange(camera));
        }
        // True if the order changed.
        protected virtual bool Arrange(Point3D camera) => false;
        // First obstacle in the drawn state, from a point p in direction d.
        internal abstract Obstacle Meet(Point3D p, Vector3D d);
        // Half open is symbolic. The true position is unknown.
        internal bool Symbolic => _lastShutter != "ShutterOpen" && _lastShutter != "ShutterClosed";
        protected string Shutter => _lastShutter;
        // Changes with everything that moves the enclosure.
        internal abstract (string,double) State { get; }

        protected EnclosureScene(DomeAppearance appearance) {
            Appearance = appearance;
            Model.Children.Add(Source);
            _blinkTimer = new DispatcherTimer(DispatcherPriority.Render) {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _blinkTimer.Tick += BlinkTick;
        }

        protected abstract void ShowShutter(string shutter);
        protected abstract void PaintMoving(Material paint);

        // Section through the enclosure in percent. The plane faces the viewer
        // and moves from the nearest point at 0 to the farthest one at 100.
        internal double Fade {
            get => _fade;
            set {
                double next = double.IsFinite(value) ? Math.Clamp(value, 0, 100) : 0;
                if (_fade == next) return;
                _fade = next;
                Cut(true);
            }
        }

        private void Cut(bool changed) =>
            _cutaway.Show(Model, Source, _camera, _fade/100, changed, m => m == _warningOn || m == _warningOff);

        // Null at zero opacity, otherwise the invisible surface hides others.
        protected static Material Tint(double opacity, byte r, byte g, byte b) {
            byte alpha = Alpha(opacity);
            return alpha == 0 ? null : MaterialFor(alpha, r, g, b);
        }

        protected void ApplyShutter(string shutter) {
            bool warning = shutter != "ShutterOpen" && shutter != "ShutterClosed" &&
                shutter != "ShutterOpening" && shutter != "ShutterClosing";
            if (_lastShutter != shutter) {
                _lastShutter = shutter;
                StopBlink();
                ShowShutter(shutter);
                if (warning) {
                    // A warning is never cut away.
                    _blinkOn = true;
                    PaintMoving(_warningOn);
                }
            }
            Cut(_drawn != State);
            _drawn = State;
            if (warning && !_blinkTimer.IsEnabled) _blinkTimer.Start();
        }

        private void BlinkTick(object sender, EventArgs e) {
            _blinkOn = !_blinkOn;
            var material = _blinkOn ? _warningOn : _warningOff;
            PaintMoving(material);
            Cut(true);
        }

        internal void StopBlink() => _blinkTimer.Stop();

        protected static byte Alpha(double percent) => (byte)Math.Round(255.0 * Math.Clamp(percent, 0.0, 100.0) / 100.0);

        protected static Material EmissiveMaterialFor(byte alpha, byte r, byte g, byte b) {
            var brush = new SolidColorBrush(Color.FromArgb(alpha,r,g,b));
            brush.Freeze();
            var material = new EmissiveMaterial(brush);
            material.Freeze();
            return material;
        }

        protected static Material MaterialFor(byte alpha, byte r, byte g, byte b) {
            var brush = new SolidColorBrush(Color.FromArgb(alpha, r, g, b));
            brush.Freeze();
            var material = new DiffuseMaterial(brush);
            material.Freeze();
            return material;
        }

        // Two separate one-sided models can share the frozen geometry.
        // WPF culls front faces on BackGeometry and back faces on FrontGeometry.
        protected static GeometryModel3D FrontGeometry(MeshGeometry3D mesh,Material mat) {
            if(!mesh.IsFrozen) mesh.Freeze();
            return new GeometryModel3D(mesh,mat);
        }

        protected static GeometryModel3D BackGeometry(MeshGeometry3D mesh,Material mat) {
            if(!mesh.IsFrozen) mesh.Freeze();
            return new GeometryModel3D { Geometry=mesh, Material=null, BackMaterial=mat };
        }

        protected static void Triangle(MeshGeometry3D mesh, int a, int b, int c) {
            mesh.TriangleIndices.Add(a);
            mesh.TriangleIndices.Add(b);
            mesh.TriangleIndices.Add(c);
        }
    }
}
