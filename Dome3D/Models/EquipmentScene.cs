// Original visual geometry for Dome3D, GPL-3.0. No equipment commands.
// The local origin is the RA/DEC intersection. In the neutral position the
// front of the telescope faces -Y, and the saddle is towards +Z.
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    // Second telescope on a common plate. The offsets are the signed local X
    // positions of the two optical axes, measured from the DEC axis.
    internal readonly record struct SideTube(
        string Tube, Color Paint, double Length, double Diameter, double Camera,
        double X, double MainX, double Shift, double Train, double TrainAngle=0) {
        // Seen from the cameras with the plate below, +X is on the left. The
        // main telescope is there unless the sides are swapped.
        internal static SideTube Place(string tube, Color paint, double length, double diameter,
                double camera, double mainDistance, double distance, bool swap,
                double shift=0, double train=RigSettings.DefaultTrain, double trainAngle=0) =>
            new(tube,paint,length,diameter,camera,swap ? distance : -distance,swap ? -mainDistance : mainDistance,shift,train,trainAngle);
    }

    // The piggyback position is relative to the main or second telescope.
    // Shift is positive to the front. Angle rotates its saddle around the host.
    internal readonly record struct PiggyTube(
        string Tube, Color Paint, double Length, double Diameter, double Camera,
        double Shift=0, double Train=RigSettings.DefaultTrain, bool OnSecond=false,
        double Angle=0, double TrainAngle=0);

    internal readonly record struct RigSettings(
        double Height, double Top, double Foot, double Rise, double Camera,
        double Length, double Diameter, double Axis, double Lateral, double Tilt,
        Color Paint, Color PierPaint, string Tube,
        // Bent pier: a rigid right angle. Height is the length of the lower
        // column along its centre line. Arm is the distance from the bend
        // to the mount flange along the polar axis, ArmWidth the width there. An arm of 0 is a straight pier.
        double Arm=0, double ArmWidth=0,
        // Circular sections instead of the octagon. Widths are then diameters.
        bool Round=false,
        // Side-by-side setup. Null shows a single telescope on the saddle.
        SideTube? Side=null,
        // Position of the telescope along the saddle, positive to the front.
        double Shift=0,
        // Tube end to the back of the camera.
        double Train=RigSettings.DefaultTrain,
        // Null shows no piggyback telescope.
        PiggyTube? Piggy=null,
        // Newtonian focuser angle relative to the tube’s own saddle.
        double TrainAngle=0) {
        internal const double DefaultTrain=245;
    }

    // Optical axis of a drawn telescope in the frame of the RA/DEC intersection.
    // Pupil is the local Y of the lens, corrector plate or primary mirror.
    internal readonly record struct OpticalAxis(double X, double Z, double Pupil, double Diameter);

    internal sealed class EquipmentScene {
        // Main telescope, then the second and the piggyback one if present.
        internal IReadOnlyList<OpticalAxis> Axes { get; private set; } = Array.Empty<OpticalAxis>();
        private readonly Dictionary<string,RigAsset> assets = new();
        private readonly Dictionary<string,Material> materials = new();
        private RigAsset Get(string file) {
            if (!assets.TryGetValue(file,out var obj)) {
                obj = LocalObjReader.Load(file);
                assets.Add(file,obj);
            }
            return obj;
        }
        private Material Finish(string key) {
            if (materials.TryGetValue(key,out var existing)) return existing;
            var color = key switch {
                "Metal" => Color.FromRgb(177,189,198), "White" => Color.FromRgb(232,235,238),
                "Black" => Color.FromRgb(33,40,51), "Graphite" => Color.FromRgb(56,68,82),
                "Shadow" => Color.FromRgb(13,18,27), "Bronze" => Color.FromRgb(196,129,63),
                "Glass" => Color.FromRgb(36,85,112), "Camera" => Color.FromRgb(179,43,35),
                _ => throw new InvalidDataException("Unknown Dome3D finish " + key)
            };
            byte level = key=="Glass" || key=="Metal" ? (byte)92 : (byte)34;
            var result=Coated(color,level);
            materials.Add(key,result);
            return result;
        }

        private static Material Coated(Color color, byte level=34) {
            var result = new MaterialGroup();
            result.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
            result.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(level,level,level)),36));
            result.Freeze();
            return result;
        }

        // A nominal section at t has width 500 - 200*t. Map its two ends
        // independently in world space. A capped footprint must never tilt
        // the base: the whole bottom ring lies on the floor, even near 90°.
        private static MeshGeometry3D Column(MeshGeometry3D source, double h, double top,
                double bottom, double angle, double footprint, double centreY, double floor,
                bool bent, bool smooth) {
            var result = new MeshGeometry3D();
            double sin=Math.Sin(angle), cos=Math.Cos(angle);
            Point3D MapPoint(Point3D p) {
                double t=p.Z/928.0, nominal=500-200*t;
                double lateral=p.Y/nominal, y0=lateral*bottom*footprint, y1=lateral*top;
                double x=p.X/nominal*((1-t)*bottom+t*top);
                double z1=bent ? h+y1 : h;
                double bendY=y1*cos-z1*sin;
                double bendZ=Math.Max(0,y1*sin+z1*cos);
                return new Point3D(x,centreY+(1-t)*y0+t*bendY,floor+t*bendZ);
            }
            // Round columns retain smooth shading on the curved surface.
            // Recompute the sloped wall normals from the transformed sections.
            Vector3D? Normal(int i) {
                if (!smooth) return null;
                var n=source.Normals[i];
                if (Math.Abs(n.X)+Math.Abs(n.Y)<1e-10) return null;
                var p=source.Positions[i];
                double t=p.Z/928.0, nominal=500-200*t;
                double x=p.X/nominal, y=p.Y/nominal;
                var along=MapPoint(new Point3D(300*x,300*y,928))-MapPoint(new Point3D(500*x,500*y,0));
                var tangent=MapPoint(new Point3D(p.X-p.Y*.001,p.Y+p.X*.001,p.Z))-MapPoint(p);
                var normal=Vector3D.CrossProduct(tangent,along);
                if (normal.LengthSquared<1e-18) return null;
                normal.Normalize();
                return normal;
            }
            for (int i=0;i<source.TriangleIndices.Count;i+=3) {
                int a=source.TriangleIndices[i], b=source.TriangleIndices[i+1], c=source.TriangleIndices[i+2];
                Facet(result,MapPoint(source.Positions[a]),MapPoint(source.Positions[b]),
                    MapPoint(source.Positions[c]),Normal(a),Normal(b),Normal(c));
            }
            result.Freeze();
            return result;
        }

        // WPF bounds a rotated part by its rotated box. Move the vertices instead
        // so floor contact and automatic framing use the true extent.
        private static MeshGeometry3D Bake(MeshGeometry3D source, Transform3D move, double floor=double.NegativeInfinity) {
            var result=new MeshGeometry3D();
            foreach (var p in source.Positions) {
                var point=move.Transform(p);
                if (point.Z<floor) point.Z=floor;
                result.Positions.Add(point);
            }
            foreach (var n in source.Normals) result.Normals.Add(move.Transform(n));
            foreach (int i in source.TriangleIndices) result.TriangleIndices.Add(i);
            result.Freeze();
            return result;
        }

        private static void Facet(MeshGeometry3D mesh, Point3D a, Point3D b, Point3D c,
                Vector3D? na=null, Vector3D? nb=null, Vector3D? nc=null) {
            var n=Vector3D.CrossProduct(b-a,c-a);
            if (n.LengthSquared<1e-18) return;
            n.Normalize();
            void Vertex(Point3D p, Vector3D? smooth) {
                mesh.TriangleIndices.Add(mesh.Positions.Count);
                mesh.Positions.Add(p);
                mesh.Normals.Add(smooth ?? n);
            }
            Vertex(a,na); Vertex(b,nb); Vertex(c,nc);
        }

        // Closed solid along +Y between two regular polygons, sized across
        // flats. The slopes cut the ends obliquely. Many sides shade as round.
        private static MeshGeometry3D Loft(int sides, double y0, double width0,
                double y1, double width1, double slope1=0, double slope0=0) {
            var result=new MeshGeometry3D();
            double Angle(int i) => (2*i+1)*Math.PI/sides;
            Point3D At(int i, double y, double width, double slope) {
                double r=width/2/Math.Cos(Math.PI/sides), z=r*Math.Sin(Angle(i));
                return new Point3D(r*Math.Cos(Angle(i)),y+z*slope,z);
            }
            Vector3D Radial(int i) {
                var n=new Vector3D(Math.Cos(Angle(i)),(width0-width1)/2/(y1-y0),Math.Sin(Angle(i)));
                n.Normalize();
                return n;
            }
            for (int i=0;i<sides;i++) {
                var a=At(i,y0,width0,slope0); var b=At(i+1,y0,width0,slope0);
                var c=At(i,y1,width1,slope1); var d=At(i+1,y1,width1,slope1);
                if (sides>8) {
                    Vector3D left=Radial(i), right=Radial(i+1);
                    Facet(result,a,c,d,left,left,right);
                    Facet(result,a,d,b,left,right,right);
                } else {
                    Facet(result,a,c,d);
                    Facet(result,a,d,b);
                }
                Facet(result,new Point3D(0,y0,0),a,b);
                Facet(result,new Point3D(0,y1,0),d,c);
            }
            result.Freeze();
            return result;
        }

        private const int RoundSides=72;
        // Round solid along +Z. Turning +Y upright reverses the sign of the slopes.
        private static MeshGeometry3D Upright(double z0, double width0, double z1, double width1,
                double slope1=0, double slope0=0) =>
            Bake(Loft(RoundSides,z0,width0,z1,width1,-slope1,-slope0),
                new MatrixTransform3D(new Matrix3D(1,0,0,0, 0,0,1,0, 0,-1,0,0, 0,0,0,1)));

        private static Transform3D Map(double x, double y, double z, double dx, double dy, double dz) =>
            new MatrixTransform3D(new Matrix3D(x,0,0,0, 0,y,0,0, 0,0,z,0, dx,dy,dz,1));

        internal static double PierNorthSouthOffset(double tilt) => 190*Math.Cos(tilt*Math.PI/180);

        // Centre of the foot relative to the pivot, shared with the roof preview.
        internal static double PierFootY(RigSettings s) {
            if (!(s.Arm>0)) return PierNorthSouthOffset(s.Tilt);
            double angle=s.Tilt*Math.PI/180;
            return (s.Arm+s.Rise)*Math.Cos(angle)+s.Height*Math.Sin(angle);
        }

        // Automatic base width: tapered, or uniform for a leaning column.
        internal static double BaseWidth(RigSettings s) =>
            s.Foot>0 ? s.Foot : s.Arm>0 ? s.Top : s.Top+200*(s.Height-72)/928;

        // Height of the RA/DEC intersection above the floor. A bent pier is a
        // right angle with its arm on the polar axis, so the lower column leans
        // from the vertical by the polar altitude.
        internal static double PivotHeight(double height, double rise, double arm, double tilt) {
            if (!(arm>0)) return height+rise;
            double polar=-tilt*Math.PI/180;
            return height*Math.Cos(polar)+(arm+rise)*Math.Sin(polar);
        }

        // Inverse of PivotHeight, for automatic sizing. Callers limit the range.
        internal static double PierHeight(double pivot, double rise, double arm, double tilt) {
            if (!(arm>0)) return pivot-rise;
            double polar=-tilt*Math.PI/180;
            return (pivot-(arm+rise)*Math.Sin(polar))/Math.Max(.05,Math.Cos(polar));
        }

        private const double PlateDepth=306, PlateThickness=60, SaddleHeight=21;

        // Flat plate with chamfered corners, centred on the DEC axis along Y.
        private static MeshGeometry3D Plate(double x0, double x1, double z0, double z1, double y=PlateDepth/2, double e=22) {
            var result=new MeshGeometry3D();
            var outline=new[] {
                new Point(x0+e,-y),new Point(x1-e,-y),new Point(x1,-y+e),new Point(x1,y-e),
                new Point(x1-e,y),new Point(x0+e,y),new Point(x0,y-e),new Point(x0,-y+e)
            };
            Point3D At(int i, double z) => new Point3D(outline[i%8].X,outline[i%8].Y,z);
            for (int i=0;i<8;i++) {
                Facet(result,At(i,z0),At(i+1,z0),At(i+1,z1));
                Facet(result,At(i,z0),At(i+1,z1),At(i,z1));
                if (i<2) continue;
                Facet(result,At(0,z1),At(i-1,z1),At(i,z1));
                Facet(result,At(0,z0),At(i,z0),At(i-1,z0));
            }
            result.Freeze();
            return result;
        }

        // A longer train extends the drawtube between its two rings, which are
        // at stations 30 and 45. The camera and its accessories stay rigid. A
        // train shorter than the model is compressed as a whole.
        private static MeshGeometry3D Extend(MeshGeometry3D source, double length, double start, bool radial) {
            const double model=RigSettings.DefaultTrain;
            if (length==model) return source;
            double Station(double t) => length<model ? t*length/model : t>37 ? t+length-model : t;
            var result=new MeshGeometry3D();
            foreach (var p in source.Positions) result.Positions.Add(radial
                ? new Point3D(p.X,p.Y,start+Station(p.Z-start))
                : new Point3D(p.X,start+Station(p.Y-start),p.Z));
            foreach (var n in source.Normals) result.Normals.Add(n);
            foreach (int i in source.TriangleIndices) result.TriangleIndices.Add(i);
            result.Freeze();
            return result;
        }

        private RigAsset Telescope(string file) {
            var ota=Get(file);
            var d=ota.Dimensions;
            if (d.Length!=6 || d[0]<=0 || d[1]<=0 || d[2]<=0 || d[3]<=0 || d[4]<=0)
                throw new InvalidDataException("Missing tube dimensions in " + file);
            return ota;
        }

        // Outer radius and top of the drawn tube with rings, dew shield and rails,
        // measured from the optical axis, and the axis height above the saddle.
        private (double Radius,double Top,double Height) Extent(string file,double diameter) {
            var ota=Telescope(file);
            var d=ota.Dimensions;
            double r=0, top=0;
            foreach (var part in ota.Parts) {
                if (part.Motion!="Tube") continue;
                var box=part.Geometry.Bounds;
                r=Math.Max(r,box.X+box.SizeX);
                top=Math.Max(top,box.Z+box.SizeZ);
            }
            double scale=diameter>0 ? diameter/d[0] : 1;
            return (r*scale,top*scale,(d[0]*.5+d[3])*scale);
        }

        // From the rear towards the opening (-Y), looking with the saddle below,
        // +Z is up and -X is right. Positive angles run clockwise in this frame.
        private static Matrix3D AroundTube(double x,double z,double degrees) {
            var turn=Matrix3D.Identity;
            if (degrees%360!=0)
                turn.RotateAt(new Quaternion(new Vector3D(0,-1,0),degrees),new Point3D(x,0,z));
            return turn;
        }

        private static Transform3D Then(Transform3D local,Matrix3D turn) {
            if (turn.IsIdentity) return local;
            var result=local.Value;
            result.Append(turn);
            return new MatrixTransform3D(result);
        }

        // Clear distance between telescopes standing next to each other. The
        // cameras are not included. Different diameters also separate the axes
        // in height. A piggyback telescope is checked against the neighbour of
        // the one that carries it. Negative if they overlap.
        internal double TubeGap(RigSettings s) {
            if (!s.Side.HasValue) return double.PositiveInfinity;
            var side=s.Side.Value;
            var a=Extent(s.Tube,s.Diameter);
            var b=Extent(side.Tube,side.Diameter);
            double Between(double x,double z,double ra,double rb) => Math.Sqrt(x*x+z*z)-ra-rb;
            double gap=Between(side.X-side.MainX,b.Height-a.Height,a.Radius,b.Radius);
            if (s.Piggy is PiggyTube piggy) {
                var c=Extent(piggy.Tube,piggy.Diameter);
                var (host,other)=piggy.OnSecond ? (b,a) : (a,b);
                var (x,otherX)=piggy.OnSecond ? (side.X,side.MainX) : (side.MainX,side.X);
                var axis=AroundTube(x,host.Height,piggy.Angle).Transform(
                    new Point3D(x,0,host.Height+host.Top+SaddleHeight+c.Height));
                gap=Math.Min(gap,Between(axis.X-otherX,axis.Z-other.Height,c.Radius,other.Radius));
            }
            return gap;
        }

        internal (Model3DGroup Stand,Model3DGroup Drive,Model3DGroup Tube) Build(RigSettings s) {
            var stand=new Model3DGroup();
            var drive=new Model3DGroup();
            var tube=new Model3DGroup();
            var axes=new List<OpticalAxis>();
            var pierFinish=Coated(s.PierPaint);
            var d=Telescope(s.Tube).Dimensions;
            double sd=s.Diameter>0 ? s.Diameter/d[0] : 1;
            // Without a measured GEM offset, keep the saddle fixed when the
            // shell is resized. An explicit profile value always takes priority.
            double axis=s.Axis>0 ? s.Axis : d[4]+(d[0]*.5+d[3])*(sd-1)
                +(s.Side.HasValue ? PlateThickness+SaddleHeight : 0);
            // On a common plate, the two distances from the DEC axis replace
            // the lateral offset of the profile.
            double dx=s.Side?.MainX ?? -s.Lateral;
            void Put(Model3DGroup group,RigPart part,Transform3D transform,MeshGeometry3D geometry=null) {
                Material material = part.Finish=="White" && (part.Motion=="Body" || part.Motion=="Cap" || part.Motion=="Foot")
                    ? pierFinish : Finish(part.Finish);
                var model=new GeometryModel3D(geometry ?? part.Geometry,material);
                model.Transform=transform;
                group.Children.Add(model);
            }
            void PutTelescope(string file,Color paint,double length,double diameter,double camera,double x,double z,double shift,double trainLength,
                    double trainAngle,Matrix3D placement) {
                var ota=Telescope(file);
                var size=ota.Dimensions;
                double across=diameter>0 ? diameter/size[0] : 1;
                double along=length>0 ? length/(size[1]+size[2]) : 1;
                // Light enters at the front of lens telescopes. On mirror
                // telescopes the primary at the rear limits the beam.
                string design=Path.GetFileNameWithoutExtension(file);
                bool front=design=="Refractor" || design=="SchmidtCassegrain";
                var centre=placement.Transform(new Point3D(x,0,z));
                axes.Add(new OpticalAxis(centre.X,centre.Z,(front ? -size[1] : size[2])*along-shift,size[0]*across));
                materials["Paint"]=new DiffuseMaterial(new SolidColorBrush(paint));
                materials["Paint"].Freeze();
                var shell=Map(across,along,across,x,-shift,z);
                // The camera is rigid. Scale its diameter in its own transverse
                // plane and translate its shoulder to the end of the resized OTA.
                double cd=camera/110.0;
                double sideBase=size[0]/2+5;
                var train=size[5]==0
                    ? Map(cd,1,cd,x,size[2]*(along-1)-shift,z)
                    : Map(cd,cd,1,x,size[5]*(along-cd)-shift,z+sideBase*(across-1));
                // Resize first. Rotate the Newtonian base, secondary mirror and
                // camera about their own axis before placing the entire assembly.
                var focus=placement;
                if (size[5]!=0) {
                    focus=AroundTube(x,z,trainAngle);
                    focus.Append(placement);
                }
                var body=Then(shell,placement);
                var adapter=Then(shell,focus);
                var cameraTransform=Then(train,focus);
                foreach (var part in ota.Parts) {
                    Put(tube,part,part.Motion switch {
                        "Tube"=>body,"Focus"=>adapter,"Train"=>cameraTransform,
                        _=>throw new InvalidDataException("Unexpected OTA part " + part.Motion)
                    },part.Motion=="Train" ? Extend(part.Geometry,trainLength,size[5]==0 ? size[2] : sideBase,size[5]!=0) : null);
                }
            }
            PutTelescope(s.Tube,s.Paint,s.Length,s.Diameter,s.Camera,dx,axis,s.Shift,s.Train,s.TrainAngle,Matrix3D.Identity);

            var root=Path.GetDirectoryName(s.Tube);
            RigAsset Common(string file) => Get(Path.Combine(root,file+".obj"));
            double seat=axis-(d[0]*.5+d[3])*sd;
            // Adjust only the upper joint for user GEM dimensions and side
            // offset. Leave the counterweights and lower spindle independent.
            double join=seat-SaddleHeight;
            double neckX=dx;
            if (s.Side is SideTube second) {
                // Both saddles stand on the plate. The plate sits on the DEC axis.
                PutTelescope(second.Tube,second.Paint,second.Length,second.Diameter,second.Camera,
                    second.X,seat+Extent(second.Tube,second.Diameter).Height,second.Shift,second.Train,
                    second.TrainAngle,Matrix3D.Identity);
                const double margin=95;
                double x0=Math.Min(0,Math.Min(dx,second.X))-margin, x1=Math.Max(0,Math.Max(dx,second.X))+margin;
                tube.Children.Add(new GeometryModel3D(Plate(x0,x1,join-PlateThickness,join),Finish("Metal")));
                join-=PlateThickness;
                neckX=0;
            }
            Transform3D piggyClamp=null;
            if (s.Piggy is PiggyTube piggy) {
                // Roll the riser, saddle and piggyback telescope together about the host.
                bool onSecond=piggy.OnSecond && s.Side.HasValue;
                var (file,diameter,x,y)=onSecond
                    ? (s.Side.Value.Tube,s.Side.Value.Diameter,s.Side.Value.X,-s.Side.Value.Shift)
                    : (s.Tube,s.Diameter,dx,-s.Shift);
                var host=Extent(file,diameter);
                double centre=seat+host.Height, deck=centre+host.Top;
                var placement=AroundTube(x,centre,piggy.Angle);
                double radius=(diameter>0 ? diameter : Telescope(file).Dimensions[0])/2;
                // Riser from the shell to the saddle, which clears the tube rings.
                double half=Math.Min(50,radius*.6);
                var riser=new GeometryModel3D(Plate(-half,half,centre+Math.Sqrt(radius*radius-half*half),deck+1,70,Math.Min(8,half/3)),Finish("Black"));
                riser.Transform=Then(new TranslateTransform3D(x,y,0),placement);
                tube.Children.Add(riser);
                piggyClamp=Then(new TranslateTransform3D(x,y,deck+SaddleHeight-147),placement);
                PutTelescope(piggy.Tube,piggy.Paint,piggy.Length,piggy.Diameter,piggy.Camera,x,
                    deck+SaddleHeight+Extent(piggy.Tube,piggy.Diameter).Height,piggy.Shift-y,piggy.Train,
                    piggy.TrainAngle,placement);
            }
            double neckHeight=Math.Max(1,join-92);
            double shear=neckX/34;
            var neck=new MatrixTransform3D(new Matrix3D(
                1,0,0,0, 0,1,0,0, shear,0,neckHeight/34,0, -92*shear,0,92-92*neckHeight/34,1));
            var clamp=new TranslateTransform3D(dx,0,seat-147);
            foreach (var part in Common("Drive").Parts) {
                switch (part.Motion) {
                    case "Drive": Put(drive,part,Transform3D.Identity); break;
                    case "Neck": if (join>92) Put(tube,part,neck); break;
                    case "Clamp":
                        Put(tube,part,clamp);
                        if (s.Side.HasValue) Put(tube,part,new TranslateTransform3D(s.Side.Value.X,0,seat-147));
                        if (piggyClamp!=null) Put(tube,part,piggyClamp);
                        break;
                    default: throw new InvalidDataException("Unexpected drive part " + part.Motion);
                }
            }
            // The physical pivot stays fixed. Mount base lies below the polar
            // trunnions, 190 mm behind the intersection along the polar axis.
            double angle=s.Tilt*Math.PI/180;
            bool bent=s.Arm>0;
            double pierY=PierFootY(s);
            double hubZ=190*Math.Sin(angle);
            double forkScale=(s.Rise+hubZ-44)/126;
            var tilt=new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1,0,0),s.Tilt));
            foreach (var part in Common("Polar").Parts) Put(stand,part,tilt);
            // The arm carries the polar housing directly, without the fork.
            if (!bent) foreach (var part in Common("MountBase").Parts) {
                Transform3D move=part.Motion switch {
                    "Base"=>new TranslateTransform3D(0,pierY,-s.Rise),
                    "Hub"=>new TranslateTransform3D(0,pierY,hubZ-170),
                    "Fork"=>Map(1,1,forkScale,0,pierY,44-s.Rise-44*forkScale),
                    _=>throw new InvalidDataException("Unexpected mount part " + part.Motion)
                };
                Put(stand,part,move);
            }
            double bottom=BaseWidth(s);
            double floor=-PivotHeight(s.Height,s.Rise,s.Arm,s.Tilt);
            // Project the footprint along the ground. Cap only its depth
            // when the polar axis is steep, never the floor contact angle.
            double footprint=bent ? Math.Min(1/Math.Max(.05,Math.Abs(Math.Cos(angle))),
                Math.Sqrt(1+Math.Pow(1.8*s.Height/bottom,2))) : 1;
            var lower=Map(bottom/500,bottom/500*footprint,1,0,pierY,floor);
            var upper=Map(s.Top/300,s.Top/300,1,0,pierY,-s.Rise-1000);
            // At a right angle both sections end on a 45 degree plane.
            double mitre=bent ? 1 : 0;
            double column=bent ? s.Height : s.Height-72;
            foreach (var part in Common("Pier").Parts) {
                switch (part.Motion) {
                    case "Body":
                        // The access recesses belong to the octagonal body.
                        if (s.Round && part.Finish!="White") break;
                        var profile=s.Round ? Upright(0,500,928,300) : part.Geometry;
                        var shaft=Column(profile,column,s.Top,bottom,bent ? angle : 0,
                            footprint,pierY,floor,bent,s.Round);
                        Put(stand,part,Transform3D.Identity,shaft);
                        break;
                    case "Foot": Put(stand,part,lower,s.Round ? Upright(0,508,9,508) : null); break;
                    case "Cap":
                        if (!bent) Put(stand,part,upper,
                            s.Round && part.Finish=="White" ? Upright(922,302,928,302) : null);
                        break;
                    default: throw new InvalidDataException("Unexpected pier part " + part.Motion);
                }
            }
            if (bent) {
                // Built along the untilted polar axis, then tilted with the housing.
                void Add(MeshGeometry3D mesh,Material material) =>
                    stand.Children.Add(new GeometryModel3D(Bake(mesh,tilt,floor),material));
                double width=s.ArmWidth>0 ? s.ArmWidth : s.Top;
                Add(Loft(s.Round ? RoundSides : 8,s.Rise,width,s.Rise+s.Arm,s.Top,mitre),pierFinish);
                Add(Loft(48,s.Rise-18,width+16,s.Rise,width+16),Finish("Metal"));
                // The polar housing narrows behind station 252. Bridge any gap.
                if (s.Rise-18>240)
                    Add(Loft(48,240,146,s.Rise-18,Math.Max(146,width*.8)),Finish("Graphite"));
            }
            stand.Freeze(); drive.Freeze(); tube.Freeze();
            Axes=axes;
            return (stand,drive,tube);
        }
    }
}
