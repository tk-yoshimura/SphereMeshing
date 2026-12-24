namespace SphereMeshing;

/// <summary>The exact element counts of a closed sphere mesh.</summary>
public readonly record struct SphereMeshCounts {
    /// <summary>The number of shared vertices.</summary>
    public int VertexCount { get; }

    /// <summary>The number of undirected edges.</summary>
    public long EdgeCount { get; }

    /// <summary>The total number of faces.</summary>
    public int PolygonCount => checked(TriangleCount + QuadrilateralCount + PentagonCount + HexagonCount + OtherPolygonCount);

    /// <summary>The number of triangular faces.</summary>
    public int TriangleCount { get; }

    /// <summary>The number of quadrilateral faces.</summary>
    public int QuadrilateralCount { get; }

    /// <summary>The number of pentagonal faces.</summary>
    public int PentagonCount { get; }

    /// <summary>The number of hexagonal faces.</summary>
    public int HexagonCount { get; }

    /// <summary>The number of faces with seven or more sides.</summary>
    public int OtherPolygonCount { get; }

    internal SphereMeshCounts(int triangleCount, int quadrilateralCount = 0, int pentagonCount = 0, int hexagonCount = 0)
        : this(triangleCount, quadrilateralCount, pentagonCount, hexagonCount, 0, 0) { }

    private SphereMeshCounts(int triangleCount, int quadrilateralCount, int pentagonCount, int hexagonCount,
        int otherPolygonCount, long otherPolygonSideCount) {
        TriangleCount = triangleCount;
        QuadrilateralCount = quadrilateralCount;
        PentagonCount = pentagonCount;
        HexagonCount = hexagonCount;
        OtherPolygonCount = otherPolygonCount;

        // Each edge belongs to two faces, and a sphere satisfies V - E + F = 2.
        EdgeCount = (3L * triangleCount + 4L * quadrilateralCount + 5L * pentagonCount + 6L * hexagonCount + otherPolygonSideCount) / 2;
        VertexCount = checked((int)(2 + EdgeCount - PolygonCount));
    }

    internal static SphereMeshCounts FromFaceSizes(ReadOnlySpan<int> faceSizes) {
        int triangles = 0, quadrilaterals = 0, pentagons = 0, hexagons = 0, other = 0;
        long otherSides = 0;
        foreach (int size in faceSizes) {
            switch (size) {
                case 3: triangles++; break;
                case 4: quadrilaterals++; break;
                case 5: pentagons++; break;
                case 6: hexagons++; break;
                default:
                    if (size < 3) {
                        throw new InvalidOperationException("Each face must have at least three sides.");
                    }
                    other++;
                    otherSides += size;
                    break;
            }
        }
        return new SphereMeshCounts(triangles, quadrilaterals, pentagons, hexagons, other, otherSides);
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
