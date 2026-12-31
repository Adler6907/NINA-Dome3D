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
        private readonly List<(GeometryModel3D Model, Func<double,Material> Tint)> _near = new();
        private Func<double,Material> _moving;
        private double _fade;

        internal DomeAppearance Appearance { get; }
        internal Model3DGroup Model { get; } = new Model3DGroup();
        // Largest circle on the floor inside the walls, for the compass rose.
        internal abstract double FloorRadius { get; }
        // Points enclosing every state, so the view does not jump on opening.
        internal abstract IEnumerable<Point3D> Outline();
        internal abstract void Update(double azimuth, string shutter);
        internal virtual void ViewFrom(Point3D camera) { }
        // First obstacle in the drawn state, from a point p in direction d.
        internal abstract Obstacle Meet(Point3D p, Vector3D d);
        // Half open is symbolic. The true position is unknown.
        internal bool Symbolic => _lastShutter != "ShutterOpen" && _lastShutter != "ShutterClosed";
        protected string Shutter => _lastShutter;
        // Changes with everything that moves the enclosure.
        internal abstract (string,double) State { get; }

        protected EnclosureScene(DomeAppearance appearance) {
            Appearance = appearance;
            _blinkTimer = new DispatcherTimer(DispatcherPriority.Render) {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _blinkTimer.Tick += BlinkTick;
        }

        protected abstract void ShowShutter(string shutter);
        // Near is the side facing the viewer, far the side behind the telescope.
        protected abstract void PaintMoving(Material near, Material far);

        // Extra transparency in percent for all surfaces in front of the
        // telescope. The renderer decides which faces are in front, so this
        // follows the camera. Frames and marks keep the outline readable.
        internal double Fade {
            get => _fade;
            set {
                double next = double.IsFinite(value) ? Math.Clamp(value, 0, 100) : 0;
                if (_fade == next) return;
                _fade = next;
                foreach (var (model, tint) in _near) model.Material = tint(NearFactor);
                if (_moving != null) PaintMoving(_moving(NearFactor), _moving(1));
            }
        }
        private double NearFactor => 1 - _fade / 100;

        // Null at zero opacity, otherwise the invisible surface hides others.
        protected static Func<double,Material> Tint(double opacity, byte r, byte g, byte b) => factor => {
            byte alpha = Alpha(opacity * factor);
            return alpha == 0 ? null : MaterialFor(alpha, r, g, b);
        };

        protected GeometryModel3D NearGeometry(MeshGeometry3D mesh, Func<double,Material> tint) {
            var model = FrontGeometry(mesh, tint(NearFactor));
            _near.Add((model, tint));
            return model;
        }

        protected void SetMoving(Func<double,Material> tint) {
            _moving = tint;
            PaintMoving(tint(NearFactor), tint(1));
        }

        protected void ApplyShutter(string shutter) {
            bool warning = shutter != "ShutterOpen" && shutter != "ShutterClosed" &&
                shutter != "ShutterOpening" && shutter != "ShutterClosing";
            if (_lastShutter != shutter) {
                _lastShutter = shutter;
                StopBlink();
                ShowShutter(shutter);
                if (warning) {
                    // A warning is never faded.
                    _moving = null;
                    _blinkOn = true;
                    PaintMoving(_warningOn, _warningOn);
                }
            }
            if (warning && !_blinkTimer.IsEnabled) _blinkTimer.Start();
        }

        private void BlinkTick(object sender, EventArgs e) {
            _blinkOn = !_blinkOn;
            var material = _blinkOn ? _warningOn : _warningOff;
            PaintMoving(material, material);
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
