using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

internal static class FibonacciLattice {
    internal static (Vector3D[] Vertices, (int A, int B, int C)[] Triangles) Create(int vertexCount, int faceCount) {
        Vector3D[] vertices = CreateSites(vertexCount);
        return (vertices, SphericalConvexHull.Create(vertices, faceCount));
    }

    internal static Vector3D[] CreateSites(int vertexCount) {
        ddouble goldenAngleOverPi = 3d - ddouble.Sqrt(5d);
        Vector3D[] vertices = new Vector3D[vertexCount];
        for (int i = 0; i < vertexCount; i++) {
            ddouble z = 1d - (2d * i + 1d) / (ddouble)vertexCount;
            ddouble radius = ddouble.Sqrt((1d - z) * (1d + z));
            (ddouble sin, ddouble cos) = ddouble.SinCosPi(goldenAngleOverPi * i);
            vertices[i] = new Vector3D(radius * cos, radius * sin, z).Normal;
        }

        return vertices;
    }
}
