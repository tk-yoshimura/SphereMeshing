using DoubleDoubleGeometry;

namespace SphereMeshing;

internal static class QuadrilateralFace {
    internal static void Add(List<Cycle> faces, int a, int b, int c, int d, bool triangulate) {
        if (triangulate) {
            faces.Add(new Cycle(a, b, c));
            faces.Add(new Cycle(a, c, d));
        }
        else {
            faces.Add(new Cycle(a, b, c, d));
        }
    }
}
