using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class OctahedralSphereTests {
        [TestMethod()]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(5)]
        public void OctahedronFacesShareEdges(int divisions) {
            SphereMeshCounts counts = OctahedralSphere.EstimateCounts(divisions);
            SphereMeshAssert.IsTriangular(OctahedralSphere.Create(divisions), counts, 8 * divisions * divisions);
        }

        [TestMethod()]
        public void InvalidDivisionCountIsRejected() {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => OctahedralSphere.EstimateCounts(-1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => OctahedralSphere.Create(-1));
        }
    }
}
