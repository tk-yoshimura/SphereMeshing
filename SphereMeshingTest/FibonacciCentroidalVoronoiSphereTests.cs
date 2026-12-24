using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class FibonacciCentroidalVoronoiSphereTests {
        [TestMethod()]
        [DataRow(false)]
        [DataRow(true)]
        public void ZeroIterationsMatchTheUnrelaxedGrid(bool triangulate) {
            const int siteCount = 31;
            Polyhedron3D original = FibonacciVoronoiSphere.Create(siteCount, triangulate);
            Polyhedron3D relaxed = FibonacciCentroidalVoronoiSphere.Create(siteCount, iterations: 0, triangulate: triangulate);

            Assert.IsTrue(original.Vertex.SequenceEqual(relaxed.Vertex));
            Assert.IsTrue(original.Faces.SequenceEqual(relaxed.Faces));
            Assert.AreEqual(FibonacciVoronoiSphere.EstimateCounts(siteCount, triangulate),
                FibonacciCentroidalVoronoiSphere.EstimateCounts(siteCount, iterations: 0, triangulate: triangulate));
        }

        [TestMethod()]
        [DataRow(4, 1)]
        [DataRow(8, 64)]
        [DataRow(31, 5)]
        [DataRow(128, 10)]
        public void RetainsOneCellPerSiteAndTriangulatesWithoutNewVertices(int siteCount, int iterations) {
            Polyhedron3D mesh = FibonacciCentroidalVoronoiSphere.Create(siteCount, iterations);
            SphereMeshCounts counts = FibonacciCentroidalVoronoiSphere.EstimateCounts(siteCount, iterations);
            bool planar = siteCount == 4;

            Assert.IsFalse(FibonacciCentroidalVoronoiSphere.GuaranteesPlanarPolygons);
            Assert.AreEqual(2 * siteCount - 4, counts.VertexCount);
            SphereMeshAssert.IsClosedUnitMesh(mesh, counts, siteCount, planar);

            Polyhedron3D triangles = FibonacciCentroidalVoronoiSphere.Create(siteCount, iterations, triangulate: true);
            SphereMeshCounts triangleCounts = FibonacciCentroidalVoronoiSphere.EstimateCounts(siteCount, iterations, triangulate: true);
            Assert.AreEqual(4 * siteCount - 12, triangleCounts.TriangleCount);
            SphereMeshAssert.IsTriangulationOf(mesh, triangles, triangleCounts, planar);
        }

        [TestMethod()]
        public void LloydUpdatesUseSphericalAreaCentroidsAndDecreaseEnergy() {
            const int siteCount = 31;
            IReadOnlyList<Vector3D> initialSites = FibonacciSphere.Create(siteCount).Vertex;
            Polyhedron3D initial = FibonacciVoronoiSphere.Create(siteCount);
            Vector3D[] firstSites = initial.Faces.Select(face => AreaMoment(initial, face).Normal).ToArray();
            Polyhedron3D first = FibonacciCentroidalVoronoiSphere.Create(siteCount, iterations: 1);
            Vector3D[] secondSites = first.Faces.Select(face => AreaMoment(first, face).Normal).ToArray();
            Polyhedron3D second = FibonacciCentroidalVoronoiSphere.Create(siteCount, iterations: 2);

            AssertHasVoronoiCorners(first, firstSites);
            AssertHasVoronoiCorners(second, secondSites);
            Assert.IsTrue(Energy(first, firstSites) < Energy(initial, initialSites));
            Assert.IsTrue(Energy(second, secondSites) < Energy(first, firstSites));
        }

        [TestMethod()]
        public void OmittedIterationCountUsesTenUpdates() {
            Polyhedron3D mesh = FibonacciCentroidalVoronoiSphere.Create(12);
            Polyhedron3D explicitCount = FibonacciCentroidalVoronoiSphere.Create(12, iterations: 10);

            Assert.IsTrue(mesh.Vertex.SequenceEqual(explicitCount.Vertex));
            Assert.IsTrue(mesh.Faces.SequenceEqual(explicitCount.Faces));
        }

        [TestMethod()]
        [DataRow(3, 0)]
        [DataRow(31, -1)]
        [DataRow(int.MaxValue, 1)]
        public void InvalidArgumentsAreRejected(int siteCount, int iterations) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciCentroidalVoronoiSphere.EstimateCounts(siteCount, iterations));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciCentroidalVoronoiSphere.EstimateCounts(siteCount, iterations, triangulate: true));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FibonacciCentroidalVoronoiSphere.Create(siteCount, iterations));
        }

        private static void AssertHasVoronoiCorners(Polyhedron3D mesh, Vector3D[] sites) {
            foreach (Vector3D corner in mesh.Vertex) {
                ddouble[] scores = sites.Select(site => Vector3D.Dot(corner, site)).ToArray();
                ddouble nearest = scores.Max();
                Assert.AreEqual(3, scores.Count(score => nearest - score < 1e-27));
            }
        }

        private static ddouble Energy(Polyhedron3D mesh, IReadOnlyList<Vector3D> sites) {
            ddouble integral = 0d;
            foreach (Cycle face in mesh.Faces) {
                Vector3D moment = AreaMoment(mesh, face);
                integral += sites.Max(site => Vector3D.Dot(moment, site));
            }
            return 8d * ddouble.Pi - 2d * integral;
        }

        private static Vector3D AreaMoment(Polyhedron3D mesh, Cycle face) {
            Vector3D moment = Vector3D.Zero;
            foreach ((int from, int to) in face.Edge) {
                Vector3D a = mesh.Vertex[from], b = mesh.Vertex[to];
                moment += Vector3D.Angle(a, b) * Vector3D.Cross(a, b).Normal;
            }
            return moment / 2d;
        }
    }
}
