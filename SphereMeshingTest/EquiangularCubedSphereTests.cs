using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class EquiangularCubedSphereTests {
        [TestMethod()]
        [DataRow(1)]
        [DataRow(3)]
        [DataRow(6)]
        public void CubeFacesShareEdgesInBothFaceModes(int divisions) {
            int quadrilateralCount = 6 * divisions * divisions;
            SphereMeshCounts counts = EquiangularCubedSphere.EstimateCounts(divisions);
            Polyhedron3D mesh = EquiangularCubedSphere.Create(divisions);

            Assert.IsFalse(EquiangularCubedSphere.GuaranteesPlanarPolygons);
            Assert.AreEqual(quadrilateralCount, counts.QuadrilateralCount);
            SphereMeshAssert.IsClosedUnitMesh(mesh, counts, quadrilateralCount, planar: divisions == 1);
            SphereMeshAssert.IsTriangulationOf(mesh, EquiangularCubedSphere.Create(divisions, triangulate: true),
                EquiangularCubedSphere.EstimateCounts(divisions, triangulate: true), planar: divisions == 1);
        }

        [TestMethod()]
        [DataRow(4)]
        [DataRow(6)]
        public void FaceMidlineUsesEqualCentralAngles(int divisions) {
            Polyhedron3D mesh = EquiangularCubedSphere.Create(divisions);
            Vector3D[] midline = mesh.Vertex
                .Where(v => v.Z == 0 && v.X > 0 && v.X >= ddouble.Abs(v.Y))
                .OrderBy(v => v.Y).ToArray();

            Assert.AreEqual(divisions + 1, midline.Length);
            ddouble expectedStep = (ddouble)1 / (2 * divisions);
            for (int i = 1; i < midline.Length; i++) {
                Assert.IsTrue(ddouble.Abs(Vector3D.AnglePi(midline[i - 1], midline[i]) - expectedStep) < 1e-28);
            }
        }

        [TestMethod()]
        [DataRow(0)]
        [DataRow(int.MaxValue)]
        public void InvalidDivisionCountIsRejected(int divisions) {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => EquiangularCubedSphere.EstimateCounts(divisions));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => EquiangularCubedSphere.EstimateCounts(divisions, triangulate: true));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => EquiangularCubedSphere.Create(divisions));
        }
    }
}
