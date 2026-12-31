// Rectangular observatory with a roll-off roof. Visual aid, not a clearance model.
// In the local frame the roof rolls towards -Y. The whole building is turned
// to the roll azimuth. The centre of the floor plan is the scene origin.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Helpers;

namespace NINA.Dome3D.Classes {
    internal readonly record struct RoofSettings(
        // Outside of the walls: along and across the roll direction.
        double Length, double Width, double Wall,
        RoofType Form, double Pitch,
        // Vertical part that moves with the roof, from the wall top to the eaves.
        double Side, double Overhang, double Thickness,
        // Ridge or slope across the roll direction, and high side exchanged.
        bool Turned, bool Reversed,
        double Azimuth, double Travel,
        // Track with outriggers. A length of 0 follows the maximum opening.
        bool Track, double TrackLength, int Posts, double Beam,
        Color Paint,
        // Pier centre from the centre of the floor plan: in the roll direction
        // and to the right of it, seen from above.
        double PierAlong=0, double PierAcross=0) {
        // Use the rendered foot centre, including the profile and roof offsets.
        // This is a point check only. It cannot establish mechanical clearance.
        internal bool ContainsPierCentre(Vector3D pivot,RigSettings rig,bool south) {
            double a=(-Azimuth+(south ? 180 : 0))*Math.PI/180;
            double y=pivot.Y+EquipmentScene.PierFootY(rig);
            double across=pivot.X*Math.Cos(a)+y*Math.Sin(a);
            double along=y*Math.Cos(a)-pivot.X*Math.Sin(a);
            const double tolerance=1e-7; // mm, avoid classifying a rotated boundary as inside
            return Math.Abs(across)<Width/2-tolerance && Math.Abs(along)<Length/2-tolerance;
        }
        // The same shift in the scene, where the building is turned to the azimuth.
        internal Vector3D PierShift(bool south) {
            double a=(-Azimuth+(south ? 180 : 0))*Math.PI/180;
            return new Vector3D(PierAlong*Math.Sin(a)-PierAcross*Math.Cos(a),-PierAlong*Math.Cos(a)-PierAcross*Math.Sin(a),0);
        }
        internal double Slope => Form==RoofType.Flat ? 0 : Math.Tan(Pitch*Math.PI/180);
        internal double Outrigger => TrackLength>0 ? TrackLength : Travel;
        // The rear overhang still covers the interior at the start of the travel.
        internal double ClearOpening => Math.Clamp(Travel-Overhang,0,Length);
        internal double ClearPercent => 100*ClearOpening/Length;
        internal double Reach => Math.Sqrt((Length*Length+Width*Width)/4+Wall*Wall);
    }

    internal sealed class RoofScene : EnclosureScene {
        private readonly double w,l,h;
        private readonly RotateTransform3D turn;
        private readonly TranslateTransform3D travel=new TranslateTransform3D();
        private readonly Model3DGroup walls=new Model3DGroup(), roof=new Model3DGroup();
        private readonly Model3DGroup sides=new Model3DGroup(), cover=new Model3DGroup();
        private readonly Material paint,openingPaint,closingPaint;
        private (bool,bool)? order;
        private readonly double[] wallFaces,roofFaces;

        internal RoofSettings Settings { get; }
        internal override double FloorRadius => Math.Min(w,l);
        internal double Position => -travel.OffsetY;

