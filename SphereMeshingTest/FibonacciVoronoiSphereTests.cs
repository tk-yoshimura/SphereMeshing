using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class FibonacciVoronoiSphereTests {
        [TestMethod()]
        [DataRow(4, 0)]
        [DataRow(5, 0)]
        [DataRow(31, 6)]
        [DataRow(128, 14)]
        [DataRow(257, 36)]
        public void PreservesOneCellPerSiteOrTriangulatesIt(int siteCount, int otherPolygonCount) {
            SphereMeshCounts counts = FibonacciVoronoiSphere.EstimateCounts(siteCount);
            Polyhedron3D mesh = FibonacciVoronoiSphere.Create(siteCount);

            Assert.IsFalse(FibonacciVoronoiSphere.GuaranteesPlanarPolygons);
            Assert.AreEqual(2 * siteCount - 4, counts.VertexCount);
            Assert.AreEqual(3L * siteCount - 6, counts.EdgeCount);
            Assert.AreEqual(otherPolygonCount, counts.OtherPolygonCount);
            SphereMeshAssert.IsClosedUnitMesh(mesh, counts, siteCount, planar: siteCount == 4);

            SphereMeshCounts triangles = FibonacciVoronoiSphere.EstimateCounts(siteCount, triangulate: true);
            Assert.AreEqual(4 * siteCount - 12, triangles.TriangleCount);
            SphereMeshAssert.IsTriangulationOf(mesh, FibonacciVoronoiSphere.Create(siteCount, triangulate: true),
                triangles, planar: siteCount == 4);
        }

        [TestMethod()]
        public void CellCornersAreEquidistantFromThreeNearestSites() {
            const int siteCount = 31;
            IReadOnlyList<Vector3D> sites = FibonacciSphere.Create(siteCount).Vertex;
            Polyhedron3D mesh = FibonacciVoronoiSphere.Create(siteCount);
            HashSet<int> assignedSites = [];

            foreach (Cycle cell in mesh.Faces) {
                Vector3D center = cell.Select(index => mesh.Vertex[index]).Aggregate(Vector3D.Zero, (sum, v) => sum + v);
                int site = Enumerable.Range(0, siteCount).MaxBy(i => Vector3D.Dot(center, sites[i]));
                Assert.IsTrue(assignedSites.Add(site));

                foreach (int index in cell) {
                    Vector3D corner = mesh.Vertex[index];
                    ddouble nearest = Vector3D.Dot(corner, sites[site]);
                    int ties = 0;
                    foreach (Vector3D candidate in sites) {
                        ddouble difference = Vector3D.Dot(corner, candidate) - nearest;
                        Assert.IsTrue(difference < 1e-28);
                        if (ddouble.Abs(difference) < 1e-28) {
                            ties++;
                        }
                    }
                    Assert.AreEqual(3, ties);
                }
            }
            Assert.AreEqual(siteCount, assignedSites.Count);
        }

        [TestMethod()]
        public void TriangulatedEstimateChecksFaceLimit() {
            int siteCount = (int)((Array.MaxLength + 12L) / 4);
            SphereMeshCounts counts = FibonacciVoronoiSphere.EstimateCounts(siteCount, triangulate: true);

            Assert.AreEqual(2 * siteCount - 4, counts.VertexCount);
            Assert.AreEqual(4L * siteCount - 12, counts.TriangleCount);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciVoronoiSphere.EstimateCounts(siteCount + 1, triangulate: true));
        }

        [TestMethod()]
        [DataRow(3)]
        [DataRow(int.MaxValue)]
        public void InvalidSiteCountsAreRejected(int siteCount) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciVoronoiSphere.EstimateCounts(siteCount));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciVoronoiSphere.EstimateCounts(siteCount, triangulate: true));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciVoronoiSphere.Create(siteCount));
        }
    }
}
