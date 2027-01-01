// Dome3D 0.0.3.7 - native WPF meshes, no additional model import.
// The active profile supplies the radius. The slit uses a horizontal lower edge.
using System;
using System.Windows;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    internal readonly record struct DomeAppearance(
        double WallHeight, double SlitWidth, double SlitBeyondZenith,
        double WallOpacity, double DomeOpacity, double ShutterOpacity,
        bool CardinalLetters, bool AzimuthTicks, bool SouthernHemisphere, Color ObservatoryColor,
        string WallFontFamily, double WallLetterHeight, double SlitBottom = 0);

    internal sealed class DomeScene : EnclosureScene {
        private readonly double _equatorZ;
        private readonly AxisAngleRotation3D _rotation;
        private readonly Model3DGroup _backDome;
        private readonly Model3DGroup _frontDome;
        private readonly GeometryModel3D _shutterBack;
        private readonly GeometryModel3D _shutterFront;
        private readonly GeometryModel3D _halfShutterBack;
        private readonly GeometryModel3D _halfShutterFront;
        private readonly Material _uncertainTint;
        private readonly Material _closingTint;

        internal double Radius { get; }
        internal override double FloorRadius => Radius;

        // Rise at which the slit corners reach the top of the sphere or
        // an early end stop. Keep the two boundaries apart even at the sides.
        internal static double MaxSlitBottom(double radius, double width, double beyondZenith) {
            double run = Math.Sqrt(Math.Max(0, radius*radius - width*width/4));
            if (beyondZenith < 0) run *= Math.Cos(beyondZenith*Math.PI/180);
            return Math.Max(0, Math.Floor(run - 1e-6));
        }

        // At fixed x the great-circle parameter v runs on a circle of
        // radius R*cos(u). A constant v would make the sill sag at both sides.
        private double StartAt(double radius, double across) =>
            Appearance.SlitBottom == 0 ? 0 :
            Math.Asin(Math.Clamp(Appearance.SlitBottom/(radius*Math.Cos(across)),0,1));

        internal DomeScene(double radius, DomeAppearance appearance) : base(appearance) {
            if (!double.IsFinite(radius) || radius <= 0) {
                throw new ArgumentOutOfRangeException(nameof(radius));
            }
            _equatorZ = appearance.WallHeight;
            if (appearance.SlitWidth <= 0 || appearance.SlitWidth >= 2.0*radius)
                throw new ArgumentOutOfRangeException(nameof(appearance.SlitWidth));
            if (!double.IsFinite(appearance.SlitBottom) || appearance.SlitBottom < 0 ||
                appearance.SlitBottom > MaxSlitBottom(radius,appearance.SlitWidth,appearance.SlitBeyondZenith))
                throw new ArgumentOutOfRangeException(nameof(appearance.SlitBottom));
            Radius = radius;

            // Render a convex transparent enclosure in two passes: all inner/
            // back-facing surfaces before any outer/front-facing surfaces.
            // WPF uses a depth buffer even for translucent surfaces. Rendering
            // separate, two-sided patches can otherwise erase the rear patch
            // behind the slit according to the order in which they are drawn.
            var colour = appearance.ObservatoryColor;
            var wall = Tint(appearance.WallOpacity, colour.R, colour.G, colour.B);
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
            var shell = Tint(appearance.DomeOpacity, colour.R, colour.G, colour.B);
            var edge = MaterialFor(220, 151, 210, 232);

            // Divide the original forward rows between the sill and the opening.
            // At zero rise the sampling and geometry are the original ones.
            int lower = appearance.SlitBottom==0 ? 0 :
                Math.Clamp((int)Math.Round(64*StartAt(radius,a)/b),1,60);
            int open = 64-lower;
            var shellMesh = ShellSurface(radius,a,b,lower);

            double rail = 0.012, rr = radius + 3.0;
            double foot = StartAt(rr,a);
            var rails = new List<MeshGeometry3D> {
                Surface(rr,-a-rail,-a,_=>foot,_=>b,2,open),
                Surface(rr,a,a+rail,_=>foot,_=>b,2,open),
                Surface(rr,-a,a,_=>b,_=>b+rail,16,2)
            };
            if (lower>0) {
                // The trim lies *below* the clear aperture and rotates with the shell.
                rails.Add(Surface(rr,-a,a,u=>Math.Max(0,StartAt(rr,u)-rail),
                    u=>StartAt(rr,u),16,1));
            }
            // Far rails (slightly larger radius) before the inside shell.
            foreach (var mesh in rails)
                _backDome.Children.Add(BackGeometry(mesh,edge));
            _backDome.Children.Add(BackGeometry(shellMesh,shell));
            _frontDome.Children.Add(FrontGeometry(shellMesh,shell));
            foreach (var mesh in rails)
                _frontDome.Children.Add(FrontGeometry(mesh,edge));

            var closed = Tint(appearance.ShutterOpacity, 112, 145, 174);
            _uncertainTint = Tint(appearance.ShutterOpacity, 229, 164, 77);
            _closingTint = Tint(appearance.ShutterOpacity, 55, 190, 85);
            // Both sides of the SAME panel, limited to the actual opening.
            double panelRadius=radius+1.0;
            var closedMesh=Surface(panelRadius,-a,a,u=>StartAt(panelRadius,u),_=>b,16,open);
            var halfMesh=Surface(panelRadius,-a,a,u=>(StartAt(panelRadius,u)+b)/2,_=>b,16,(open+1)/2);
            _shutterBack = BackGeometry(closedMesh,closed);
            _shutterFront = FrontGeometry(closedMesh,closed);
            _halfShutterBack = BackGeometry(halfMesh,null);
            _halfShutterFront = FrontGeometry(halfMesh,null);

            // The wall marks are paint on the *outside* of the cylinder.
            // Draw the far paint BEFORE the far wall; otherwise the depth
            // buffer (even on translucent walls) rejects the paint behind it.
            // Draw near paint AFTER the near wall. Keep the existing dome
            // and shutter render order between the two wall passes.
            var backMarks = new Model3DGroup();
            var frontMarks = new Model3DGroup();
            AddWallMarks(appearance.CardinalLetters,appearance.AzimuthTicks,backMarks,frontMarks);
            if (backMarks.Children.Count > 0) Source.Children.Add(backMarks);
            Source.Children.Add(BackGeometry(rimMesh,rim));
            if (appearance.WallOpacity > 0) Source.Children.Add(BackGeometry(wallMesh,wall));
            Source.Children.Add(_backDome);
            if (appearance.WallOpacity > 0) Source.Children.Add(FrontGeometry(wallMesh,wall));
            Source.Children.Add(_frontDome);
            Source.Children.Add(FrontGeometry(rimMesh,rim));
            if (frontMarks.Children.Count > 0) Source.Children.Add(frontMarks);
        }

        internal override void Update(double azimuth, string shutter) {
            double angle = -(azimuth % 360.0) + (Appearance.SouthernHemisphere ? 180.0 : 0.0);
            if (_rotation.Angle != angle) {
                _rotation.Angle = angle;
            }
            ApplyShutter(shutter);
        }

        internal override (string,double) State => (Shutter, _rotation.Angle);

        // Exact counterpart of ShellSurface: wall cylinder, sphere and slit.
        internal override Obstacle Meet(Point3D p, Vector3D d) {
            double Next(double a, double b, double c, bool far) {
                double root = b*b - a*c;
                if (a < 1e-15 || root < 0) return double.NaN;
                double t = (-b + (far ? 1 : -1)*Math.Sqrt(root))/a;
                return t > 0 ? t : double.NaN;
            }
            double z = p.Z - _equatorZ;
            double flat = d.X*d.X + d.Y*d.Y, side = p.X*d.X + p.Y*d.Y, out2 = p.X*p.X + p.Y*p.Y - Radius*Radius;
            foreach (bool far in new[] { false, true }) {
                double t = Next(flat, side, out2, far);
                if (t > 0 && z + t*d.Z <= 0) return Obstacle.Wall;
                t = Next(flat + d.Z*d.Z, side + z*d.Z, out2 + z*z, far);
                if (!(t > 0) || z + t*d.Z < 0) continue;
                double angle = _rotation.Angle*Math.PI/180, cos = Math.Cos(angle), sin = Math.Sin(angle);
                double x = p.X + t*d.X, y = p.Y + t*d.Y;
                // Use physical distances for the width and front sill. Behind
                // the zenith the rear stop alone determines the end of the opening.
                double transverse=x*cos + y*sin, forward=x*sin - y*cos, rise=z+t*d.Z;
                if (Math.Abs(transverse)>=Appearance.SlitWidth/2 ||
                    (forward>=0 && rise<Appearance.SlitBottom)) return Obstacle.Cover;
                double along=Math.Atan2(rise,forward);
                double end=(90+Appearance.SlitBeyondZenith)*Math.PI/180;
                if (along>=end) return Obstacle.Cover;
                if (Shutter=="ShutterClosed") return Obstacle.Shutter;
                if (Symbolic) {
                    double across=Math.Asin(Math.Clamp(transverse/Radius,-1,1));
                    if (along>=(StartAt(Radius,across)+end)/2) return Obstacle.Shutter;
                }
            }
            return d.Z < 0 ? Obstacle.Wall : Obstacle.None;
        }

        protected override void ShowShutter(string shutter) {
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
                default: // Moving. The base class paints unknown states and errors red.
                    PaintMoving(shutter == "ShutterClosing" ? _closingTint : _uncertainTint);
                    _backDome.Children.Add(_halfShutterBack);
                    _frontDome.Children.Add(_halfShutterFront);
                    return;
            }
        }

        protected override void PaintMoving(Material paint) {
            _halfShutterFront.Material = paint;
            _halfShutterBack.BackMaterial = paint;
        }

        internal override IEnumerable<Point3D> Outline() {
            for (int i=0;i<48;i++) {
                double a=i*Math.PI/24;
                double dx=Math.Cos(a)*Radius,dy=Math.Sin(a)*Radius;
                yield return new Point3D(dx,dy,0);
                for (int j=0;j<=12;j++) {
                    double t=j*Math.PI/24;
                    yield return new Point3D(dx*Math.Cos(t),dy*Math.Cos(t),_equatorZ+Radius*Math.Sin(t));
                }
            }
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
        // Contiguous hemisphere. Match side and centre samples at the
        // two lower corners. The rear edge always stays at the same angle.
        private MeshGeometry3D ShellSurface(double radius,double halfWidth,double end,int lower) {
            double[] u=AxisSamples(new[] {-Math.PI/2.0,-halfWidth,halfWidth,Math.PI/2.0},
                                   new[] {32,16,32});
            const int stride=64+40+1;
            var mesh=new MeshGeometry3D();
            foreach(double across in u) {
                double start=StartAt(radius,Math.Min(halfWidth,Math.Abs(across)));
                for(int j=0;j<stride;j++) {
                    double along = j<lower ? start*j/lower :
                        j<64 ? start+(end-start)*(j-lower)/(64-lower) :
                        end+(Math.PI-end)*(j-64)/40;
                    var n=new Vector3D(Math.Sin(across),-Math.Cos(across)*Math.Cos(along),Math.Cos(across)*Math.Sin(along));
                    mesh.Positions.Add(new Point3D(radius*n.X,radius*n.Y,_equatorZ+radius*n.Z));
                    mesh.Normals.Add(n);
                }
            }
            for(int i=0;i<u.Length-1;i++) {
                double midpointU=(u[i]+u[i+1])/2.0;
                for(int j=0;j<stride-1;j++) {
                    if(Math.Abs(midpointU)<halfWidth && j>=lower && j<64) continue;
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

        // u is latitude across a pair of planes parallel to the slit:
        // x = R*sin(u). v travels from front horizon across zenith to rear horizon.
        // At azimuth 0 the open slit faces negative Y. Cutouts are exact patches.
        private MeshGeometry3D Surface(double radius, double u0, double u1,
                Func<double,double> begin, Func<double,double> finish, int nu, int nv) {
            var mesh = new MeshGeometry3D();
            for (int i = 0; i <= nu; i++) {
                double u = u0 + (u1-u0)*i/nu;
                double v0=begin(u), v1=finish(u);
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
    }
}