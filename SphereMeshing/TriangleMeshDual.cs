using DoubleDoubleGeometry;

namespace SphereMeshing;

internal static class TriangleMeshDual {
    internal static Cycle[] CreateFaces(int sourceVertexCount, IReadOnlyList<(int A, int B, int C)> triangles,
        int faceCount, bool triangulate) {
        List<Cycle> faces = new(faceCount);
        foreach (int[] boundary in EnumerateCells(sourceVertexCount, triangles)) {
            if (triangulate) {
                for (int i = 1; i < boundary.Length - 1; i++) {
                    faces.Add(new Cycle(boundary[0], boundary[i], boundary[i + 1]));
                }
            }
            else {
                faces.Add(new Cycle(boundary));
            }
        }

        return faces.ToArray();
    }

    internal static IEnumerable<int[]> EnumerateCells(int sourceVertexCount, IReadOnlyList<(int A, int B, int C)> triangles) {
        List<CellCorner>[] corners = new List<CellCorner>[sourceVertexCount];
        for (int i = 0; i < corners.Length; i++) {
            corners[i] = new List<CellCorner>(6);
        }

        for (int i = 0; i < triangles.Count; i++) {
            (int a, int b, int c) = triangles[i];
            corners[a].Add(new CellCorner(i, b, c));
            corners[b].Add(new CellCorner(i, c, a));
            corners[c].Add(new CellCorner(i, a, b));
        }

        foreach (List<CellCorner> cell in corners) {
            yield return OrderCorners(cell);
        }
    }

    private static int[] OrderCorners(List<CellCorner> cell) {
        int[] boundary = new int[cell.Count];
        CellCorner corner = cell[0];
        for (int i = 0; i < boundary.Length; i++) {
            boundary[i] = corner.Triangle;
            int next = corner.To;
            corner = cell.First(candidate => candidate.From == next);
        }
        return boundary;
    }

    private readonly record struct CellCorner(int Triangle, int From, int To);
}
