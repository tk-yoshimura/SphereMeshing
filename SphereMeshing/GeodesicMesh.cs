using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

internal static class GeodesicMesh {
    internal static Polyhedron3D Create(Polyhedron3D seed, int divisions, SphereMeshCounts counts) {
        List<Vector3D> vertices = new(counts.VertexCount);
        vertices.AddRange(seed.Vertex.Select(vertex => vertex.Normal));
        List<Cycle> faces = new(counts.PolygonCount);
        Dictionary<(int Start, int End, int Step), int> edgeIndices = new();
        int[,] grid = new int[divisions + 1, divisions + 1];

        foreach (Cycle face in seed.Faces) {
            int a = face[0], b = face[1], c = face[2];
            for (int i = 0; i <= divisions; i++) {
                grid[i, 0] = EdgeIndex(a, b, i);
                grid[0, i] = EdgeIndex(a, c, i);
                grid[i, divisions - i] = EdgeIndex(b, c, divisions - i);
            }

            for (int i = 1; i < divisions; i++) {
                for (int j = 1; j < divisions - i; j++) {
                    int k = divisions - i - j;
                    Vector3D point = k * seed.Vertex[a] + i * seed.Vertex[b] + j * seed.Vertex[c];
                    grid[i, j] = vertices.Count;
                    vertices.Add(point.Normal);
                }
            }

            for (int i = 0; i < divisions; i++) {
                for (int j = 0; j < divisions - i; j++) {
                    faces.Add(new Cycle(grid[i, j], grid[i + 1, j], grid[i, j + 1]));
                    if (i + j + 1 < divisions) {
                        faces.Add(new Cycle(grid[i + 1, j], grid[i + 1, j + 1], grid[i, j + 1]));
                    }
                }
            }
        }

        return new Polyhedron3D(new Connection(vertices.Count, faces.ToArray()), vertices);

        int EdgeIndex(int start, int end, int step) {
            if (step == 0) {
                return start;
            }
            if (step == divisions) {
                return end;
            }
            if (start > end) {
                (start, end) = (end, start);
                step = divisions - step;
            }

            (int Start, int End, int Step) key = (start, end, step);
            if (!edgeIndices.TryGetValue(key, out int index)) {
                index = vertices.Count;
                edgeIndices.Add(key, index);
                Vector3D point = (divisions - step) * seed.Vertex[start] + step * seed.Vertex[end];
                vertices.Add(point.Normal);
            }
            return index;
        }
    }
}
