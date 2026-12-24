using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class TetrahedralSphereTests {
        [TestMethod()]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(8)]
        public void TetrahedronFacesShareEdges(int divisions) {
            SphereMeshCounts counts = TetrahedralSphere.EstimateCounts(divisions);
            SphereMeshAssert.IsTriangular(TetrahedralSphere.Create(divisions), counts, 4 * divisions * divisions);
        }

        [TestMethod()]
        public void InvalidDivisionCountIsRejected() {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TetrahedralSphere.EstimateCounts(0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TetrahedralSphere.Create(0));
        }
    }
}
