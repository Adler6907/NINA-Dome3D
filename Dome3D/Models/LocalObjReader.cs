// Dome3D 0.0.6.0. Local generated meshes only. Units are millimetres.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    internal sealed record RigPart(string Motion, string Finish, MeshGeometry3D Geometry);
    internal sealed record RigAsset(double[] Dimensions, List<RigPart> Parts);

    internal static class LocalObjReader {
        internal static RigAsset Load(string path) {
            var vertices = new List<Point3D>();
            var normals = new List<Vector3D>();
            var parts = new List<RigPart>();
            var shared = new Dictionary<(int, int), int>();
            double[] dimensions = null;
            MeshGeometry3D mesh = null;
            string[] name = null;
            int no = 0;
            InvalidDataException Bad() => new InvalidDataException(
                $"Invalid Dome3D model {Path.GetFileName(path)} at line {no}. Reinstall the matching Resources directory.");
            double Number(string s) {
                if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) || !double.IsFinite(v)) throw Bad();
                return v;
            }
            void Finish() {
                if (mesh == null) return;
                if (mesh.TriangleIndices.Count == 0) throw Bad();
                mesh.Freeze();
                parts.Add(new RigPart(name[0],name[1],mesh));
            }
            foreach (string line in File.ReadLines(path)) {
                ++no;
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] f = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                switch (f[0]) {
                    case "#":
                        if (f.Length >= 2 && f[1] == "D3") {
                            if ((f.Length != 3 && f.Length != 9) || f[2] != "2" || dimensions != null) throw Bad();
                            dimensions = new double[f.Length-3];
                            for (int i=0; i<dimensions.Length; ++i) dimensions[i] = Number(f[i+3]);
                        }
                        break;
                    case "v":
                        if (f.Length != 4) throw Bad();
                        vertices.Add(new Point3D(Number(f[1]), Number(f[2]), Number(f[3])));
                        break;
                    case "vn":
                        if (f.Length != 4) throw Bad();
                        var normal = new Vector3D(Number(f[1]),Number(f[2]),Number(f[3]));
                        if (normal.LengthSquared < 1e-14) throw Bad();
                        normal.Normalize();
                        normals.Add(normal);
                        break;
                    case "o":
                        Finish();
                        if (f.Length != 2 || dimensions == null) throw Bad();
                        name = f[1].Split('_');
                        if (name.Length != 2) throw Bad();
                        mesh = new MeshGeometry3D();
                        shared.Clear();
                        break;
                    case "f":
                        if (f.Length != 4 || mesh == null) throw Bad();
                        for (int i=1;i<=3;++i) {
                            int sep = f[i].IndexOf("//",StringComparison.Ordinal);
                            if (sep<=0 || !int.TryParse(f[i].AsSpan(0,sep), out int v) ||
                                !int.TryParse(f[i].AsSpan(sep+2), out int n) || v<1 || n<1 ||
                                v>vertices.Count || n>normals.Count) throw Bad();
                            if (!shared.TryGetValue((v,n),out int id)) {
                                id=mesh.Positions.Count;
                                shared.Add((v,n),id);
                                mesh.Positions.Add(vertices[v-1]);
                                mesh.Normals.Add(normals[n-1]);
                            }
                            mesh.TriangleIndices.Add(id);
                        }
                        break;
                    default: throw Bad();
                }
            }
            Finish();
            if (parts.Count==0 || dimensions==null) throw Bad();
            return new RigAsset(dimensions,parts);
        }
    }
}
