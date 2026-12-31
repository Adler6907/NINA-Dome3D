// Section drawing of the dome or roof. A plane facing the viewer moves from the
// front to the back. Everything before it is removed, with a soft edge.
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    internal sealed class Cutaway {
        // The soft edge is a share of the depth, drawn in strips of equal opacity.
        private const double Edge=.3;
        private const int Strips=24;
        private readonly Dictionary<(Material,int),Material> paints=new();
        private readonly Dictionary<MeshGeometry3D,(double,double,double,double,MeshGeometry3D[])> cuts=new();
        private Vector3D direction;

        // Opacity at a depth from 0 at the front to 1 at the back.
        internal static double Opacity(double depth,double amount) {
            double t=Math.Clamp((depth-amount*(1+Edge)+Edge)/Edge,0,1);
            return t*t*(3-2*t);
        }

        internal void Show(Model3DGroup target,Model3DGroup source,Point3D camera,double amount,bool changed,Func<Material,bool> keep) {
            if (amount<=0) {
                if (target.Children.Count==1 && ReferenceEquals(target.Children[0],source)) return;
                target.Children.Clear();
                target.Children.Add(source);
                cuts.Clear();
                return;
            }
            var box=Rect3D.Empty;
            Visit(source,Matrix3D.Identity,(part,m)=>{ foreach (var p in ((MeshGeometry3D)part.Geometry).Positions) box.Union(m.Transform(p)); });
            if (box.IsEmpty) return;
            var view=new Vector3D(box.X+box.SizeX/2-camera.X,box.Y+box.SizeY/2-camera.Y,box.Z+box.SizeZ/2-camera.Z);
            if (view.LengthSquared<1) return;
            view.Normalize();
            // Zooming and small movements keep the picture.
            if (!changed && Vector3D.DotProduct(view,direction)>.99995) return;
            direction=view;
            double front=double.PositiveInfinity, back=double.NegativeInfinity;
            Visit(source,Matrix3D.Identity,(part,m)=>{
                foreach (var p in ((MeshGeometry3D)part.Geometry).Positions) {
                    var q=m.Transform(p);
                    double d=q.X*view.X+q.Y*view.Y+q.Z*view.Z;
                    front=Math.Min(front,d);
                    back=Math.Max(back,d);
                }
            });
            double size=Math.Max(1,back-front);
            var next=new Model3DGroup();
            Visit(source,Matrix3D.Identity,(part,m)=>{
                var mesh=(MeshGeometry3D)part.Geometry;
                void Add(MeshGeometry3D piece,int strip) => next.Children.Add(new GeometryModel3D {
                    Geometry=piece, Material=Paint(part.Material,strip), BackMaterial=Paint(part.BackMaterial,strip),
                    Transform=new MatrixTransform3D(m)
                });
                if (part.Material==null && part.BackMaterial==null) return;
                if (keep(part.Material ?? part.BackMaterial)) { Add(mesh,Strips); return; }
                // Depth as a linear function of the local coordinates.
                var o=m.Transform(new Point3D(0,0,0));
                double At(double x,double y,double z) { var p=m.Transform(new Point3D(x,y,z))-o; return Vector3D.DotProduct(p,view)/size; }
                double a=At(1,0,0), b=At(0,1,0), c=At(0,0,1);
                double start=(o.X*view.X+o.Y*view.Y+o.Z*view.Z-front)/size-amount*(1+Edge)+Edge;
                if (!cuts.TryGetValue(mesh,out var cut) || (cut.Item1,cut.Item2,cut.Item3,cut.Item4)!=(a,b,c,start))
                    cuts[mesh]=cut=(a,b,c,start,Slice(mesh,a,b,c,start));
                for (int i=0;i<=Strips;i++) if (cut.Item5[i]!=null) Add(cut.Item5[i],i);
            });
            target.Children.Clear();
            target.Children.Add(next);
        }

        private static void Visit(System.Windows.Media.Media3D.Model3D model,Matrix3D outer,Action<GeometryModel3D,Matrix3D> action) {
            var m=model.Transform.Value;
            m.Append(outer);
            if (model is Model3DGroup group) foreach (var child in group.Children) Visit(child,m,action);
            else if (model is GeometryModel3D part) action(part,m);
        }

        private Material Paint(Material material,int strip) {
            if (material==null || strip==Strips) return material;
            if (paints.TryGetValue((material,strip),out var paint)) return paint;
            double t=(strip+.5)/Strips;
            Brush Fade(Brush brush) {
                var copy=brush.Clone();
                copy.Opacity*=t*t*(3-2*t);
                return copy;
            }
            paint=material switch {
                DiffuseMaterial m => new DiffuseMaterial(Fade(m.Brush)),
                EmissiveMaterial m => new EmissiveMaterial(Fade(m.Brush)),
                _ => throw new InvalidOperationException("Unexpected enclosure material")
            };
            paint.Freeze();
            return paints[(material,strip)]=paint;
        }

        private readonly record struct Corner(Point3D P,Vector3D N,Point T,double D) {
            internal static Corner Between(Corner a,Corner b,double d) {
                double t=(d-a.D)/(b.D-a.D), s=1-t;
                return new(new Point3D(a.P.X*s+b.P.X*t,a.P.Y*s+b.P.Y*t,a.P.Z*s+b.P.Z*t),
                    new Vector3D(a.N.X*s+b.N.X*t,a.N.Y*s+b.N.Y*t,a.N.Z*s+b.N.Z*t),
                    new Point(a.T.X*s+b.T.X*t,a.T.Y*s+b.T.Y*t),d);
            }
        }

        // One mesh for each strip of the edge, the untouched part is the last.
        // The edge covers the depth from 0 to Edge.
        private static MeshGeometry3D[] Slice(MeshGeometry3D mesh,double a,double b,double c,double start) {
            var result=new MeshGeometry3D[Strips+1];
            var positions=mesh.Positions; var normals=mesh.Normals; var texture=mesh.TextureCoordinates; var indices=mesh.TriangleIndices;
            bool painted=texture.Count==positions.Count;
            var all=new Corner[positions.Count];
            for (int i=0;i<all.Length;i++) {
                var p=positions[i];
                all[i]=new(p,normals[i],painted ? texture[i] : new Point(0,0),a*p.X+b*p.Y+c*p.Z+start);
            }
            var maps=new int[Strips+1][];
            var ring=new List<Corner>();
            var half=new List<Corner>();
            int Put(MeshGeometry3D to,Corner v) {
                to.Positions.Add(v.P);
                to.Normals.Add(v.N);
                if (painted) to.TextureCoordinates.Add(v.T);
                return to.Positions.Count-1;
            }
            void Keep(List<Corner> from,List<Corner> to,double limit,int sign) {
                to.Clear();
                for (int i=0;i<from.Count;i++) {
                    var u=from[i]; var v=from[(i+1)%from.Count];
                    bool inU=(u.D-limit)*sign>=0, inV=(v.D-limit)*sign>=0;
                    if (inU) to.Add(u);
                    if (inU!=inV) to.Add(Corner.Between(u,v,limit));
                }
            }
            int Strip(double d) => (int)Math.Clamp(Math.Floor(d/Edge*Strips),-1,Strips);
            for (int i=0;i<indices.Count;i+=3) {
                int k0=indices[i], k1=indices[i+1], k2=indices[i+2];
                int s0=Strip(all[k0].D), s1=Strip(all[k1].D), s2=Strip(all[k2].D);
                int low=Math.Min(s0,Math.Min(s1,s2)), high=Math.Max(s0,Math.Max(s1,s2));
                for (int s=Math.Max(0,low);s<=high;s++) {
                    var to=result[s] ??= new MeshGeometry3D();
                    if (low==high) {
                        var map=maps[s] ??= new int[all.Length];
                        foreach (int k in new[]{k0,k1,k2}) {
                            if (map[k]==0) map[k]=Put(to,all[k])+1;
                            to.TriangleIndices.Add(map[k]-1);
                        }
                        continue;
                    }
                    ring.Clear();
                    ring.Add(all[k0]); ring.Add(all[k1]); ring.Add(all[k2]);
                    Keep(ring,half,s*Edge/Strips,1);
                    if (s<Strips) Keep(half,ring,(s+1)*Edge/Strips,-1);
                    else { ring.Clear(); ring.AddRange(half); }
                    if (ring.Count<3) continue;
                    int first=Put(to,ring[0]), last=Put(to,ring[1]);
                    for (int n=2;n<ring.Count;n++) {
                        int point=Put(to,ring[n]);
                        to.TriangleIndices.Add(first); to.TriangleIndices.Add(last); to.TriangleIndices.Add(point);
                        last=point;
                    }
                }
            }
            for (int s=0;s<=Strips;s++) {
                if (result[s]?.TriangleIndices.Count>0) result[s].Freeze();
                else result[s]=null;
            }
            return result;
        }
    }
}
