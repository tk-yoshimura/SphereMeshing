using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class FibonacciSphereTests {
        [TestMethod()]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(31)]
        [DataRow(128)]
        [DataRow(257)]
        public void HullUsesEveryLatticePoint(int vertexCount) {
            SphereMeshCounts counts = FibonacciSphere.EstimateCounts(vertexCount);
            Polyhedron3D mesh = FibonacciSphere.Create(vertexCount);

            Assert.AreEqual(vertexCount, mesh.Vertices);
            for (int i = 0; i < vertexCount; i++) {
                ddouble height = 1d - (2d * i + 1d) / (ddouble)vertexCount;
                Assert.IsTrue(ddouble.Abs(mesh.Vertex[i].Z - height) < 1e-29);
            }
            SphereMeshAssert.IsTriangular(mesh, counts, 2 * vertexCount - 4);

            foreach ((Plane3D plane, bool _) in mesh.Planes) {
                foreach (Vector3D vertex in mesh.Vertex) {
                    Assert.IsTrue(Vector3D.Dot(plane.Normal, vertex) + plane.D < 1e-29);
                }
            }
        }

        [TestMethod()]
        public void EstimateChecksVertexLimitBeforeNarrowing() {
            int vertexCount = Array.MaxLength / 2 + 2;
            SphereMeshCounts counts = FibonacciSphere.EstimateCounts(vertexCount);

            Assert.AreEqual(vertexCount, counts.VertexCount);
            Assert.AreEqual(2 * (vertexCount - 2), counts.PolygonCount);
            Assert.AreEqual(3L * (vertexCount - 2), counts.EdgeCount);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciSphere.EstimateCounts(vertexCount + 1));
        }

        [TestMethod()]
        [DataRow(3)]
        [DataRow(int.MaxValue)]
        public void InvalidVertexCountsAreRejected(int vertexCount) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciSphere.EstimateCounts(vertexCount));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciSphere.Create(vertexCount));
        }
    }
}
