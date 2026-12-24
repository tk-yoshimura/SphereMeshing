using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class EqualAreaUvSphereTests {
        [TestMethod()]
        [DataRow(3, 2)]
        [DataRow(7, 5)]
        [DataRow(24, 11)]
        public void RingHeightsAreEvenlySpaced(int longitude, int latitude) {
            Assert.IsTrue(EqualAreaUvSphere.GuaranteesPlanarPolygons);
            SphereMeshCounts counts = EqualAreaUvSphere.EstimateCounts(longitude, latitude);
            Polyhedron3D mesh = EqualAreaUvSphere.Create(longitude, latitude);

            Assert.AreEqual(longitude * (latitude - 1) + 2, mesh.Vertices);
            Assert.AreEqual(2 * longitude, mesh.Connection.Cycles.Count(face => face.Count == 3));
            Assert.AreEqual(longitude * (latitude - 2), mesh.Connection.Cycles.Count(face => face.Count == 4));
            Assert.AreEqual(1d, mesh.Vertex[0].Z);
            Assert.AreEqual(-1d, mesh.Vertex[^1].Z);
            for (int row = 1; row < latitude; row++) {
                ddouble height = 1d - 2d * row / (ddouble)latitude;
                for (int column = 0; column < longitude; column++) {
                    int index = 1 + (row - 1) * longitude + column;
                    Assert.IsTrue(ddouble.Abs(mesh.Vertex[index].Z - height) < 1e-29);
                }
            }
            SphereMeshAssert.IsClosedUnitMesh(mesh, counts, longitude * latitude);
        }

        [TestMethod()]
        [DataRow(3, 2)]
        [DataRow(7, 5)]
        public void BandsCanBeTriangulated(int longitude, int latitude) {
            SphereMeshCounts counts = EqualAreaUvSphere.EstimateCounts(longitude, latitude, triangulate: true);
            SphereMeshAssert.IsTriangulationOf(EqualAreaUvSphere.Create(longitude, latitude),
                EqualAreaUvSphere.Create(longitude, latitude, triangulate: true), counts);
        }

        [TestMethod()]
        [DataRow(2, 3)]
        [DataRow(3, 1)]
        [DataRow(3, int.MaxValue)]
        public void InvalidSegmentCountsAreRejected(int longitude, int latitude) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => EqualAreaUvSphere.EstimateCounts(longitude, latitude));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => EqualAreaUvSphere.Create(longitude, latitude));
        }
    }
}
