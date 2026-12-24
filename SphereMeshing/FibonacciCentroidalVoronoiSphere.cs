using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class FibonacciCentroidalVoronoiSphere {
    private const int default_iterations = 10;

    /// <summary>Whether the polygon faces are guaranteed to be planar before triangulation.</summary>
    public static bool GuaranteesPlanarPolygons => false;

    /// <summary>Returns the element counts of the relaxed spherical Voronoi mesh.</summary>
    /// <remarks>Polygon mode relaxes the sites to determine the final cell sizes. Triangle mode uses a closed-form count.</remarks>
    /// <param name="siteCount">Number of initial Fibonacci lattice sites, at least four.</param>
    /// <param name="iterations">Number of Lloyd updates. Use zero to keep the initial sites.</param>
    /// <param name="triangulate">Whether to count the output after triangulation.</param>
    public static SphereMeshCounts EstimateCounts(int siteCount, int iterations = default_iterations, bool triangulate = false) {
        ArgumentOutOfRangeException.ThrowIfNegative(iterations);
        (int vertexCount, int faceCount) = SphericalVoronoiMesh.MeasureSize(siteCount, triangulate);
        if (triangulate) {
            return new SphereMeshCounts(faceCount);
        }

        (_, (int A, int B, int C)[] triangles) = Relax(siteCount, iterations, vertexCount);
        return SphericalVoronoiMesh.CountCells(siteCount, triangles);
    }

    /// <summary>Builds a spherical Voronoi mesh from Fibonacci sites relaxed by Lloyd's method.</summary>
    /// <remarks>Each update projects the uniform-area centroid of a spherical Voronoi cell onto the unit sphere.</remarks>
    /// <param name="siteCount">Number of initial Fibonacci lattice sites, at least four.</param>
    /// <param name="iterations">Number of Lloyd updates. Use zero to keep the initial sites.</param>
    /// <param name="triangulate">Whether to split each cell into triangles without adding vertices.</param>
    public static Polyhedron3D Create(int siteCount, int iterations = default_iterations, bool triangulate = false) {
        ArgumentOutOfRangeException.ThrowIfNegative(iterations);
        (int vertexCount, int faceCount) = SphericalVoronoiMesh.MeasureSize(siteCount, triangulate);
        (Vector3D[] sites, (int A, int B, int C)[] triangles) = Relax(siteCount, iterations, vertexCount);
        return SphericalVoronoiMesh.Create(sites, triangles, faceCount, triangulate);
    }

    private static (Vector3D[] Sites, (int A, int B, int C)[] Triangles) Relax(int siteCount, int iterations, int vertexCount) {
        Vector3D[] sites = FibonacciLattice.CreateSites(siteCount);
        (int A, int B, int C)[] triangles = SphericalConvexHull.Create(sites, vertexCount);
        for (int iteration = 0; iteration < iterations; iteration++) {
            Vector3D[] corners = SphericalVoronoiMesh.CreateCorners(sites, triangles);
            int index = 0;
            // The corners and connectivity are fixed for all site updates in this iteration.
            foreach (int[] cell in TriangleMeshDual.EnumerateCells(siteCount, triangles)) {
                sites[index++] = ProjectedCentroid(corners, cell);
            }
            triangles = SphericalConvexHull.Create(sites, vertexCount);
        }
        return (sites, triangles);
    }

    private static Vector3D ProjectedCentroid(Vector3D[] corners, int[] cell) {
        Vector3D moment = Vector3D.Zero;
        Vector3D previous = corners[cell[^1]];
        foreach (int index in cell) {
            Vector3D next = corners[index];
            Vector3D cross = Vector3D.Cross(previous, next);
            ddouble sine = cross.Norm;
            if (sine > 0d) {
                // Twice the area moment is the sum of great-circle arc lengths times their inward normals.
                ddouble arcLength = ddouble.Atan2(sine, Vector3D.Dot(previous, next));
                moment += cross * (arcLength / sine);
            }
            previous = next;
        }
        return moment.Normal;
    }
}
