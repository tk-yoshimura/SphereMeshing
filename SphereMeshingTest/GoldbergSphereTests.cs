using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class GoldbergSphereTests {
        [TestMethod()]
        [DataRow(1, 0, 1)]
        [DataRow(0, 2, 4)]
        [DataRow(1, 1, 3)]
        [DataRow(2, 1, 7)]
        [DataRow(3, 3, 27)]
        [DataRow(4, 2, 28)]
        public void RetainsGoldbergFacesOrTriangulatesThem(int h, int k, int triangulationNumber) {
            SphereMeshCounts counts = GoldbergSphere.EstimateCounts(h, k);
            Polyhedron3D mesh = GoldbergSphere.Create(h, k);
            bool planar = triangulationNumber == 1;

            Assert.IsFalse(GoldbergSphere.GuaranteesPlanarPolygons);
            Assert.AreEqual(12, counts.PentagonCount);
            Assert.AreEqual(10 * (triangulationNumber - 1), counts.HexagonCount);
            Assert.AreEqual(20 * triangulationNumber, mesh.Vertices);
            Assert.AreEqual(30L * triangulationNumber, mesh.Edges);
            Assert.IsTrue(mesh.Faces.SelectMany(face => face).GroupBy(index => index).All(group => group.Count() == 3));
            SphereMeshAssert.IsClosedUnitMesh(mesh, counts, 10 * triangulationNumber + 2, planar);

            SphereMeshCounts triangles = GoldbergSphere.EstimateCounts(h, k, triangulate: true);
            Assert.AreEqual(40 * triangulationNumber - 4, triangles.TriangleCount);
            SphereMeshAssert.IsTriangulationOf(mesh, GoldbergSphere.Create(h, k, triangulate: true), triangles, planar);
        }

        [TestMethod()]
        public void SwappingUnequalLatticeStepsMirrorsTheMesh() {
            Polyhedron3D first = GoldbergSphere.Create(2, 1);
            Polyhedron3D second = GoldbergSphere.Create(1, 2);

            Assert.IsTrue(first.FaceFlatness.Any(flatness => flatness > 1e-29));
            Assert.IsTrue(first.Vertex.Any(v => second.Vertex.All(w => (v - w).Norm > 1e-29)));
            foreach (Vector3D vertex in first.Vertex) {
                Vector3D mirror = new(-vertex.X, vertex.Y, vertex.Z);
                Assert.IsTrue(second.Vertex.Any(v => (v - mirror).Norm < 1e-29));
            }
        }

        [TestMethod()]
        public void PolygonEstimateChecksVertexLimitBeforeNarrowing() {
            int h = (int)Math.Sqrt(Array.MaxLength / 20);
            int triangulationNumber = h * h;
            SphereMeshCounts counts = GoldbergSphere.EstimateCounts(h);

            Assert.AreEqual(20 * triangulationNumber, counts.VertexCount);
            Assert.AreEqual(30L * triangulationNumber, counts.EdgeCount);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GoldbergSphere.EstimateCounts(h + 1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GoldbergSphere.EstimateCounts(h, triangulate: true));
        }

        [TestMethod()]
        [DataRow(-1, 1)]
        [DataRow(1, -1)]
        [DataRow(0, 0)]
        [DataRow(int.MaxValue, int.MaxValue)]
        public void InvalidLatticeStepsAreRejected(int h, int k) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GoldbergSphere.EstimateCounts(h, k));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GoldbergSphere.EstimateCounts(h, k, triangulate: true));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GoldbergSphere.Create(h, k));
        }
    }
}
