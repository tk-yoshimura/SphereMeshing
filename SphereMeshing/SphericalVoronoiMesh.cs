using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

internal static class SphericalVoronoiMesh {
    internal static Polyhedron3D Create(Vector3D[] sites, (int A, int B, int C)[] triangles, int faceCount, bool triangulate) {
        Vector3D[] vertices = CreateCorners(sites, triangles);
        Cycle[] faces = TriangleMeshDual.CreateFaces(sites.Length, triangles, faceCount, triangulate);
        return new Polyhedron3D(new Connection(vertices.Length, faces), vertices);
    }

    internal static Vector3D[] CreateCorners(Vector3D[] sites, (int A, int B, int C)[] triangles) {
        Vector3D[] vertices = new Vector3D[triangles.Length];
        for (int i = 0; i < triangles.Length; i++) {
            (int a, int b, int c) = triangles[i];
            // An outward hull normal is equidistant from the three nearest sites.
            vertices[i] = Vector3D.Cross(sites[b] - sites[a], sites[c] - sites[a]).Normal;
        }
        return vertices;
    }

    internal static SphereMeshCounts CountCells(int siteCount, (int A, int B, int C)[] triangles) {
        int[] faceSizes = new int[siteCount];
        foreach ((int a, int b, int c) in triangles) {
            faceSizes[a]++;
            faceSizes[b]++;
            faceSizes[c]++;
        }
        return SphereMeshCounts.FromFaceSizes(faceSizes);
    }

    internal static (int Vertices, int Faces) MeasureSize(int siteCount, bool triangulate) {
        ArgumentOutOfRangeException.ThrowIfLessThan(siteCount, 4);
        long vertexCount = 2L * siteCount - 4;
        long faceCount = triangulate ? 2 * vertexCount - 4 : siteCount;
        if (vertexCount > Array.MaxLength || faceCount > Array.MaxLength) {
            throw new ArgumentOutOfRangeException(nameof(siteCount), "The mesh has too many faces or vertices.");
        }
        return (checked((int)vertexCount), checked((int)faceCount));
    }
}
