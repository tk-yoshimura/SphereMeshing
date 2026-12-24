using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class EquiangularCubedSphere {
    /// <summary>Whether the polygon faces are guaranteed to be planar before triangulation.</summary>
    public static bool GuaranteesPlanarPolygons => false;

    /// <summary>Returns the mesh element counts without generating the mesh.</summary>
    /// <param name="divisions">Number of equal intervals in each face coordinate angle.</param>
    /// <param name="triangulate">Whether to split each quadrilateral into two triangles.</param>
    public static SphereMeshCounts EstimateCounts(int divisions, bool triangulate = false) =>
        CubedSphereMesh.EstimateCounts(divisions, triangulate);

    /// <summary>Projects six grids spaced by equal central angles onto the unit sphere.</summary>
    /// <remarks>
    /// The face coordinates are the tangents of angles in [-π/4, π/4], as described by Nair, Thomas, and Loft (2005).
    /// </remarks>
    /// <param name="divisions">Number of equal intervals in each face coordinate angle.</param>
    /// <param name="triangulate">Whether to split each quadrilateral into two triangles.</param>
    public static Polyhedron3D Create(int divisions, bool triangulate = false) =>
        CubedSphereMesh.Create(divisions, triangulate,
            static (coordinate, resolution) => ddouble.TanPi((ddouble)coordinate / (4d * resolution)));
}
