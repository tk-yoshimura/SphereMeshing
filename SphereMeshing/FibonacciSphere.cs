using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class FibonacciSphere {
    /// <summary>Returns the mesh element counts without generating the mesh.</summary>
    /// <param name="vertexCount">Number of points in the lattice, at least four.</param>
    public static SphereMeshCounts EstimateCounts(int vertexCount) {
        ArgumentOutOfRangeException.ThrowIfLessThan(vertexCount, 4);
        long polygonCount = 2L * (vertexCount - 2);
        if (polygonCount > Array.MaxLength) {
            throw new ArgumentOutOfRangeException(nameof(vertexCount), "The mesh has too many faces.");
        }

        return new SphereMeshCounts(checked((int)polygonCount));
    }

    /// <summary>Creates a triangular mesh of the convex hull of a spherical Fibonacci lattice.</summary>
    /// <param name="vertexCount">Number of points in the lattice, at least four.</param>
    public static Polyhedron3D Create(int vertexCount) {
        SphereMeshCounts counts = EstimateCounts(vertexCount);
        ddouble goldenAngleOverPi = 3d - ddouble.Sqrt(5d);
        Vector3D[] vertices = new Vector3D[counts.VertexCount];
        for (int i = 0; i < vertexCount; i++) {
            ddouble z = 1d - (2d * i + 1d) / (ddouble)vertexCount;
            ddouble radius = ddouble.Sqrt((1d - z) * (1d + z));
            (ddouble sin, ddouble cos) = ddouble.SinCosPi(goldenAngleOverPi * i);
            vertices[i] = new Vector3D(radius * cos, radius * sin, z).Normal;
        }

        Cycle[] faces = BuildFibonacciHull(vertices, counts.PolygonCount);
        return new Polyhedron3D(new Connection(vertexCount, faces), vertices);
    }

    private static Cycle[] BuildFibonacciHull(Vector3D[] vertices, int faceCount) {
        // Use a wide initial tetrahedron by choosing points farthest from the seed edge and plane.
        int a = 0, b = vertices.Length - 1;
        Vector3D axis = vertices[b] - vertices[a];
        int c = Enumerable.Range(0, vertices.Length)
            .MaxBy(i => Vector3D.Cross(axis, vertices[i] - vertices[a]).SquareNorm);
        Vector3D planeNormal = Vector3D.Cross(axis, vertices[c] - vertices[a]);
        int d = Enumerable.Range(0, vertices.Length)
            .MaxBy(i => ddouble.Abs(Vector3D.Dot(planeNormal, vertices[i] - vertices[a])));
        Vector3D interior = (vertices[a] + vertices[b] + vertices[c] + vertices[d]) / 4d;

        List<FibonacciHullFace> hull = new(faceCount) {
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
                FibonacciHullFace face = hull[j];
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

        return hull.Select(face => new Cycle(face.A, face.B, face.C)).ToArray();

        FibonacciHullFace CreateFace(int i, int j, int k) {
            Vector3D normal = Vector3D.Cross(vertices[j] - vertices[i], vertices[k] - vertices[i]);
            if (Vector3D.Dot(normal, interior - vertices[i]) > 0d) {
                return new FibonacciHullFace(i, k, j, -normal);
            }
            return new FibonacciHullFace(i, j, k, normal);
        }

        void TrackEdge(int from, int to) {
            // Shared edges of two removed faces cancel, leaving the boundary of the visible region.
            if (!horizon.Remove((to, from))) {
                horizon.Add((from, to));
            }
        }
    }

    private readonly record struct FibonacciHullFace(int A, int B, int C, Vector3D Normal);
}
