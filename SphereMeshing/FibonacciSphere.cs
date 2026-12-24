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
        (Vector3D[] vertices, (int A, int B, int C)[] triangles) = FibonacciLattice.Create(vertexCount, counts.PolygonCount);
        Cycle[] faces = triangles.Select(face => new Cycle(face.A, face.B, face.C)).ToArray();
        return new Polyhedron3D(new Connection(vertexCount, faces), vertices);
    }
}
