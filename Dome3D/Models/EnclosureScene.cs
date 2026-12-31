// Common part of the dome and the roll-off roof: shutter state, warning
// blink and one-sided translucent surfaces. No equipment commands.
using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace NINA.Dome3D.Classes {
    internal abstract class EnclosureScene {
        private readonly Material _warningOn = EmissiveMaterialFor(230, 255, 25, 30);
        private readonly Material _warningOff = EmissiveMaterialFor(85, 180, 0, 0);
        private readonly DispatcherTimer _blinkTimer;
        private bool _blinkOn;
        private string _lastShutter;

        internal DomeAppearance Appearance { get; }
        internal Model3DGroup Model { get; } = new Model3DGroup();
        // Largest circle on the floor inside the walls, for the compass rose.
        internal abstract double FloorRadius { get; }
        // Points enclosing every state, so the view does not jump on opening.
        internal abstract IEnumerable<Point3D> Outline();
        internal abstract void Update(double azimuth, string shutter);
        internal virtual void ViewFrom(Point3D camera) { }

        protected EnclosureScene(DomeAppearance appearance) {
            Appearance = appearance;
            _blinkTimer = new DispatcherTimer(DispatcherPriority.Render) {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _blinkTimer.Tick += BlinkTick;
        }

        protected abstract void ShowShutter(string shutter);
        protected abstract void PaintMoving(Material material);

        protected void ApplyShutter(string shutter) {
            bool warning = shutter != "ShutterOpen" && shutter != "ShutterClosed" &&
                shutter != "ShutterOpening" && shutter != "ShutterClosing";
            if (_lastShutter != shutter) {
                _lastShutter = shutter;
                StopBlink();
                ShowShutter(shutter);
                if (warning) {
                    _blinkOn = true;
                    PaintMoving(_warningOn);
                }
            }
            if (warning && !_blinkTimer.IsEnabled) _blinkTimer.Start();
        }

        private void BlinkTick(object sender, EventArgs e) {
            _blinkOn = !_blinkOn;
            PaintMoving(_blinkOn ? _warningOn : _warningOff);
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
