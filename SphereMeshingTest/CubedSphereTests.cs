using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class CubedSphereTests {
        [TestMethod()]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(5)]
        public void AllCellsArePreservedAsQuadrilateralsByDefault(int divisions) {
            int quadrilateralCount = 6 * divisions * divisions;
            SphereMeshCounts counts = CubedSphere.EstimateCounts(divisions);
            Polyhedron3D mesh = CubedSphere.Create(divisions);
            bool planar = divisions == 1;

            Assert.IsFalse(CubedSphere.GuaranteesPlanarPolygons);
            Assert.AreEqual(counts, CubedSphere.EstimateCounts(divisions, triangulate: false));
            Assert.AreEqual(0, counts.TriangleCount);
            Assert.AreEqual(quadrilateralCount, counts.QuadrilateralCount);
            Assert.AreEqual(!planar, mesh.FaceFlatness.Any(flatness => flatness > 1e-29));
            SphereMeshAssert.IsClosedUnitMesh(mesh, counts, quadrilateralCount, planar);
            SphereMeshAssert.IsTriangulationOf(mesh, CubedSphere.Create(divisions, triangulate: true),
                CubedSphere.EstimateCounts(divisions, triangulate: true), planar);
        }

        [TestMethod()]
        public void QuadrilateralEstimateAllowsMoreDivisionsThanTriangulatedEstimate() {
            int divisions = (int)Math.Sqrt((Array.MaxLength - 2) / 6);
            int quadrilateralCount = 6 * divisions * divisions;
            SphereMeshCounts counts = CubedSphere.EstimateCounts(divisions);

            Assert.AreEqual(quadrilateralCount, counts.QuadrilateralCount);
            Assert.AreEqual(quadrilateralCount + 2, counts.VertexCount);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CubedSphere.EstimateCounts(divisions + 1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CubedSphere.EstimateCounts(divisions, triangulate: true));
        }

        [TestMethod()]
        [DataRow(0)]
        [DataRow(int.MaxValue)]
        public void InvalidDivisionCountIsRejected(int divisions) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CubedSphere.EstimateCounts(divisions));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CubedSphere.EstimateCounts(divisions, triangulate: true));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CubedSphere.Create(divisions));
        }
    }
}
