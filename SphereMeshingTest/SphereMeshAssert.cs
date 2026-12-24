using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    internal static class SphereMeshAssert {
        public static void IsTriangular(Polyhedron3D mesh, SphereMeshCounts counts, int faceCount) {
            Assert.AreEqual(faceCount / 2 + 2, mesh.Vertices);
            Assert.IsTrue(mesh.Connection.Cycles.All(face => face.Count == 3));
            IsClosedUnitMesh(mesh, counts, faceCount);
        }

        public static void IsTriangulationOf(Polyhedron3D mesh, Polyhedron3D triangles, SphereMeshCounts counts, bool planar = true) {
            int diagonalCount = mesh.Faces.Sum(face => face.Count - 3);

            IsTriangular(triangles, counts, mesh.Faces.Count + diagonalCount);
            Assert.IsTrue(mesh.Vertex.SequenceEqual(triangles.Vertex));
            Assert.AreEqual(diagonalCount, triangles.Edges - mesh.Edges);
            if (planar) {
                Assert.IsTrue(ddouble.Abs(mesh.Area - triangles.Area) < 1e-28);
                Assert.IsTrue(ddouble.Abs(mesh.Volume - triangles.Volume) < 1e-28);
            }
        }

        public static void IsClosedUnitMesh(Polyhedron3D mesh, SphereMeshCounts counts, int faceCount, bool planar = true) {
            Assert.AreEqual(faceCount, counts.PolygonCount);
            Assert.AreEqual(mesh.Faces.Count, counts.PolygonCount);
            Assert.AreEqual(mesh.Vertices, counts.VertexCount);
            Assert.AreEqual(mesh.Edges, counts.EdgeCount);
            Assert.AreEqual(mesh.Faces.Count(face => face.Count == 3), counts.TriangleCount);
            Assert.AreEqual(mesh.Faces.Count(face => face.Count == 4), counts.QuadrilateralCount);
            Assert.AreEqual(mesh.Faces.Count(face => face.Count == 5), counts.PentagonCount);
            Assert.AreEqual(mesh.Faces.Count(face => face.Count == 6), counts.HexagonCount);
            Assert.AreEqual(mesh.Faces.Count(face => face.Count >= 7), counts.OtherPolygonCount);
            Assert.AreEqual(mesh.Vertices, mesh.Vertex.Distinct().Count());
            foreach (Vector3D vertex in mesh.Vertex) {
                Assert.IsTrue(ddouble.Abs(vertex.Norm - 1) < 1e-29, $"Vertex {vertex} is off the unit sphere.");
            }

            HashSet<(int, int)> directedEdges = [];
            foreach (Cycle face in mesh.Connection.Cycles) {
                Vector3D a = mesh.Vertex[face[0]], b = mesh.Vertex[face[1]], c = mesh.Vertex[face[2]];
                Vector3D normal = Vector3D.Cross(b - a, c - a);
                Assert.IsTrue(Vector3D.Dot(normal, a) > 0, $"Face {face} is degenerate or faces inward.");
                if (planar && face.Count > 3) {
                    Vector3D unitNormal = normal.Normal;
                    for (int i = 3; i < face.Count; i++) {
                        Assert.IsTrue(ddouble.Abs(Vector3D.Dot(unitNormal, mesh.Vertex[face[i]] - a)) < 1e-29);
                    }
                }

                foreach ((int from, int to) in face.Edge) {
                    Assert.IsTrue(directedEdges.Add((from, to)), $"Directed edge {from} → {to} is repeated.");
                }
            }

            Assert.IsTrue(directedEdges.All(edge => directedEdges.Contains((edge.Item2, edge.Item1))));
            Assert.AreEqual(directedEdges.Count, 2 * mesh.Edges);
            Assert.AreEqual(2L, mesh.Vertices - mesh.Edges + faceCount);
            Assert.IsTrue(mesh.Area > 0 && mesh.Volume > 0);
        }
    }
}
