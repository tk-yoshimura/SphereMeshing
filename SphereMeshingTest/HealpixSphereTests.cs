using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class HealpixSphereTests {
        [TestMethod()]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(5)]
        public void PixelCornersAreSharedAcrossFacetsAndPoles(int divisions) {
            int quadrilateralCount = 12 * divisions * divisions;
            SphereMeshCounts counts = HealpixSphere.EstimateCounts(divisions);
            Polyhedron3D mesh = HealpixSphere.Create(divisions);

            Assert.IsFalse(HealpixSphere.GuaranteesPlanarPolygons);
            Assert.AreEqual(quadrilateralCount, counts.QuadrilateralCount);
            Assert.AreEqual(1, mesh.Vertex.Count(v => v.Z == 1));
            Assert.AreEqual(1, mesh.Vertex.Count(v => v.Z == -1));
            SphereMeshAssert.IsClosedUnitMesh(mesh, counts, quadrilateralCount, planar: false);
            SphereMeshAssert.IsTriangulationOf(mesh, HealpixSphere.Create(divisions, triangulate: true),
                HealpixSphere.EstimateCounts(divisions, triangulate: true), planar: false);
        }

        [TestMethod()]
        public void InverseProjectionPlacesTransitionAndPolarCorners() {
            Polyhedron3D mesh = HealpixSphere.Create(divisions: 2);
            Vector3D transition = new(ddouble.Sqrt(5d) / 3d, 0, (ddouble)2 / 3d);
            Vector3D polar = new(ddouble.Sqrt(23d) / 12d, 0, (ddouble)11 / 12d);

            Assert.IsTrue(mesh.Vertex.Any(v => (v - transition).Norm < 1e-29));
            Assert.IsTrue(mesh.Vertex.Any(v => (v - polar).Norm < 1e-29));
            Assert.AreEqual(4, mesh.Vertex.Count(v => ddouble.Abs(v.Z - polar.Z) < 1e-29));
        }

        [TestMethod()]
        [DataRow(0)]
        [DataRow(int.MaxValue)]
        public void InvalidDivisionCountIsRejected(int divisions) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => HealpixSphere.EstimateCounts(divisions));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => HealpixSphere.EstimateCounts(divisions, triangulate: true));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => HealpixSphere.Create(divisions));
        }
    }
}
