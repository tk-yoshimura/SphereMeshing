using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

internal static class CubedSphereMesh {
    internal static SphereMeshCounts EstimateCounts(int divisions, bool triangulate) =>
        SphereMeshCounts.ForQuadrilateralSubdivision(divisions, 6, triangulate);

    internal static Polyhedron3D Create(int divisions, bool triangulate, Func<int, int, ddouble> mapCoordinate) {
        SphereMeshCounts counts = EstimateCounts(divisions, triangulate);
        ddouble[] coordinates = new ddouble[divisions + 1];
        for (int i = 0; i <= divisions; i++) {
            coordinates[i] = mapCoordinate(2 * i - divisions, divisions);
        }

        List<Vector3D> vertices = new(counts.VertexCount);
        List<Cycle> faces = new(counts.PolygonCount);
        Dictionary<(int X, int Y, int Z), int> vertexIndices = new();
        int[,] grid = new int[divisions + 1, divisions + 1];

        for (int axis = 0; axis < 3; axis++) {
            for (int sign = -1; sign <= 1; sign += 2) {
                int fixedCoordinate = sign < 0 ? 0 : divisions;
                for (int i = 0; i <= divisions; i++) {
                    for (int j = 0; j <= divisions; j++) {
                        int v = sign < 0 ? divisions - j : j;
                        // Cyclic permutations preserve the winding of the grid.
                        (int X, int Y, int Z) key = axis switch {
                            0 => (fixedCoordinate, i, v),
                            1 => (v, fixedCoordinate, i),
                            _ => (i, v, fixedCoordinate),
                        };
                        if (!vertexIndices.TryGetValue(key, out int index)) {
                            index = vertices.Count;
                            vertexIndices.Add(key, index);
                            vertices.Add(new Vector3D(coordinates[key.X], coordinates[key.Y], coordinates[key.Z]).Normal);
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
