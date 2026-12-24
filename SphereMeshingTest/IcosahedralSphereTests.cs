using SphereMeshing;

namespace SphereMeshingTest {
    [TestClass()]
    public class IcosahedralSphereTests {
        [TestMethod()]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(5)]
        public void IcosahedronFacesShareEdges(int divisions) {
            SphereMeshCounts counts = IcosahedralSphere.EstimateCounts(divisions);
            SphereMeshAssert.IsTriangular(IcosahedralSphere.Create(divisions), counts, 20 * divisions * divisions);
        }

        [TestMethod()]
        public void EstimateChecksSubdivisionLimitBeforeNarrowing() {
            int divisions = (int)Math.Sqrt(Array.MaxLength / 20);
            SphereMeshCounts counts = IcosahedralSphere.EstimateCounts(divisions);
            long expectedFaces = 20L * divisions * divisions;

            Assert.AreEqual(expectedFaces, counts.PolygonCount);
            Assert.AreEqual(expectedFaces * 3 / 2, counts.EdgeCount);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => IcosahedralSphere.EstimateCounts(divisions + 1));
        }

        [TestMethod()]
        public void InvalidDivisionCountIsRejected() {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => IcosahedralSphere.EstimateCounts(int.MaxValue));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => IcosahedralSphere.Create(int.MaxValue));
        }
    }
}
