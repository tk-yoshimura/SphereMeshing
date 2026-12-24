namespace SphereMeshing;

/// <summary>The exact element counts of a closed sphere mesh with triangular or quadrilateral faces.</summary>
public readonly record struct SphereMeshCounts {
    /// <summary>The number of shared vertices.</summary>
    public int VertexCount { get; }

    /// <summary>The number of undirected edges.</summary>
    public long EdgeCount { get; }

    /// <summary>The total number of faces.</summary>
    public int PolygonCount => checked(TriangleCount + QuadrilateralCount);

    /// <summary>The number of triangular faces.</summary>
    public int TriangleCount { get; }

    /// <summary>The number of quadrilateral faces.</summary>
    public int QuadrilateralCount { get; }

    internal SphereMeshCounts(int triangleCount, int quadrilateralCount = 0) {
        TriangleCount = triangleCount;
        QuadrilateralCount = quadrilateralCount;

        // Each edge belongs to two faces, and a sphere satisfies V - E + F = 2.
        EdgeCount = (3L * triangleCount + 4L * quadrilateralCount) / 2;
        VertexCount = checked((int)(2 + EdgeCount - PolygonCount));
    }

    internal static SphereMeshCounts ForTriangularSubdivision(int divisions, int seedTriangleCount) {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(divisions);
        long subdivisionsPerFace = (long)divisions * divisions;
        if (subdivisionsPerFace > Array.MaxLength / seedTriangleCount) {
            throw new ArgumentOutOfRangeException(nameof(divisions), "The mesh has too many faces.");
        }

        return new SphereMeshCounts(checked((int)(seedTriangleCount * subdivisionsPerFace)));
    }

    internal static SphereMeshCounts ForQuadrilateralSubdivision(int divisions, int seedQuadrilateralCount, bool triangulate) {
        if (triangulate) {
            return ForTriangularSubdivision(divisions, 2 * seedQuadrilateralCount);
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(divisions);
        long subdivisionsPerFace = (long)divisions * divisions;
        // A closed quadrilateral sphere has two more vertices than faces.
        if (subdivisionsPerFace > (Array.MaxLength - 2) / seedQuadrilateralCount) {
            throw new ArgumentOutOfRangeException(nameof(divisions), "The mesh has too many vertices.");
        }

        return new SphereMeshCounts(triangleCount: 0,
            quadrilateralCount: checked((int)(seedQuadrilateralCount * subdivisionsPerFace)));
    }
}
