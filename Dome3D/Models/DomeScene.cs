// Dome3D 0.0.3.7 - native WPF meshes, no additional model import.
// Preview geometry only: radius from NINA, other dimensions provisional.
using System;
using System.Windows;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace NINA.Dome3D.Classes {
    internal readonly record struct DomeAppearance(
        double WallHeight, double SlitWidth, double SlitBeyondZenith,
        double WallOpacity, double DomeOpacity, double ShutterOpacity,
        bool CardinalLetters, bool AzimuthTicks, bool SouthernHemisphere, Color ObservatoryColor,
        string WallFontFamily, double WallLetterHeight);

    internal sealed class DomeScene {
        private readonly double _equatorZ;
        internal DomeAppearance Appearance { get; }
        private readonly AxisAngleRotation3D _rotation;
        private readonly Model3DGroup _backDome;
        private readonly Model3DGroup _frontDome;
        private readonly GeometryModel3D _shutterBack;
        private readonly GeometryModel3D _shutterFront;
        private readonly GeometryModel3D _halfShutterBack;
        private readonly GeometryModel3D _halfShutterFront;
        private readonly Material _warningOn;
        private readonly Material _warningOff;
        private readonly DispatcherTimer _blinkTimer;
        private bool _blinkOn;
        private readonly Material _closedMaterial;
        private readonly Material _uncertainMaterial;
        private readonly Material _closingMaterial;
        private string _lastShutter;

        internal double Radius { get; }
        internal Model3DGroup Model { get; }

        internal DomeScene(double radius, DomeAppearance appearance) {
            if (!double.IsFinite(radius) || radius <= 0) {
                throw new ArgumentOutOfRangeException(nameof(radius));
            }
            Appearance = appearance;
            _equatorZ = appearance.WallHeight;
            if (appearance.SlitWidth <= 0 || appearance.SlitWidth >= 2.0*radius)
                throw new ArgumentOutOfRangeException(nameof(appearance.SlitWidth));
            Radius = radius;
            Model = new Model3DGroup();

            // Render a convex transparent enclosure in two passes: all inner/
            // back-facing surfaces before any outer/front-facing surfaces.
            // WPF uses a depth buffer even for translucent surfaces. Rendering
            // separate, two-sided patches can otherwise erase the rear patch
            // behind the slit according to the order in which they are drawn.
            var colour = appearance.ObservatoryColor;
            var wall = MaterialFor(Alpha(appearance.WallOpacity), colour.R, colour.G, colour.B);
            var rim = MaterialFor(150, 152, 197, 216);
            var wallMesh = Cylinder(radius, 0, _equatorZ, 96);
            var rimMesh = Cylinder(radius + 2.0, _equatorZ - 9.0, _equatorZ, 96);

            // The two groups share the identical azimuth rotation.
            // Nominal N = -Y and E = -X in the northern compass convention.
            _rotation = new AxisAngleRotation3D(new Vector3D(0, 0, 1), 0);
            var rotationTransform = new RotateTransform3D {
                Rotation = _rotation, CenterX = 0, CenterY = 0, CenterZ = _equatorZ
            };
            _backDome = new Model3DGroup { Transform = rotationTransform };
            _frontDome = new Model3DGroup { Transform = rotationTransform };

            double a = Math.Asin(appearance.SlitWidth / (2.0*radius));
            double b = (90.0 + appearance.SlitBeyondZenith) * Math.PI / 180.0;
            var shell = MaterialFor(Alpha(appearance.DomeOpacity), colour.R, colour.G, colour.B);
            var edge = MaterialFor(220, 151, 210, 232);

            // Shared vertices and identical sampling on both sides of the slit.
            // The rear cap belongs to the SAME closed mesh as the side panels.
            var shellMesh = ShellSurface(radius,a,b);

            double rail = 0.012, rr = radius + 3.0;
            // Keep the side bands tessellated independently; their actual
            // visible extent ends exactly at b, not at the rear horizon.
            var rails = new[] {
                Surface(rr,-a-rail,-a,0,b,2,64),
                Surface(rr,a,a+rail,0,b,2,64),
                Surface(rr,-a,a,b,b+rail,16,2)
            };
            // Far rails (slightly larger radius) before the inside shell.
            foreach (var mesh in rails)
                _backDome.Children.Add(BackGeometry(mesh,edge));
            _backDome.Children.Add(BackGeometry(shellMesh,shell));
            _frontDome.Children.Add(FrontGeometry(shellMesh,shell));
            foreach (var mesh in rails)
                _frontDome.Children.Add(FrontGeometry(mesh,edge));

            _closedMaterial = MaterialFor(Alpha(appearance.ShutterOpacity), 112, 145, 174);
            _uncertainMaterial = MaterialFor(Alpha(appearance.ShutterOpacity), 229, 164, 77);
            _closingMaterial = MaterialFor(Alpha(appearance.ShutterOpacity), 55, 190, 85);
            // Both sides of the SAME panel, limited to the actual opening.
            var closedMesh=Surface(radius+1.0,-a,a,0,b,16,64);
            var halfMesh=Surface(radius+1.0,-a,a,b/2.0,b,16,32);
            _shutterBack = BackGeometry(closedMesh,_closedMaterial);
            _shutterFront = FrontGeometry(closedMesh,_closedMaterial);
            _halfShutterBack = BackGeometry(halfMesh,_uncertainMaterial);
            _halfShutterFront = FrontGeometry(halfMesh,_uncertainMaterial);

            _warningOn = EmissiveMaterialFor(230, 255, 25, 30);
            _warningOff = EmissiveMaterialFor(85, 180, 0, 0);
            _blinkTimer = new DispatcherTimer(DispatcherPriority.Render) {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _blinkTimer.Tick += BlinkTick;

            // The wall marks are paint on the *outside* of the cylinder.
            // Draw the far paint BEFORE the far wall; otherwise the depth
            // buffer (even on translucent walls) rejects the paint behind it.
            // Draw near paint AFTER the near wall. Keep the existing dome
            // and shutter render order between the two wall passes.
            var backMarks = new Model3DGroup();
            var frontMarks = new Model3DGroup();
            AddWallMarks(appearance.CardinalLetters,appearance.AzimuthTicks,backMarks,frontMarks);
            if (backMarks.Children.Count > 0) Model.Children.Add(backMarks);
            Model.Children.Add(BackGeometry(rimMesh,rim));
            if (appearance.WallOpacity > 0) Model.Children.Add(BackGeometry(wallMesh,wall));
            Model.Children.Add(_backDome);
            if (appearance.WallOpacity > 0) Model.Children.Add(FrontGeometry(wallMesh,wall));
            Model.Children.Add(_frontDome);
            Model.Children.Add(FrontGeometry(rimMesh,rim));
            if (frontMarks.Children.Count > 0) Model.Children.Add(frontMarks);
        }

        internal void Update(double azimuth, string shutter) {
            double angle = -(azimuth % 360.0) + (Appearance.SouthernHemisphere ? 180.0 : 0.0);
            if (_rotation.Angle != angle) {
                _rotation.Angle = angle;
            }

            if (_lastShutter == shutter) {
                if (shutter != "ShutterOpen" && shutter != "ShutterClosed" && shutter != "ShutterOpening" && shutter != "ShutterClosing" && !_blinkTimer.IsEnabled) _blinkTimer.Start();
                return;
            }
            _lastShutter = shutter;
            StopBlink();
            _backDome.Children.Remove(_shutterBack);
            _frontDome.Children.Remove(_shutterFront);
            _backDome.Children.Remove(_halfShutterBack);
            _frontDome.Children.Remove(_halfShutterFront);

            switch (shutter) {
                case "ShutterOpen":
                    return;
                case "ShutterClosed":
                    _backDome.Children.Add(_shutterBack);
                    _frontDome.Children.Add(_shutterFront);
                    return;
                case "ShutterOpening":
                case "ShutterClosing":
                    SetHalfMaterial(shutter == "ShutterClosing" ? _closingMaterial : _uncertainMaterial);
                    _backDome.Children.Add(_halfShutterBack);
                    _frontDome.Children.Add(_halfShutterFront);
                    return;
                default: // ShutterError, ShutterNone and unknown enum values
                    _blinkOn = true;
                    SetHalfMaterial(_warningOn);
                    _backDome.Children.Add(_halfShutterBack);
                    _frontDome.Children.Add(_halfShutterFront);
                    _blinkTimer.Start();
                    return;
            }
        }

        private void SetHalfMaterial(Material material) {
            _halfShutterFront.Material = material;
            _halfShutterBack.BackMaterial = material;
        }

        private void BlinkTick(object sender, EventArgs e) {
            _blinkOn = !_blinkOn;
            SetHalfMaterial(_blinkOn ? _warningOn : _warningOff);
        }

        internal void StopBlink() {
            _blinkTimer.Stop();
        }

        private static Material EmissiveMaterialFor(byte alpha, byte r, byte g, byte b) {
            var brush = new SolidColorBrush(Color.FromArgb(alpha,r,g,b));
            brush.Freeze();
            var material = new EmissiveMaterial(brush);
            material.Freeze();
            return material;
        }

        // Fixed wall marks in astronomical azimuth (N=0, E=90, S=180, W=270).
        // Each stroke is tessellated onto the curved cylinder, not a billboard.
        private void AddWallMarks(bool cardinalLetters, bool azimuthTicks,
                                  Model3DGroup backMarks, Model3DGroup frontMarks) {
            // Opacity is the inverse of transparency. At 0% wall opacity
            // (100% transparent) omit the paint geometry altogether.
            // A perceptual square-root ramp keeps paint legible at the
            // typical low dome-wall opacity (14%), yet fades continuously to zero.
            double opacity = Math.Clamp(Appearance.WallOpacity,0.0,100.0)/100.0;
            if (opacity <= 0.0 || (!cardinalLetters && !azimuthTicks)) return;
            double r = Radius + Math.Max(1.5, Radius*0.0007);
            double h = _equatorZ;
            byte alpha = Alpha(92.0*Math.Sqrt(opacity));
            if (alpha == 0) return;
            // Emissive paint keeps both faces readable independently of lighting.
            // The far paint is attenuated again naturally by the translucent walls.
            var material = EmissiveMaterialFor(alpha, 213, 230, 238);
            if (azimuthTicks) {
                var marks = new MeshGeometry3D();
                double tip = h - Math.Min(h*0.025, Radius*0.02);
                double l = Math.Min(h*0.15, Radius*0.13);
                for (int degree=0; degree<360; degree+=15) {
                    double a = degree*Math.PI/180.0 + (Appearance.SouthernHemisphere ? Math.PI : 0.0);
                    double factor = degree%90==0 ? 1.0 : degree%45==0 ? 0.68 : 0.38;
                    double w = Math.Min(h*0.012, Radius*0.009) * (degree%90==0 ? 1.0 : degree%45==0 ? 0.82 : 0.62);
                    WallStroke(marks,r,a,0,tip-l*factor,0,tip,w);
                }
                backMarks.Children.Add(BackGeometry(marks,material));
                frontMarks.Children.Add(FrontGeometry(marks,material));
            }
            if (cardinalLetters) {
                // Each installed font glyph has one anti-aliased texture. Wrap
                // the texture on the cylinder with UV coordinates; unlike a
                // billboard the painted letter follows the wall curvature.
                var glyphs = "NESW".Select(letter =>
                    DomeWallTypography.MakeGlyph(letter,Appearance.WallFontFamily,alpha)).ToArray();
                var usable = glyphs.Where(g => g != null).ToArray();
                if (usable.Length == 0) return;
                double top = h - Math.Min(h*0.27,Radius*0.25);
                double bottomMargin = Math.Min(h*0.06,Radius*0.05);
                // Keep all four letters at the same physical ink height and
                // fit even unusually wide fonts between the cardinal directions.
                double size = Math.Min(Appearance.WallLetterHeight,Math.Max(0,top-bottomMargin));
                size = Math.Min(size,Radius*1.05/usable.Max(g => g.TextureWidth));
                if (!double.IsFinite(size) || size <= 0) return;
                for (int i=0;i<4;i++) {
                    var g = glyphs[i];
                    if (g == null) continue;
                    double azimuth = i*Math.PI/2.0 + (Appearance.SouthernHemisphere ? Math.PI : 0.0);
                    double x0 = -g.InkAspect*size/2-g.Padding*size;
                    double x1 = x0+g.TextureWidth*size;
                    double z1 = top+g.Padding*size;
                    double z0 = z1-g.TextureHeight*size;
                    var patch = WallGlyphPatch(r,azimuth,x0,x1,z0,z1);
                    // The rear texture is naturally mirrored, as paint viewed from inside.
                    backMarks.Children.Add(BackGeometry(patch,g.Material));
                    frontMarks.Children.Add(FrontGeometry(patch,g.Material));
                }
            }
        }

        private static MeshGeometry3D WallGlyphPatch(double radius,double azimuth,
                                                       double x0,double x1,double bottom,double top) {
            var mesh = new MeshGeometry3D();
            // The curve is tessellated independently of the resolution of the
            // glyph bitmap. UV coordinates remain continuous across the entire letter.
            int steps = Math.Max(1,(int)Math.Ceiling((x1-x0)/(radius*0.012)));
            for (int i=0;i<=steps;i++) {
                double u = (double)i/steps;
                double x = x0+(x1-x0)*u;
                WallVertex(mesh,radius,azimuth,x,bottom);
                mesh.TextureCoordinates.Add(new Point(u,1));
                WallVertex(mesh,radius,azimuth,x,top);
                mesh.TextureCoordinates.Add(new Point(u,0));
            }
            for (int i=0;i<steps;i++) {
                int k=2*i;
                Triangle(mesh,k,k+2,k+3);
                Triangle(mesh,k,k+3,k+1);
            }
            return mesh;
        }

        // Local x runs to the right as seen from outside, z is wall height.
        // Parameterization is continuous across 0/360 degrees.
        private static int WallVertex(MeshGeometry3D mesh, double radius, double azimuth, double x, double z) {
            double a=azimuth-x/radius;
            var n=new Vector3D(-Math.Sin(a),-Math.Cos(a),0);
            mesh.Positions.Add(new Point3D(radius*n.X,radius*n.Y,z));
            mesh.Normals.Add(n);
            return mesh.Positions.Count-1;
        }
        private static void WallStroke(MeshGeometry3D mesh,double radius,double a,double x0,double z0,double x1,double z1,double width) {
            double dx=x1-x0,dz=z1-z0,len=Math.Sqrt(dx*dx+dz*dz);
            if (len<1e-8 || width<=0) return;
            double ox=-dz/len*width/2.0,oz=dx/len*width/2.0;
            // Small surface quads keep each segment close to the wall curvature.
            int steps=Math.Max(1,(int)Math.Ceiling(Math.Abs(dx)/(radius*0.012)));
            int start=mesh.Positions.Count;
            for (int i=0;i<=steps;i++) {
                double t=(double)i/steps;
                double x=x0+t*dx,z=z0+t*dz;
                WallVertex(mesh,radius,a,x+ox,z+oz);
                WallVertex(mesh,radius,a,x-ox,z-oz);
            }
            for (int i=0;i<steps;i++) {
                int k=start+2*i;
                // Correct outward-facing winding, also for vertical segments.
                Triangle(mesh,k,k+1,k+3);
                Triangle(mesh,k,k+3,k+2);
            }
            // Flat ends: the ticks are single non-overlapping curved strips.
            // No translucent round caps, which previously produced bright dots.
        }
        private static GeometryModel3D FrontGeometry(MeshGeometry3D mesh,Material mat) {
            if(!mesh.IsFrozen) mesh.Freeze();
            // Outward faces only. Far faces are handled by BackGeometry in
            // the separate transparent render pass.
            return new GeometryModel3D(mesh,mat);
        }

        private static byte Alpha(double percent) => (byte)Math.Round(255.0 * Math.Clamp(percent, 0.0, 100.0) / 100.0);

        private static Material MaterialFor(byte alpha, byte r, byte g, byte b) {
            var brush = new SolidColorBrush(Color.FromArgb(alpha, r, g, b));
            brush.Freeze();
            var material = new DiffuseMaterial(brush);
            material.Freeze();
            return material;
        }

        // Create one contiguous hemisphere with a rectangular cutout in (u,v).
        // Both slit boundaries and the rear edge are shared grid lines. The
        // rear strip is triangulated for every v >= end, regardless of state.
        private MeshGeometry3D ShellSurface(double radius,double halfWidth,double end) {
            double[] u=AxisSamples(new[] {-Math.PI/2.0,-halfWidth,halfWidth,Math.PI/2.0},
                                   new[] {32,16,32});
            double[] v=AxisSamples(new[] {0.0,end,Math.PI},new[] {64,40});
            var mesh=new MeshGeometry3D();
            foreach(double across in u) {
                foreach(double along in v) {
                    var n=new Vector3D(Math.Sin(across),-Math.Cos(across)*Math.Cos(along),Math.Cos(across)*Math.Sin(along));
                    mesh.Positions.Add(new Point3D(radius*n.X,radius*n.Y,_equatorZ+radius*n.Z));
                    mesh.Normals.Add(n);
                }
            }
            int stride=v.Length;
            for(int i=0;i<u.Length-1;i++) {
                double midpointU=(u[i]+u[i+1])/2.0;
                for(int j=0;j<v.Length-1;j++) {
                    double midpointV=(v[j]+v[j+1])/2.0;
                    if(Math.Abs(midpointU)<halfWidth && midpointV<end) continue;
                    int p=i*stride+j;
                    // The extreme u rows collapse to the two sphere poles.
                    // Exclude the zero-area triangle in those rows.
                    if(i<u.Length-2) Triangle(mesh,p,p+stride,p+stride+1);
                    if(i>0) Triangle(mesh,p,p+stride+1,p+1);
                }
            }
            return mesh;
        }

        private static double[] AxisSamples(double[] boundaries,int[] counts) {
            var samples=new System.Collections.Generic.List<double>();
            for(int k=0;k<counts.Length;k++)
                for(int i=0;i<counts[k];i++)
                    samples.Add(boundaries[k]+(boundaries[k+1]-boundaries[k])*i/counts[k]);
            samples.Add(boundaries[boundaries.Length-1]);
            return samples.ToArray();
        }

        // Two separate one-sided models can share the frozen geometry.
        // WPF culls front faces on BackGeometry and back faces on FrontGeometry.
        private static GeometryModel3D BackGeometry(MeshGeometry3D mesh,Material mat) {
            if(!mesh.IsFrozen) mesh.Freeze();
            return new GeometryModel3D { Geometry=mesh, Material=null, BackMaterial=mat };
        }

        // u is latitude across a pair of planes parallel to the slit:
        // x = R*sin(u). v travels from front horizon across zenith to rear horizon.
        // At azimuth 0 the open slit faces negative Y. Cutouts are exact patches.
        private MeshGeometry3D Surface(double radius, double u0, double u1,
                                               double v0, double v1, int nu, int nv) {
            var mesh = new MeshGeometry3D();
            for (int i = 0; i <= nu; i++) {
                double u = u0 + (u1-u0)*i/nu;
                for (int j = 0; j <= nv; j++) {
                    double v = v0 + (v1-v0)*j/nv;
                    var n = new Vector3D(Math.Sin(u), -Math.Cos(u)*Math.Cos(v), Math.Cos(u)*Math.Sin(v));
                    mesh.Positions.Add(new Point3D(radius*n.X, radius*n.Y, _equatorZ + radius*n.Z));
                    mesh.Normals.Add(n);
                }
            }
            int stride = nv + 1;
            for (int i = 0; i < nu; i++) {
                for (int j = 0; j < nv; j++) {
                    int p = i*stride + j;
                    Triangle(mesh, p, p+stride, p+stride+1);
                    Triangle(mesh, p, p+stride+1, p+1);
                }
            }
            return mesh;
        }

        private static MeshGeometry3D Cylinder(double radius, double bottom, double top, int segments) {
            var mesh = new MeshGeometry3D();
            for (int i = 0; i <= segments; i++) {
                double t = 2.0*Math.PI*i/segments;
                var normal = new Vector3D(Math.Cos(t), Math.Sin(t), 0);
                mesh.Positions.Add(new Point3D(radius*normal.X, radius*normal.Y, bottom));
                mesh.Positions.Add(new Point3D(radius*normal.X, radius*normal.Y, top));
                mesh.Normals.Add(normal);
                mesh.Normals.Add(normal);
            }
            for (int i = 0; i < segments; i++) {
                int p = 2*i;
                Triangle(mesh, p, p+2, p+3);
                Triangle(mesh, p, p+3, p+1);
            }
            return mesh;
        }

        private static void Triangle(MeshGeometry3D mesh, int a, int b, int c) {
            mesh.TriangleIndices.Add(a);
            mesh.TriangleIndices.Add(b);
            mesh.TriangleIndices.Add(c);
        }
    }
}