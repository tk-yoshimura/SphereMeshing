using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

internal static class IcosahedralLattice {
    internal static (List<Vector3D> Vertices, List<(int A, int B, int C)> Triangles) Create(int h, int k, int triangulationNumber) {
        Polyhedron3D seed = Polyhedron3D.Icosahedron;
        IReadOnlyList<Cycle> seedFaces = seed.Faces;
        (int Face, int Opposite)[,] neighbors = FindNeighbors(seedFaces);
        List<Vector3D> vertices = new(10 * triangulationNumber + 2);
        vertices.AddRange(seed.Vertex.Select(vertex => vertex.Normal));
        List<(int A, int B, int C)> triangles = new(20 * triangulationNumber);
        Dictionary<(int Face, long B, long C), int> vertexIndices = new();

        for (int face = 0; face < seedFaces.Count; face++) {
            for (int x = -k; x < h; x++) {
                for (int y = 0; y < h + k; y++) {
                    if (OwnsTriangle(face, WeightsAt(3L * x + 1, 3L * y + 1, scale: 3))) {
                        triangles.Add((VertexIndex(face, WeightsAt(x, y)), VertexIndex(face, WeightsAt(x + 1, y)),
                            VertexIndex(face, WeightsAt(x, y + 1))));
                    }
                    if (OwnsTriangle(face, WeightsAt(3L * x + 2, 3L * y + 2, scale: 3))) {
                        triangles.Add((VertexIndex(face, WeightsAt(x + 1, y)), VertexIndex(face, WeightsAt(x + 1, y + 1)),
                            VertexIndex(face, WeightsAt(x, y + 1))));
                    }
                }
            }
        }
        return (vertices, triangles);

        Barycentric WeightsAt(long x, long y, int scale = 1) {
            // The seed corners in the 60-degree lattice basis are (0,0), (h,k), and (-k,h+k).
            long b = (h + k) * x + k * y, c = h * y - k * x;
            return new Barycentric((long)scale * triangulationNumber - b - c, b, c);
        }

        bool OwnsTriangle(int face, Barycentric center) {
            // The face containing the centroid owns the triangle. Break seam ties by face index.
            int side = center.ZeroIndex;
            return center.NegativeIndex < 0 && (side < 0 || face < neighbors[face, side].Face);
        }

        int VertexIndex(int face, Barycentric point) {
            int negative = point.NegativeIndex;
            if (negative >= 0) {
                (face, point) = AcrossEdge(face, point, negative);
            }

            int side = point.ZeroIndex;
            if (side >= 0) {
                int first = (side + 1) % 3, second = (side + 2) % 3;
                if (point[first] == 0) {
                    return seedFaces[face][second];
                }
                if (point[second] == 0) {
                    return seedFaces[face][first];
                }
                if (neighbors[face, side].Face < face) {
                    (face, point) = AcrossEdge(face, point, side);
                }
            }

            (int Face, long B, long C) key = (face, point.B, point.C);
            if (!vertexIndices.TryGetValue(key, out int index)) {
                index = vertices.Count;
                vertexIndices.Add(key, index);
                Cycle seedFace = seedFaces[face];
                Vector3D position = point.A * seed.Vertex[seedFace[0]] + point.B * seed.Vertex[seedFace[1]] + point.C * seed.Vertex[seedFace[2]];
                vertices.Add(position.Normal);
            }
            return index;
        }

        (int Face, Barycentric Point) AcrossEdge(int face, Barycentric point, int side) {
            (int other, int opposite) = neighbors[face, side];
            long weight = point[side];
            // Unfolding an equilateral neighbor reflects the opposite corner across the shared edge.
            return (other, Barycentric.FromSide(opposite, -weight,
                point[(side + 2) % 3] + weight, point[(side + 1) % 3] + weight));
        }
    }

    private static (int Face, int Opposite)[,] FindNeighbors(IReadOnlyList<Cycle> faces) {
        Dictionary<(int From, int To), (int Face, int Opposite)> edges = new();
        for (int face = 0; face < faces.Count; face++) {
            for (int side = 0; side < 3; side++) {
                edges.Add((faces[face][(side + 1) % 3], faces[face][(side + 2) % 3]), (face, side));
            }
        }

        (int Face, int Opposite)[,] neighbors = new (int Face, int Opposite)[faces.Count, 3];
        for (int face = 0; face < faces.Count; face++) {
            for (int side = 0; side < 3; side++) {
                neighbors[face, side] = edges[(faces[face][(side + 2) % 3], faces[face][(side + 1) % 3])];
            }
        }
        return neighbors;
    }

    private readonly record struct Barycentric(long A, long B, long C) {
        public long this[int index] => index switch { 0 => A, 1 => B, _ => C };

        public int NegativeIndex => A < 0 ? 0 : B < 0 ? 1 : C < 0 ? 2 : -1;

        public int ZeroIndex => A == 0 ? 0 : B == 0 ? 1 : C == 0 ? 2 : -1;

        public static Barycentric FromSide(int side, long opposite, long first, long second) => side switch {
            0 => new Barycentric(opposite, first, second),
            1 => new Barycentric(second, opposite, first),
            _ => new Barycentric(first, second, opposite),
        };
    }
}
