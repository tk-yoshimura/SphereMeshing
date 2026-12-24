using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class GoldbergSphere {
    /// <summary>Whether the polygon faces are guaranteed to be planar before triangulation.</summary>
    public static bool GuaranteesPlanarPolygons => false;

    /// <summary>Returns the mesh element counts without generating the mesh.</summary>
    /// <param name="h">Number of steps along the first lattice direction.</param>
    /// <param name="k">Number of steps along the lattice direction 60 degrees from the first.</param>
    /// <param name="triangulate">Whether to split each polygon into triangles.</param>
    public static SphereMeshCounts EstimateCounts(int h, int k = 0, bool triangulate = false) =>
        CountsFor(TriangulationNumber(h, k, triangulate), triangulate);

    /// <summary>Creates the spherical dual of an icosahedron subdivided in a triangular lattice.</summary>
    /// <remarks>Dual vertices are normalized triangle centroids. The resulting hexagons can be nonplanar.</remarks>
    /// <param name="h">Number of steps along the first lattice direction.</param>
    /// <param name="k">Number of steps along the lattice direction 60 degrees from the first.</param>
    /// <param name="triangulate">Whether to split each polygon into triangles without adding vertices.</param>
    public static Polyhedron3D Create(int h, int k = 0, bool triangulate = false) {
        int triangulationNumber = TriangulationNumber(h, k, triangulate);
        SphereMeshCounts counts = CountsFor(triangulationNumber, triangulate);
        (List<Vector3D> latticeVertices, List<(int A, int B, int C)> triangles) = IcosahedralLattice.Create(h, k, triangulationNumber);

        Vector3D[] vertices = new Vector3D[counts.VertexCount];
        for (int i = 0; i < triangles.Count; i++) {
            (int a, int b, int c) = triangles[i];
            vertices[i] = (latticeVertices[a] + latticeVertices[b] + latticeVertices[c]).Normal;
        }

        Cycle[] faces = TriangleMeshDual.CreateFaces(latticeVertices.Count, triangles, counts.PolygonCount, triangulate);
        return new Polyhedron3D(new Connection(vertices.Length, faces), vertices);
    }

    private static int TriangulationNumber(int h, int k, bool triangulate) {
        ArgumentOutOfRangeException.ThrowIfNegative(h);
        ArgumentOutOfRangeException.ThrowIfNegative(k);
        if (h == 0 && k == 0) {
            throw new ArgumentOutOfRangeException(nameof(h), "At least one lattice step count must be positive.");
        }

        ulong a = (ulong)h, b = (ulong)k;
        ulong t = a * a + a * b + b * b;
        ulong limit = triangulate ? ((ulong)Array.MaxLength + 4) / 40 : (ulong)Array.MaxLength / 20;
        if (t > limit) {
            throw new ArgumentOutOfRangeException(h >= k ? nameof(h) : nameof(k), "The lattice has too many faces or vertices.");
        }
        return checked((int)t);
    }

    private static SphereMeshCounts CountsFor(int triangulationNumber, bool triangulate) => triangulate
        ? new SphereMeshCounts(checked((int)(40L * triangulationNumber - 4)))
        : new SphereMeshCounts(triangleCount: 0, pentagonCount: 12, hexagonCount: 10 * (triangulationNumber - 1));
}
