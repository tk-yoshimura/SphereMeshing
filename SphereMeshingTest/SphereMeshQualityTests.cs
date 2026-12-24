using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class SphereMeshQualityTests {
        [TestMethod()]
        public void UnitOctahedronMatchesAnalyticalMeasurements() {
            SphereMeshMetrics metrics = SphereMeshQuality.Measure(Polyhedron3D.Octahedron);
            ddouble minimumRadius = 1d / ddouble.Sqrt(3d);

            AssertClose(4d * ddouble.Sqrt(3d), metrics.SurfaceArea);
            AssertClose((ddouble)4 / 3d, metrics.Volume);
            AssertClose(ddouble.Cbrt(ddouble.Pi) / ddouble.Sqrt(3d), metrics.Sphericity);
            AssertClose(minimumRadius, metrics.MinimumRadius);
            AssertClose(1d, metrics.MaximumRadius);
            AssertClose(1d - minimumRadius, metrics.RadialRange);
            AssertClose(1d - minimumRadius, metrics.MaximumRadialError);
            AssertClose(0d, metrics.FaceAreaCoefficientOfVariation);
        }

        [TestMethod()]
        public void SphereHasUnitSphericityFromItsAreaAndVolume() {
            ddouble area = 4d * ddouble.Pi, volume = area / 3d;
            AssertClose(1d, SphereMeshQuality.Sphericity(area, volume));
        }

        [TestMethod()]
        public void TranslatedScaledMeshUsesTheSpecifiedReferenceSphere() {
            Vector3D center = (7, -5, 3);
            Polyhedron3D mesh = 3d * Polyhedron3D.Octahedron + center;
            SphereMeshMetrics baseline = SphereMeshQuality.Measure(Polyhedron3D.Octahedron);
            SphereMeshMetrics metrics = SphereMeshQuality.Measure(mesh, new Sphere3D(center, 3d));

            AssertClose(baseline.Sphericity, metrics.Sphericity);
            AssertClose(9d * baseline.SurfaceArea, metrics.SurfaceArea);
            AssertClose(27d * baseline.Volume, metrics.Volume);
            AssertClose(3d * baseline.MinimumRadius, metrics.MinimumRadius);
            AssertClose(3d, metrics.MaximumRadius);
            AssertClose(3d * baseline.MaximumRadialError, metrics.MaximumRadialError);
        }

        [TestMethod()]
        public void OffCenterReferenceFindsClosestEdgeOrVertex() {
            Polyhedron3D mesh = Polyhedron3D.Octahedron;
            SphereMeshMetrics edge = SphereMeshQuality.Measure(mesh, new Sphere3D((1, 1, 0), 1d));
            SphereMeshMetrics vertex = SphereMeshQuality.Measure(mesh, new Sphere3D((2, 0, 0), 1d));

            AssertClose(ddouble.Sqrt(0.5d), edge.MinimumRadius);
            AssertClose(ddouble.Sqrt(5d), edge.MaximumRadius);
            AssertClose(1d, vertex.MinimumRadius);
            AssertClose(3d, vertex.MaximumRadius);
            AssertClose(2d, vertex.MaximumRadialError);
            AssertClose(edge.Sphericity, vertex.Sphericity);
        }

        [TestMethod()]
        public void RefinementImprovesIcosahedralSphericityAndSurfaceError() {
            SphereMeshMetrics coarse = SphereMeshQuality.Measure(IcosahedralSphere.Create(1));
            SphereMeshMetrics fine = SphereMeshQuality.Measure(IcosahedralSphere.Create(5));

            Assert.IsTrue(fine.Sphericity > coarse.Sphericity && fine.Sphericity < 1d);
            Assert.IsTrue(fine.MaximumRadialError < coarse.MaximumRadialError);
            Assert.IsTrue(fine.FaceAreaCoefficientOfVariation > 0d);
        }

        [TestMethod()]
        public void WarpedPolygonsUseTheSameSurfaceAsTheirCanonicalTriangleFan() {
            Polyhedron3D mesh = GoldbergSphere.Create(2, 1);
            List<Cycle> triangles = [];
            foreach (Cycle face in mesh.Connection.Cycles) {
                for (int i = 1; i < face.Count - 1; i++) {
                    triangles.Add(new Cycle(face[0], face[i], face[i + 1]));
                }
            }
            Polyhedron3D fanMesh = new(new Connection(mesh.Vertices, triangles.ToArray()), mesh.Vertex);
            SphereMeshMetrics polygons = SphereMeshQuality.Measure(mesh);
            SphereMeshMetrics fan = SphereMeshQuality.Measure(fanMesh);

            AssertClose(fan.SurfaceArea, polygons.SurfaceArea);
            AssertClose(fan.Volume, polygons.Volume);
            AssertClose(fan.Sphericity, polygons.Sphericity);
            AssertClose(fan.MinimumRadius, polygons.MinimumRadius);
        }

        [TestMethod()]
        public void InvalidInputsAreRejected() {
            Polyhedron3D mesh = Polyhedron3D.Octahedron;
            Polyhedron3D open = new(new Connection(4, new Cycle(0, 1, 2), new Cycle(2, 1, 3)),
                (1, 0, 0), (0, 1, 0), (0, 0, 1), (-1, 0, 0));

            Assert.ThrowsExactly<ArgumentNullException>(() => SphereMeshQuality.Measure(null!));
            Assert.ThrowsExactly<ArgumentException>(() => SphereMeshQuality.Measure(0d * mesh));
            Assert.ThrowsExactly<ArgumentException>(() => SphereMeshQuality.Measure(open));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SphereMeshQuality.Measure(mesh, new Sphere3D(Vector3D.Zero, 0d)));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SphereMeshQuality.Sphericity(0d, 1d));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SphereMeshQuality.Sphericity(1d, ddouble.NaN));
        }

        private static void AssertClose(ddouble expected, ddouble actual) {
            Assert.IsTrue(ddouble.Abs(expected - actual) < 1e-28, $"Expected {expected}, got {actual}.");
        }
    }
}
