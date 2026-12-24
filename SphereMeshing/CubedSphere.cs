using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class CubedSphere {
    private const int CubeFaces = 6;

    /// <summary>Whether the polygon faces are guaranteed to be planar before triangulation.</summary>
    public static bool GuaranteesPlanarPolygons => false;

    /// <inheritdoc cref="EstimateCounts(int, bool)"/>
    public static SphereMeshCounts EstimateCounts(int divisions) => EstimateCounts(divisions, triangulate: false);

    /// <summary>Returns the mesh element counts without generating the mesh.</summary>
    /// <param name="divisions">Number of intervals along a cube edge.</param>
    /// <param name="triangulate">Whether to split each quadrilateral into two triangles.</param>
    public static SphereMeshCounts EstimateCounts(int divisions, bool triangulate) {
        if (triangulate) {
            return SphereMeshCounts.ForTriangularSubdivision(divisions, 2 * CubeFaces);
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(divisions);
        long cellsPerSide = (long)divisions * divisions;
        // A closed quadrilateral sphere has two more vertices than faces.
        if (cellsPerSide > (Array.MaxLength - 2) / CubeFaces) {
            throw new ArgumentOutOfRangeException(nameof(divisions), "The mesh has too many vertices.");
        }

        return new SphereMeshCounts(triangleCount: 0, quadrilateralCount: checked((int)(CubeFaces * cellsPerSide)));
    }

    /// <inheritdoc cref="Create(int, bool)"/>
    public static Polyhedron3D Create(int divisions) => Create(divisions, triangulate: false);

    /// <summary>Projects a regular grid on each cube face onto the sphere.</summary>
    /// <remarks>Quadrilateral faces can be nonplanar. Pass <c>true</c> for <paramref name="triangulate"/> to obtain planar faces.</remarks>
    /// <param name="divisions">Number of intervals along a cube edge.</param>
    /// <param name="triangulate">Whether to split each quadrilateral into two triangles.</param>
    public static Polyhedron3D Create(int divisions, bool triangulate) {
        SphereMeshCounts counts = EstimateCounts(divisions, triangulate);
        List<Vector3D> vertices = new(counts.VertexCount);
        List<Cycle> faces = new(counts.PolygonCount);
        Dictionary<(int X, int Y, int Z), int> vertexIndices = new();
        int[,] grid = new int[divisions + 1, divisions + 1];

        for (int axis = 0; axis < 3; axis++) {
            for (int sign = -1; sign <= 1; sign += 2) {
                int fixedCoordinate = sign * divisions;
                for (int i = 0; i <= divisions; i++) {
                    int u = 2 * i - divisions;
                    for (int j = 0; j <= divisions; j++) {
                        int v = sign * (2 * j - divisions);
                        // Cyclic permutations preserve the winding of the grid.
                        (int X, int Y, int Z) key = axis switch {
                            0 => (fixedCoordinate, u, v),
                            1 => (v, fixedCoordinate, u),
                            _ => (u, v, fixedCoordinate),
                        };
                        if (!vertexIndices.TryGetValue(key, out int index)) {
                            index = vertices.Count;
                            vertexIndices.Add(key, index);
                            vertices.Add(new Vector3D(key.X, key.Y, key.Z).Normal);
                        }
                        grid[i, j] = index;
                    }
                }

                for (int i = 0; i < divisions; i++) {
                    for (int j = 0; j < divisions; j++) {
                        int a = grid[i, j], b = grid[i + 1, j];
                        int c = grid[i + 1, j + 1], d = grid[i, j + 1];
                        QuadrilateralFace.Add(faces, a, b, c, d, triangulate);
                    }
                }
            }
        }

        return new Polyhedron3D(new Connection(vertices.Count, faces.ToArray()), vertices);
    }
}
