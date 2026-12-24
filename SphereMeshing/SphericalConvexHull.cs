using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

internal static class SphericalConvexHull {
    internal static (int A, int B, int C)[] Create(Vector3D[] vertices, int faceCount) {
        // Use a wide initial tetrahedron by choosing points farthest from the seed edge and plane.
        int a = 0, b = vertices.Length - 1;
        Vector3D axis = vertices[b] - vertices[a];
        int c = Enumerable.Range(0, vertices.Length)
            .MaxBy(i => Vector3D.Cross(axis, vertices[i] - vertices[a]).SquareNorm);
        Vector3D planeNormal = Vector3D.Cross(axis, vertices[c] - vertices[a]);
        int d = Enumerable.Range(0, vertices.Length)
            .MaxBy(i => ddouble.Abs(Vector3D.Dot(planeNormal, vertices[i] - vertices[a])));
        Vector3D interior = (vertices[a] + vertices[b] + vertices[c] + vertices[d]) / 4d;

        List<HullFace> hull = new(faceCount) {
            CreateFace(a, b, c), CreateFace(a, d, b), CreateFace(b, d, c), CreateFace(c, d, a),
        };
        HashSet<(int From, int To)> horizon = [];

        for (int i = 1; i < b; i++) {
            if (i == c || i == d) {
                continue;
            }

            int keptFaces = 0;
            horizon.Clear();
            for (int j = 0; j < hull.Count; j++) {
                HullFace face = hull[j];
                if (Vector3D.Dot(face.Normal, vertices[i] - vertices[face.A]) > 0d) {
                    TrackEdge(face.A, face.B);
                    TrackEdge(face.B, face.C);
                    TrackEdge(face.C, face.A);
                }
                else {
                    hull[keptFaces++] = face;
                }
            }
            hull.RemoveRange(keptFaces, hull.Count - keptFaces);

            foreach ((int from, int to) in horizon) {
                hull.Add(CreateFace(from, to, i));
            }
        }

        return hull.Select(face => (face.A, face.B, face.C)).ToArray();

        HullFace CreateFace(int i, int j, int k) {
            Vector3D normal = Vector3D.Cross(vertices[j] - vertices[i], vertices[k] - vertices[i]);
            if (Vector3D.Dot(normal, interior - vertices[i]) > 0d) {
                return new HullFace(i, k, j, -normal);
            }
            return new HullFace(i, j, k, normal);
        }

        void TrackEdge(int from, int to) {
            // Shared edges of two removed faces cancel, leaving the boundary of the visible region.
            if (!horizon.Remove((to, from))) {
                horizon.Add((from, to));
            }
        }
    }

    private readonly record struct HullFace(int A, int B, int C, Vector3D Normal);
}
