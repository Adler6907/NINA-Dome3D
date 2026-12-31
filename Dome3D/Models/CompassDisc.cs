// A transparent square can still write depth outside the compass rose.
// Draw only a circular footprint, aligned with the dome wall azimuth marks.
using System;
using System.Windows;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    internal static class CompassDisc {
        internal const int Segments = 160;
        internal const double Radius = 1000;
        internal static readonly MeshGeometry3D Mesh = CreateMesh();

        private static MeshGeometry3D CreateMesh() {
            var mesh = new MeshGeometry3D();
            void Vertex(double x, double y) {
                mesh.Positions.Add(new Point3D(Radius*x, Radius*y, 0));
                mesh.Normals.Add(new Vector3D(0,0,1));
                // PNG top = -Y and right = -X. The southern PNG is already rotated.
                mesh.TextureCoordinates.Add(new Point((1-x)*0.5, (1+y)*0.5));
            }
            Vertex(0,0);
            for (int i=0; i<Segments; ++i) {
                double angle = 2*Math.PI*i/Segments;
                Vertex(Math.Cos(angle), Math.Sin(angle));
            }
            for (int i=0; i<Segments; ++i) {
                mesh.TriangleIndices.Add(0);
                mesh.TriangleIndices.Add(1+i);
                mesh.TriangleIndices.Add(1+(i+1)%Segments);
            }
            mesh.Freeze();
            return mesh;
        }

        internal static GeometryModel3D Create(Material material, double domeRadius) {
            if (material == null) return null;
            // Small domes use a slightly inset disc, inside the wall's polygon.
            double scale = Math.Min(1, domeRadius*0.995/Radius);
            return new GeometryModel3D(Mesh, material) {
                BackMaterial = material,
                Transform = new ScaleTransform3D(scale,scale,1)
            };
        }
    }
}
