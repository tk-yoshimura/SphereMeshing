using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

internal static class LatitudeLongitudeMesh {
    internal static SphereMeshCounts EstimateCounts(int longitudeSegments, int latitudeSegments, bool triangulate) {
        ArgumentOutOfRangeException.ThrowIfLessThan(longitudeSegments, 3);
        ArgumentOutOfRangeException.ThrowIfLessThan(latitudeSegments, 2);
        long triangleCount = 2L * longitudeSegments;
        long quadrilateralCount = (long)(latitudeSegments - 2) * longitudeSegments;
        if (triangulate) {
            triangleCount += 2 * quadrilateralCount;
            quadrilateralCount = 0;
        }
        if (triangleCount + quadrilateralCount > Array.MaxLength) {
            throw new ArgumentOutOfRangeException(nameof(latitudeSegments), "The mesh has too many faces.");
        }

        return new SphereMeshCounts(checked((int)triangleCount), checked((int)quadrilateralCount));
    }

    internal static Polyhedron3D Create(
        int longitudeSegments, int latitudeSegments, bool triangulate,
        Func<ddouble, (ddouble Radius, ddouble Height)> sampleLatitude) {
        SphereMeshCounts counts = EstimateCounts(longitudeSegments, latitudeSegments, triangulate);
        int ringCount = latitudeSegments - 1;
        Vector3D[] vertices = new Vector3D[counts.VertexCount];
        vertices[0] = (0, 0, 1);
        vertices[^1] = (0, 0, -1);

        (ddouble Sin, ddouble Cos)[] longitudes = new (ddouble Sin, ddouble Cos)[longitudeSegments];
        for (int column = 0; column < longitudeSegments; column++) {
            longitudes[column] = ddouble.SinCosPi(2d * (ddouble)column / longitudeSegments);
        }

        for (int row = 1; row <= ringCount; row++) {
            (ddouble xy, ddouble z) = sampleLatitude((ddouble)row / latitudeSegments);
            int start = 1 + (row - 1) * longitudeSegments;
            for (int column = 0; column < longitudeSegments; column++) {
                (ddouble sin, ddouble cos) = longitudes[column];
                vertices[start + column] = new Vector3D(xy * cos, xy * sin, z).Normal;
            }
        }

        List<Cycle> faces = new(counts.PolygonCount);
        for (int column = 0; column < longitudeSegments; column++) {
            int current = 1 + column, next = 1 + (column + 1) % longitudeSegments;
            faces.Add(new Cycle(0, current, next));
            for (int row = 1; row < ringCount; row++) {
                int lowerCurrent = current + longitudeSegments, lowerNext = next + longitudeSegments;
                QuadrilateralFace.Add(faces, current, lowerCurrent, lowerNext, next, triangulate);
                current = lowerCurrent;
                next = lowerNext;
            }
            faces.Add(new Cycle(current, vertices.Length - 1, next));
        }

        return new Polyhedron3D(new Connection(vertices.Length, faces.ToArray()), vertices);
    }
}
