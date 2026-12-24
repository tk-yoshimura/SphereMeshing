using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class FibonacciVoronoiSphere {
    /// <summary>Whether the polygon faces are guaranteed to be planar before triangulation.</summary>
    public static bool GuaranteesPlanarPolygons => false;

    /// <summary>Returns the mesh element counts for a spherical Fibonacci Voronoi grid.</summary>
    /// <remarks>Polygon mode builds the Delaunay hull to count cell sizes. Triangle mode uses a closed-form count.</remarks>
    /// <param name="siteCount">Number of Fibonacci lattice sites, at least four.</param>
    /// <param name="triangulate">Whether to count the output after triangulation.</param>
    public static SphereMeshCounts EstimateCounts(int siteCount, bool triangulate = false) {
        (int vertexCount, int faceCount) = SphericalVoronoiMesh.MeasureSize(siteCount, triangulate);
        if (triangulate) {
            return new SphereMeshCounts(faceCount);
        }

        (_, (int A, int B, int C)[] triangles) = FibonacciLattice.Create(siteCount, vertexCount);
        return SphericalVoronoiMesh.CountCells(siteCount, triangles);
    }

    /// <summary>Creates a spherical Voronoi mesh using the same sites as <see cref="FibonacciSphere"/>.</summary>
    /// <remarks>The mesh connects spherical Voronoi corners with straight edges. Polygon faces can be nonplanar.</remarks>
    /// <param name="siteCount">Number of Fibonacci lattice sites, at least four.</param>
    /// <param name="triangulate">Whether to split each cell into triangles without adding vertices.</param>
    public static Polyhedron3D Create(int siteCount, bool triangulate = false) {
        (int vertexCount, int faceCount) = SphericalVoronoiMesh.MeasureSize(siteCount, triangulate);
        (Vector3D[] sites, (int A, int B, int C)[] triangles) = FibonacciLattice.Create(siteCount, vertexCount);
        return SphericalVoronoiMesh.Create(sites, triangles, faceCount, triangulate);
    }
}
