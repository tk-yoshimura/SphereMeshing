using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class SphereMeshQuality {
    private static readonly Sphere3D unit_sphere = new(Vector3D.Zero, 1d);

    /// <summary>Computes Wadell sphericity from a positive surface area and enclosed volume.</summary>
    public static ddouble Sphericity(ddouble surfaceArea, ddouble volume) {
        if (!ddouble.IsFinite(surfaceArea) || surfaceArea <= 0d) {
            throw new ArgumentOutOfRangeException(nameof(surfaceArea));
        }
        if (!ddouble.IsFinite(volume) || volume <= 0d) {
            throw new ArgumentOutOfRangeException(nameof(volume));
        }

        ddouble radius = ddouble.Cbrt(volume) * ddouble.Cbrt(3d / (4d * ddouble.Pi));
        return 4d * ddouble.Pi * radius * radius / surfaceArea;
    }

    /// <summary>Measures a closed, consistently oriented mesh against a reference sphere.</summary>
    /// <remarks>
    /// Polygon faces are measured on a triangle fan rooted at the first vertex of each face cycle.
    /// The reference defaults to the unit sphere centered at the origin.
    /// </remarks>
    public static SphereMeshMetrics Measure(Polyhedron3D mesh, Sphere3D? referenceSphere = null) {
        ArgumentNullException.ThrowIfNull(mesh);
        referenceSphere ??= unit_sphere;
        if (referenceSphere.Center is null || !Sphere3D.IsFinite(referenceSphere) || referenceSphere.Radius <= 0d) {
            throw new ArgumentOutOfRangeException(nameof(referenceSphere), "The reference sphere must have a finite center and a positive finite radius.");
        }
        if (mesh.Vertices < 4 || !Polyhedron3D.IsFinite(mesh)) {
            throw new ArgumentException("A finite three-dimensional mesh is required.", nameof(mesh));
        }

        Vector3D origin = mesh.Vertex[0];
        Vector3D[] vertices = mesh.Vertex.Select(vertex => vertex - origin).ToArray();
        ddouble scale = vertices.Max(vertex => vertex.Norm);
        if (!ddouble.IsFinite(scale) || scale <= 0d) {
            throw new ArgumentException("The mesh must have a positive finite extent.", nameof(mesh));
        }

        // Normalize about a mesh vertex so volume and sphericity do not depend on the reference center.
        Vector3D center = (referenceSphere.Center - origin) / scale;
        if (!Vector3D.IsFinite(center)) {
            throw new ArgumentOutOfRangeException(nameof(referenceSphere), "The reference center is too far from the mesh to measure at its scale.");
        }
        ddouble maximumRadius = 0d;
        for (int i = 0; i < vertices.Length; i++) {
            vertices[i] /= scale;
            maximumRadius = ddouble.Max(maximumRadius, (vertices[i] - center).Norm);
        }

        ddouble doubleArea = 0d, sixVolume = 0d, minimumRadius = ddouble.PositiveInfinity;
        ddouble meanFaceArea = 0d, faceAreaDeviation = 0d;
        int faceCount = 0;
        long pairedEdges = 0;
        HashSet<(int From, int To)> directedEdges = [];
        foreach (Cycle face in mesh.Connection.Cycles) {
            if (face.Count < 3) {
                throw new ArgumentException("Each face must have at least three vertices.", nameof(mesh));
            }
            foreach ((int from, int to) in face.Edge) {
                if (!directedEdges.Add((from, to))) {
                    throw new ArgumentException("A directed edge occurs in more than one face.", nameof(mesh));
                }
                if (directedEdges.Contains((to, from))) {
                    pairedEdges++;
                }
            }

            Vector3D a = vertices[face[0]];
            ddouble doubleFaceArea = 0d;
            for (int i = 1; i < face.Count - 1; i++) {
                Vector3D b = vertices[face[i]], c = vertices[face[i + 1]];
                Vector3D normal = Vector3D.Cross(b - a, c - a);
                ddouble normalLength = normal.Norm;

                doubleFaceArea += normalLength;
                sixVolume += Vector3D.Dot(a, normal);
                ddouble distance = DistanceToTriangle(center, a, b, c, normal, normalLength);
                minimumRadius = ddouble.Min(minimumRadius, distance);
            }

            doubleArea += doubleFaceArea;
            faceCount++;
            ddouble delta = doubleFaceArea - meanFaceArea;
            meanFaceArea += delta / faceCount;
            faceAreaDeviation += delta * (doubleFaceArea - meanFaceArea);
        }

        if (2 * pairedEdges != directedEdges.Count) {
            throw new ArgumentException("Every mesh edge must belong to two oppositely oriented faces.", nameof(mesh));
        }
        ddouble area = doubleArea / 2d, volume = ddouble.Abs(sixVolume) / 6d;
        if (area <= 0d || volume <= 0d) {
            throw new ArgumentException("The mesh must have positive surface area and enclosed volume.", nameof(mesh));
        }

        ddouble variation = ddouble.Sqrt(ddouble.Max(0d, faceAreaDeviation / faceCount)) / meanFaceArea;
        return new SphereMeshMetrics(area * scale * scale, volume * scale * scale * scale, Sphericity(area, volume),
            minimumRadius * scale, maximumRadius * scale, referenceSphere.Radius, variation);
    }

    private static ddouble DistanceToTriangle(Vector3D point, Vector3D a, Vector3D b, Vector3D c, Vector3D normal, ddouble normalLength) {
        // The normal component of the projection cancels in the oriented edge tests.
        if (normalLength > 0d &&
            Vector3D.Dot(normal, Vector3D.Cross(b - a, point - a)) >= 0d &&
            Vector3D.Dot(normal, Vector3D.Cross(c - b, point - b)) >= 0d &&
            Vector3D.Dot(normal, Vector3D.Cross(a - c, point - c)) >= 0d) {
            return ddouble.Abs(Vector3D.Dot(normal, point - a)) / normalLength;
        }

        return ddouble.Min(DistanceToSegment(point, a, b),
            ddouble.Min(DistanceToSegment(point, b, c), DistanceToSegment(point, c, a)));
    }

    private static ddouble DistanceToSegment(Vector3D point, Vector3D a, Vector3D b) {
        Vector3D edge = b - a, offset = point - a;
        ddouble squaredLength = edge.SquareNorm;
        ddouble t = squaredLength > 0d ? ddouble.Clamp(Vector3D.Dot(offset, edge) / squaredLength, 0d, 1d) : 0d;
        return (offset - t * edge).Norm;
    }
}
