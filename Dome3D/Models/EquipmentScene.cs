// Original visual geometry for Dome3D, GPL-3.0. No equipment commands.
// The local origin is the RA/DEC intersection. In the neutral position the
// front of the telescope faces -Y, and the saddle is towards +Z.
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    internal readonly record struct RigSettings(
        double Height, double Top, double Foot, double Rise, double Camera,
        double Length, double Diameter, double Axis, double Lateral, double Tilt,
        Color Paint, Color PierPaint, string Tube);

    internal sealed class EquipmentScene {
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

        // A non-uniform radial remap preserves the eight flat sides and the
        // access recesses when the upper and lower widths are changed separately.
        private static MeshGeometry3D Taper(MeshGeometry3D source, double h, double top, double bottom) {
            var result = new MeshGeometry3D();
            Point3D Map(Point3D p) {
                double t=p.Z/928.0;
                double ratio=((1-t)*bottom+t*top)/(500-200*t);
                return new Point3D(p.X*ratio,p.Y*ratio,t*(h-72));
            }
            for (int i=0;i<source.TriangleIndices.Count;i+=3) {
                var a=Map(source.Positions[source.TriangleIndices[i]]);
                var b=Map(source.Positions[source.TriangleIndices[i+1]]);
                var c=Map(source.Positions[source.TriangleIndices[i+2]]);
                var n=Vector3D.CrossProduct(b-a,c-a);
                if (n.LengthSquared<1e-18) continue;
                n.Normalize();
                void Vertex(Point3D p) {
                    result.TriangleIndices.Add(result.Positions.Count);
                    result.Positions.Add(p);
                    result.Normals.Add(n);
                }
                Vertex(a); Vertex(b); Vertex(c);
            }
            result.Freeze();
            return result;
        }

        private static Transform3D Map(double x, double y, double z, double dx, double dy, double dz) =>
            new MatrixTransform3D(new Matrix3D(x,0,0,0, 0,y,0,0, 0,0,z,0, dx,dy,dz,1));

        internal static double PierNorthSouthOffset(double tilt) => 190*Math.Cos(tilt*Math.PI/180);

        internal (Model3DGroup Stand,Model3DGroup Drive,Model3DGroup Tube) Build(RigSettings s) {
            var stand=new Model3DGroup();
            var drive=new Model3DGroup();
            var tube=new Model3DGroup();
            materials["Paint"]=new DiffuseMaterial(new SolidColorBrush(s.Paint));
            materials["Paint"].Freeze();
            var pierFinish=Coated(s.PierPaint);
            var ota=Get(s.Tube);
            var d=ota.Dimensions;
            if (d.Length!=6 || d[0]<=0 || d[1]<=0 || d[2]<=0 || d[3]<=0 || d[4]<=0)
                throw new InvalidDataException("Missing tube dimensions in " + s.Tube);
            double sd=s.Diameter>0 ? s.Diameter/d[0] : 1;
            double sy=s.Length>0 ? s.Length/(d[1]+d[2]) : 1;
            // Without a measured GEM offset, keep the saddle fixed when the
            // shell is resized. An explicit profile value always takes priority.
            double axis=s.Axis>0 ? s.Axis : d[4]+(d[0]*.5+d[3])*(sd-1);
            double dx=-s.Lateral;
            var shell=Map(sd,sy,sd,dx,0,axis);
            // The camera is rigid. Scale its diameter in its own transverse
            // plane and translate its shoulder to the end of the resized OTA.
            double cd=s.Camera/110.0;
            double sideBase=d[0]/2+5;
            var train=d[5]==0
                ? Map(cd,1,cd,dx,d[2]*(sy-1),axis)
                : Map(cd,cd,1,dx,d[5]*(sy-cd),axis+sideBase*(sd-1));
            void Put(Model3DGroup group,RigPart part,Transform3D transform,MeshGeometry3D geometry=null) {
                Material material = part.Finish=="White" && (part.Motion=="Body" || part.Motion=="Cap" || part.Motion=="Foot")
                    ? pierFinish : Finish(part.Finish);
                var model=new GeometryModel3D(geometry ?? part.Geometry,material);
                model.Transform=transform;
                group.Children.Add(model);
            }
            foreach (var part in ota.Parts) {
                Put(tube,part,part.Motion switch {
                    "Tube"=>shell,"Train"=>train,
                    _=>throw new InvalidDataException("Unexpected OTA part " + part.Motion)
                });
            }

            var root=Path.GetDirectoryName(s.Tube);
            RigAsset Common(string file) => Get(Path.Combine(root,file+".obj"));
            double seat=axis-(d[0]*.5+d[3])*sd;
            // Adjust only the upper joint for user GEM dimensions and side
            // offset. Leave the counterweights and lower spindle independent.
            double join=seat-21;
            double neckHeight=Math.Max(1,join-92);
            double shear=dx/34;
            var neck=new MatrixTransform3D(new Matrix3D(
                1,0,0,0, 0,1,0,0, shear,0,neckHeight/34,0, -92*shear,0,92-92*neckHeight/34,1));
            var clamp=new TranslateTransform3D(dx,0,seat-147);
            foreach (var part in Common("Drive").Parts) {
                switch (part.Motion) {
                    case "Drive": Put(drive,part,Transform3D.Identity); break;
                    case "Neck": if (join>92) Put(tube,part,neck); break;
                    case "Clamp": Put(tube,part,clamp); break;
                    default: throw new InvalidDataException("Unexpected drive part " + part.Motion);
                }
            }
            // The physical pivot stays fixed. Mount base lies below the polar
            // trunnions, 190 mm behind the intersection along the polar axis.
            double angle=s.Tilt*Math.PI/180;
            double pierY=PierNorthSouthOffset(s.Tilt), hubZ=190*Math.Sin(angle);
            double forkScale=(s.Rise+hubZ-44)/126;
            var tilt=new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1,0,0),s.Tilt));
            foreach (var part in Common("Polar").Parts) Put(stand,part,tilt);
            foreach (var part in Common("MountBase").Parts) {
                Transform3D move=part.Motion switch {
                    "Base"=>new TranslateTransform3D(0,pierY,-s.Rise),
                    "Hub"=>new TranslateTransform3D(0,pierY,hubZ-170),
                    "Fork"=>Map(1,1,forkScale,0,pierY,44-s.Rise-44*forkScale),
                    _=>throw new InvalidDataException("Unexpected mount part " + part.Motion)
                };
                Put(stand,part,move);
            }
            double bottom=s.Foot>0 ? s.Foot : s.Top+200*(s.Height-72)/928;
            double floor=-s.Rise-s.Height;
            var lower=Map(bottom/500,bottom/500,1,0,pierY,floor);
            var upper=Map(s.Top/300,s.Top/300,1,0,pierY,-s.Rise-1000);
            var body=new TranslateTransform3D(0,pierY,floor);
            foreach (var part in Common("Pier").Parts) {
                switch (part.Motion) {
                    case "Body": Put(stand,part,body,Taper(part.Geometry,s.Height,s.Top,bottom)); break;
                    case "Foot": Put(stand,part,lower); break;
                    case "Cap": Put(stand,part,upper); break;
                    default: throw new InvalidDataException("Unexpected pier part " + part.Motion);
                }
            }
            stand.Freeze(); drive.Freeze(); tube.Freeze();
            return (stand,drive,tube);
        }
    }
}
