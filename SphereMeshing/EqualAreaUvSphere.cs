using DoubleDouble;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class EqualAreaUvSphere {
    /// <summary>Whether the polygon faces are guaranteed to be planar before triangulation.</summary>
    public static bool GuaranteesPlanarPolygons => true;

    /// <inheritdoc cref="EstimateCounts(int, int, bool)"/>
    public static SphereMeshCounts EstimateCounts(int longitudeSegments, int latitudeSegments) =>
        EstimateCounts(longitudeSegments, latitudeSegments, triangulate: false);

    /// <summary>Returns the mesh element counts without generating the mesh.</summary>
    /// <param name="longitudeSegments">Number of segments around each ring, at least three.</param>
    /// <param name="latitudeSegments">Number of intervals from pole to pole, at least two.</param>
    /// <param name="triangulate">Whether to split the quadrilateral bands into triangles.</param>
    public static SphereMeshCounts EstimateCounts(int longitudeSegments, int latitudeSegments, bool triangulate) =>
        LatitudeLongitudeMesh.EstimateCounts(longitudeSegments, latitudeSegments, triangulate);

    /// <inheritdoc cref="Create(int, int, bool)"/>
    public static Polyhedron3D Create(int longitudeSegments, int latitudeSegments) =>
        Create(longitudeSegments, latitudeSegments, triangulate: false);

    /// <summary>Creates a mesh with latitude rings spaced evenly in height.</summary>
    /// <remarks>The cells bounded by successive meridians and parallels have equal spherical area.</remarks>
    /// <param name="longitudeSegments">Number of segments around each ring, at least three.</param>
    /// <param name="latitudeSegments">Number of intervals from pole to pole, at least two.</param>
    /// <param name="triangulate">Whether to split the quadrilateral bands into triangles.</param>
    public static Polyhedron3D Create(int longitudeSegments, int latitudeSegments, bool triangulate) =>
        LatitudeLongitudeMesh.Create(longitudeSegments, latitudeSegments, triangulate, static fraction => {
            ddouble z = 1d - 2d * fraction;
            return (ddouble.Sqrt((1d - z) * (1d + z)), z);
        });
}
