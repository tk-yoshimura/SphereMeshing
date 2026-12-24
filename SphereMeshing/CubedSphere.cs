using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class CubedSphere {
    /// <summary>Whether the polygon faces are guaranteed to be planar before triangulation.</summary>
    public static bool GuaranteesPlanarPolygons => false;

    /// <inheritdoc cref="EstimateCounts(int, bool)"/>
    public static SphereMeshCounts EstimateCounts(int divisions) => EstimateCounts(divisions, triangulate: false);

    /// <summary>Returns the mesh element counts without generating the mesh.</summary>
    /// <param name="divisions">Number of intervals along a cube edge.</param>
    /// <param name="triangulate">Whether to split each quadrilateral into two triangles.</param>
    public static SphereMeshCounts EstimateCounts(int divisions, bool triangulate) =>
        CubedSphereMesh.EstimateCounts(divisions, triangulate);

    /// <inheritdoc cref="Create(int, bool)"/>
    public static Polyhedron3D Create(int divisions) => Create(divisions, triangulate: false);

    /// <summary>Projects a regular grid on each cube face onto the sphere.</summary>
    /// <remarks>Quadrilateral faces can be nonplanar. Pass <c>true</c> for <paramref name="triangulate"/> to obtain planar faces.</remarks>
    /// <param name="divisions">Number of intervals along a cube edge.</param>
    /// <param name="triangulate">Whether to split each quadrilateral into two triangles.</param>
    public static Polyhedron3D Create(int divisions, bool triangulate) =>
        CubedSphereMesh.Create(divisions, triangulate, static (coordinate, _) => coordinate);
}