        internal RoofScene(RoofSettings settings,DomeAppearance appearance) : base(appearance) {
            Settings=settings;
            if (!(settings.Length>0 && settings.Width>0 && settings.Wall>0 && settings.Slope>=0 && settings.Travel>=0))
                throw new ArgumentOutOfRangeException(nameof(settings));
            w=settings.Width/2; l=settings.Length/2; h=settings.Wall;
            turn=new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0,0,1),
                -settings.Azimuth+(appearance.SouthernHemisphere ? 180 : 0)));
            Source.Transform=turn;

            BuildWalls();
            BuildRoof();
            paint=Tint(appearance.DomeOpacity,settings.Paint.R,settings.Paint.G,settings.Paint.B);
            openingPaint=Tint(appearance.ShutterOpacity,229,164,77);
            closingPaint=Tint(appearance.ShutterOpacity,55,190,85);
            roof.Transform=travel;
            wallFaces=Faces(WallBand(0,0,h));
            roofFaces=sides.Children.Concat(cover.Children).Cast<GeometryModel3D>()
                .Select(m=>(MeshGeometry3D)m.Geometry).Distinct().SelectMany(Faces).ToArray();

            // The opaque track comes first, so it shows through all surfaces.
            if (settings.Track) Source.Children.Add(FrontGeometry(TrackMesh(),MaterialFor(255,142,150,158)));
            ViewFrom(new Point3D(0,0,double.MaxValue));
        }

        internal override void Update(double azimuth,string shutter) => ApplyShutter(shutter);

        protected override void ShowShutter(string shutter) {
            travel.OffsetY=-(shutter switch {
                "ShutterOpen" => Settings.Travel,
                "ShutterClosed" => 0,
                _ => Settings.Travel/2 // symbolic, as with the dome shutter
            });
            PaintMoving(shutter switch {
                "ShutterOpening" => openingPaint,
                "ShutterClosing" => closingPaint,
                _ => paint
            });
        }

        protected override void PaintMoving(Material paint) {
            GeometryModel3D Part(Model3DGroup layer,int i) => (GeometryModel3D)layer.Children[i];
            Part(sides,0).BackMaterial=paint;
            Part(sides,1).Material=paint;
            Part(cover,0).BackMaterial=paint;
            Part(cover,1).Material=paint;
            Part(cover,2).BackMaterial=paint;
            Part(cover,3).Material=paint;
        }

        // Translucent surfaces also write depth. The wall top separates the
        // building from the moving roof, so draw the part beyond it first.
        protected override bool Arrange(Point3D camera) {
            var next=(camera.Z>=h,camera.Z>=h+Settings.Side);
            if (order==next) return false;
            order=next;
            roof.Children.Clear();
            roof.Children.Add(next.Item2 ? sides : cover);
            roof.Children.Add(next.Item2 ? cover : sides);
            Source.Children.Remove(walls);
            Source.Children.Remove(roof);
            Source.Children.Add(next.Item1 ? walls : roof);
            Source.Children.Add(next.Item1 ? roof : walls);
            return true;
        }

        // Corner and two edges of every triangle, without WPF objects.
        private static double[] Faces(MeshGeometry3D mesh) {
            var list=new List<double>();
            for (int i=0;i<mesh.TriangleIndices.Count;i+=3) {
                var a=mesh.Positions[mesh.TriangleIndices[i]];
                var u=mesh.Positions[mesh.TriangleIndices[i+1]]-a;
                var v=mesh.Positions[mesh.TriangleIndices[i+2]]-a;
                list.AddRange(new[]{a.X,a.Y,a.Z,u.X,u.Y,u.Z,v.X,v.Y,v.Z});
            }
            return list.ToArray();
        }

        private static double Nearest(double[] f,double px,double py,double pz,double dx,double dy,double dz) {
            double best=double.PositiveInfinity;
            for (int i=0;i<f.Length;i+=9) {
                double nx=dy*f[i+8]-dz*f[i+7], ny=dz*f[i+6]-dx*f[i+8], nz=dx*f[i+7]-dy*f[i+6];
                double det=f[i+3]*nx+f[i+4]*ny+f[i+5]*nz;
                if (Math.Abs(det)<1e-9) continue;
                double x=px-f[i], y=py-f[i+1], z=pz-f[i+2];
                double u=(x*nx+y*ny+z*nz)/det;
                if (u<0 || u>1) continue;
                double qx=y*f[i+5]-z*f[i+4], qy=z*f[i+3]-x*f[i+5], qz=x*f[i+4]-y*f[i+3];
                double v=(dx*qx+dy*qy+dz*qz)/det;
                if (v<0 || u+v>1) continue;
                double t=(f[i+6]*qx+f[i+7]*qy+f[i+8]*qz)/det;
                if (t>0 && t<best) best=t;
            }
            return best;
        }

        internal override (string,double) State => (Shutter,travel.OffsetY);

        internal override Obstacle Meet(Point3D p,Vector3D d) {
            double a=(-Settings.Azimuth+(Appearance.SouthernHemisphere ? 180 : 0))*Math.PI/180;
            double cos=Math.Cos(a), sin=Math.Sin(a);
            double x=p.X*cos+p.Y*sin, y=p.Y*cos-p.X*sin, dx=d.X*cos+d.Y*sin, dy=d.Y*cos-d.X*sin;
            double wall=Nearest(wallFaces,x,y,p.Z,dx,dy,d.Z);
            double cover=Nearest(roofFaces,x,y-travel.OffsetY,p.Z,dx,dy,d.Z);
            if (double.IsInfinity(wall) && double.IsInfinity(cover)) return d.Z<0 ? Obstacle.Wall : Obstacle.None;
            return wall<=cover ? Obstacle.Wall : Obstacle.Cover;
        }

        internal override IEnumerable<Point3D> Outline() {
            var points=new List<Point3D>();
            foreach (var p in cover.Children.Cast<GeometryModel3D>().SelectMany(m=>((MeshGeometry3D)m.Geometry).Positions)) {
                points.Add(p);
                points.Add(new Point3D(p.X,p.Y-Settings.Travel,p.Z));
            }
            double front=-l-(Settings.Track ? Settings.Outrigger : 0);
            foreach (double x in new[]{-w,w})
                foreach (double y in new[]{front,l})
                    foreach (double z in new[]{0,h}) points.Add(new Point3D(x,y,z));
            return points.Select(p=>turn.Transform(p));
        }

        private static void Quad(MeshGeometry3D mesh,Point3D a,Point3D b,Point3D c,Point3D d) {
            var n=Vector3D.CrossProduct(b-a,c-a);
            if (n.LengthSquared<1e-12) n=Vector3D.CrossProduct(c-a,d-a);
            if (n.LengthSquared<1e-12) return;
            n.Normalize();
            int i=mesh.Positions.Count;
            foreach (var p in new[]{a,b,c,d}) { mesh.Positions.Add(p); mesh.Normals.Add(n); }
            if (Vector3D.CrossProduct(b-a,c-a).LengthSquared>1e-12) Triangle(mesh,i,i+1,i+2);
            if (Vector3D.CrossProduct(c-a,d-a).LengthSquared>1e-12) Triangle(mesh,i,i+2,i+3);
        }

        private static void Box(MeshGeometry3D mesh,double x0,double x1,double y0,double y1,double z0,double z1) {
            Point3D P(int i) => new Point3D((i&1)==0 ? x0 : x1,(i&2)==0 ? y0 : y1,(i&4)==0 ? z0 : z1);
            foreach (var f in new[]{(0,2,3,1),(4,5,7,6),(0,1,5,4),(2,6,7,3),(0,4,6,2),(1,3,7,5)})
                Quad(mesh,P(f.Item1),P(f.Item2),P(f.Item3),P(f.Item4));
        }

        private MeshGeometry3D WallBand(double grow,double bottom,double top) {
            var mesh=new MeshGeometry3D();
            double x=w+grow,y=l+grow;
            var c=new[]{new Point(-x,-y),new Point(x,-y),new Point(x,y),new Point(-x,y)};
            for (int i=0;i<4;i++) {
                var a=c[i]; var b=c[(i+1)%4];
                Quad(mesh,new Point3D(a.X,a.Y,bottom),new Point3D(b.X,b.Y,bottom),
                    new Point3D(b.X,b.Y,top),new Point3D(a.X,a.Y,top));
            }
            return mesh;
        }

        private void BuildWalls() {
            var colour=Appearance.ObservatoryColor;
            var wall=Tint(Appearance.WallOpacity,colour.R,colour.G,colour.B);
            var rim=MaterialFor(150,152,197,216);
            var wallMesh=WallBand(0,0,h);
            var rimMesh=WallBand(2,h-Math.Min(9,h/2),h);
            var back=new Model3DGroup();
            var front=new Model3DGroup();
            AddWallMarks(back,front);
            if (back.Children.Count>0) walls.Children.Add(back);
            walls.Children.Add(BackGeometry(rimMesh,rim));
            if (Appearance.WallOpacity>0) {
                walls.Children.Add(BackGeometry(wallMesh,wall));
                walls.Children.Add(FrontGeometry(wallMesh,wall));
            }
            walls.Children.Add(FrontGeometry(rimMesh,rim));
            if (front.Children.Count>0) walls.Children.Add(front);
        }

        // One cross section, extruded along the ridge. s runs across it.
        private void BuildRoof() {
            var s=Settings;
            double span=s.Turned ? l : w, half=s.Turned ? w : l, o=s.Overhang;
            double slope=s.Slope, thick=s.Thickness/Math.Cos(Math.Atan(slope));
            double flip=s.Reversed ? -1 : 1;
            double Under(double q) => h+s.Side+slope*(s.Form==RoofType.Gable ? span-Math.Abs(q) : span+flip*q);
            // (q,along,z) stays right-handed in both orientations.
            Point3D P(double q,double along,double z) => s.Turned ? new Point3D(-along,q,z) : new Point3D(q,along,z);
            double[] Steps(double end) => s.Form==RoofType.Gable ? new[]{-end,0,end} : new[]{-end,end};

            var shell=new MeshGeometry3D();
            var under=new MeshGeometry3D();
            var q=Steps(span+o);
            double e=half+o;
            for (int i=0;i+1<q.Length;i++) {
                double a=q[i],b=q[i+1],ua=Under(a),ub=Under(b);
                Quad(shell,P(a,-e,ua+thick),P(b,-e,ub+thick),P(b,e,ub+thick),P(a,e,ua+thick));
                Quad(under,P(a,e,ua),P(b,e,ub),P(b,-e,ub),P(a,-e,ua));
                Quad(shell,P(a,-e,ua),P(b,-e,ub),P(b,-e,ub+thick),P(a,-e,ua+thick));
                Quad(shell,P(b,e,ub),P(a,e,ua),P(a,e,ua+thick),P(b,e,ub+thick));
            }
            double lo=Under(-span-o),hi=Under(span+o);
            Quad(shell,P(-span-o,e,lo),P(-span-o,-e,lo),P(-span-o,-e,lo+thick),P(-span-o,e,lo+thick));
            Quad(shell,P(span+o,-e,hi),P(span+o,e,hi),P(span+o,e,hi+thick),P(span+o,-e,hi+thick));

            var skirt=new MeshGeometry3D();
            q=Steps(span);
            for (int i=0;i+1<q.Length;i++) {
                double a=q[i],b=q[i+1];
                Quad(skirt,P(a,-half,h),P(b,-half,h),P(b,-half,Under(b)),P(a,-half,Under(a)));
                Quad(skirt,P(b,half,h),P(a,half,h),P(a,half,Under(a)),P(b,half,Under(b)));
            }
            Quad(skirt,P(-span,half,h),P(-span,-half,h),P(-span,-half,Under(-span)),P(-span,half,Under(-span)));
            Quad(skirt,P(span,-half,h),P(span,half,h),P(span,half,Under(span)),P(span,-half,Under(span)));

            // Far surfaces first, then near ones. See PaintMoving.
            sides.Children.Add(BackGeometry(skirt,null));
            sides.Children.Add(FrontGeometry(skirt,null));
            cover.Children.Add(BackGeometry(shell,null));
            cover.Children.Add(FrontGeometry(under,null));
            cover.Children.Add(BackGeometry(under,null));
            cover.Children.Add(FrontGeometry(shell,null));
        }

        // Rails on both walls continue over the outriggers, which rest on
        // pairs of posts. The last pair stands at the end with a cross beam.
        private MeshGeometry3D TrackMesh() {
            var mesh=new MeshGeometry3D();
            double b=Math.Min(Settings.Beam,Math.Min(h,w)), length=Settings.Outrigger;
            double rail=Math.Min(b,40), end=-l-length;
            foreach (double side in new[]{-1.0,1}) {
                // Beams and rails stay inside the outer wall faces.
                double x0=side<0 ? -w : w-b, x1=x0+b;
                double r0=(x0+x1-rail)/2;
                Box(mesh,r0,r0+rail,-l+1,l-1,h-rail,h-1);
                if (length<=0) continue;
                Box(mesh,x0,x1,end,-l-1,h-b,h-1);
                for (int i=1;i<=Settings.Posts;i++) {
                    double y=-l-length*i/Settings.Posts;
                    Box(mesh,x0,x1,y,Math.Min(y+b,-l-1),0,h-b);
                }
            }
            if (length>0) Box(mesh,-w+b,w-b,end,Math.Min(end+b,-l-1),h-b,h-1);
            return mesh;
        }

        // Azimuth marks as on the round wall. Every direction from the centre
        // is painted where it meets the outside of the rectangular wall.
        private void AddWallMarks(Model3DGroup backMarks,Model3DGroup frontMarks) {
            byte alpha=Alpha(92*Math.Sqrt(Math.Clamp(Appearance.WallOpacity,0,100)/100));
            if (alpha==0 || (!Appearance.CardinalLetters && !Appearance.AzimuthTicks)) return;
            double unit=FloorRadius;
            (Point3D Hit,Vector3D Right,double Space) Meet(double degrees) {
                double a=(degrees-Settings.Azimuth)*Math.PI/180;
                double x=-Math.Sin(a),y=-Math.Cos(a);
                bool end=Math.Abs(y)*w>=Math.Abs(x)*l;
                double t=end ? l/Math.Abs(y) : w/Math.Abs(x);
                var n=end ? new Vector3D(0,Math.Sign(y),0) : new Vector3D(Math.Sign(x),0,0);
                return (new Point3D(x*t+1.5*n.X,y*t+1.5*n.Y,0),new Vector3D(-n.Y,n.X,0),end ? w : l);
            }
            Point3D At(Point3D p,Vector3D right,double x,double z) => new Point3D(p.X+right.X*x,p.Y+right.Y*x,z);
            // Keep paint next to a corner on its own wall.
            Point3D Inside(Point3D p,Vector3D right,double space,double half) {
                double x=p.X*right.X+p.Y*right.Y, limit=Math.Max(0,space-half);
                return At(p,right,Math.Clamp(x,-limit,limit)-x,0);
            }
            if (Appearance.AzimuthTicks) {
                var marks=new MeshGeometry3D();
                double tip=h-Math.Min(h*.025,unit*.02), size=Math.Min(h*.15,unit*.13);
                for (int degree=0;degree<360;degree+=15) {
                    double tall=size*(degree%90==0 ? 1 : degree%45==0 ? .68 : .38);
                    double half=Math.Min(h*.012,unit*.009)*(degree%90==0 ? 1 : degree%45==0 ? .82 : .62)/2;
                    var (hit,right,space)=Meet(degree);
                    hit=Inside(hit,right,space,half);
                    Quad(marks,At(hit,right,-half,tip-tall),At(hit,right,half,tip-tall),
                        At(hit,right,half,tip),At(hit,right,-half,tip));
                }
                var ink=EmissiveMaterialFor(alpha,213,230,238);
                backMarks.Children.Add(BackGeometry(marks,ink));
                frontMarks.Children.Add(FrontGeometry(marks,ink));
            }
            if (!Appearance.CardinalLetters) return;
            var glyphs="NESW".Select(c=>DomeWallTypography.MakeGlyph(c,Appearance.WallFontFamily,alpha)).ToArray();
            if (glyphs.All(g=>g==null)) return;
            double top=h-Math.Min(h*.27,unit*.25);
            double letter=Math.Min(Appearance.WallLetterHeight,Math.Max(0,top-Math.Min(h*.06,unit*.05)));
            // Two letters fit next to each other if the building is turned by 45 degrees.
            letter=Math.Min(letter,unit*.9/glyphs.Where(g=>g!=null).Max(g=>g.TextureWidth));
            if (!double.IsFinite(letter) || letter<=0) return;
            for (int i=0;i<4;i++) {
                var g=glyphs[i];
                if (g==null) continue;
                double half=g.TextureWidth*letter/2, z1=top+g.Padding*letter, z0=z1-g.TextureHeight*letter;
                var (hit,right,space)=Meet(90*i);
                hit=Inside(hit,right,space,half);
                var patch=new MeshGeometry3D();
                Quad(patch,At(hit,right,-half,z0),At(hit,right,half,z0),At(hit,right,half,z1),At(hit,right,-half,z1));
                foreach (var uv in new[]{new Point(0,1),new Point(1,1),new Point(1,0),new Point(0,0)})
                    patch.TextureCoordinates.Add(uv);
                backMarks.Children.Add(BackGeometry(patch,g.Material));
                frontMarks.Children.Add(FrontGeometry(patch,g.Material));
            }
        }
    }
}
