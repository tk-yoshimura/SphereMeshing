using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class UvSphereTests {
        [TestMethod()]
        [DataRow(3, 2)]
        [DataRow(7, 5)]
        [DataRow(24, 12)]
        public void RingsAndPolesAreShared(int longitude, int latitude) {
            Assert.IsTrue(UvSphere.GuaranteesPlanarPolygons);
            SphereMeshCounts counts = UvSphere.EstimateCounts(longitude, latitude);
            Polyhedron3D mesh = UvSphere.Create(longitude, latitude);

            Assert.AreEqual(longitude * (latitude - 1) + 2, mesh.Vertices);
            Assert.AreEqual(2 * longitude, mesh.Connection.Cycles.Count(face => face.Count == 3));
            Assert.AreEqual(longitude * (latitude - 2), mesh.Connection.Cycles.Count(face => face.Count == 4));
            Assert.AreEqual(1, mesh.Vertex.Count(vertex => vertex.Z == 1));
            Assert.AreEqual(1, mesh.Vertex.Count(vertex => vertex.Z == -1));
            SphereMeshAssert.IsClosedUnitMesh(mesh, counts, longitude * latitude);
        }

        [TestMethod()]
        public void EstimatesSupportEdgeCountsAboveIntMaxValue() {
            const int longitude = 3;
            int latitude = Array.MaxLength / longitude;
            SphereMeshCounts counts = UvSphere.EstimateCounts(longitude, latitude);

            Assert.AreEqual(longitude * latitude, counts.PolygonCount);
            Assert.AreEqual(longitude * (latitude - 1) + 2, counts.VertexCount);
            Assert.AreEqual(longitude * (2L * latitude - 1), counts.EdgeCount);
            Assert.IsTrue(counts.EdgeCount > int.MaxValue);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UvSphere.EstimateCounts(longitude, latitude + 1));
        }

        [TestMethod()]
        [DataRow(3, 2)]
        [DataRow(7, 5)]
        [DataRow(24, 12)]
        public void BandsCanBeTriangulated(int longitude, int latitude) {
            SphereMeshCounts counts = UvSphere.EstimateCounts(longitude, latitude, triangulate: true);
            SphereMeshAssert.IsTriangulationOf(UvSphere.Create(longitude, latitude),
                UvSphere.Create(longitude, latitude, triangulate: true), counts);
        }

        [TestMethod()]
        public void TriangulatedEstimateChecksItsOwnFaceLimit() {
            const int longitude = 3;
            int latitude = Array.MaxLength / (2 * longitude) + 1;
            SphereMeshCounts counts = UvSphere.EstimateCounts(longitude, latitude, triangulate: true);

            Assert.AreEqual(2 * longitude * (latitude - 1), counts.PolygonCount);
            Assert.AreEqual(0, counts.QuadrilateralCount);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UvSphere.EstimateCounts(longitude, latitude + 1, triangulate: true));
        }

        [TestMethod()]
        [DataRow(2, 3)]
        [DataRow(3, 1)]
        [DataRow(int.MaxValue, 2)]
        public void InvalidSegmentCountsAreRejected(int longitude, int latitude) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UvSphere.EstimateCounts(longitude, latitude));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UvSphere.Create(longitude, latitude));
        }
    }
}
