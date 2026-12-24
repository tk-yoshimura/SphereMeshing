using DoubleDouble;

namespace SphereMeshing;

/// <summary>Measurements of a mesh surface relative to a reference sphere.</summary>
/// <param name="SurfaceArea">Total area of the mesh surface.</param>
/// <param name="Volume">Enclosed volume.</param>
/// <param name="Sphericity">Area of the equal-volume sphere divided by the mesh surface area.</param>
/// <param name="MinimumRadius">Distance from the reference center to the nearest point on the mesh surface.</param>
/// <param name="MaximumRadius">Distance from the reference center to the farthest point on the mesh surface.</param>
/// <param name="ReferenceRadius">Radius of the reference sphere.</param>
/// <param name="FaceAreaCoefficientOfVariation">Population standard deviation of face areas divided by their mean.</param>
public readonly record struct SphereMeshMetrics(ddouble SurfaceArea, ddouble Volume, ddouble Sphericity,
    ddouble MinimumRadius, ddouble MaximumRadius, ddouble ReferenceRadius, ddouble FaceAreaCoefficientOfVariation) {
    /// <summary>Difference between the farthest and nearest surface radii.</summary>
    public ddouble RadialRange => MaximumRadius - MinimumRadius;

    /// <summary>Largest absolute difference between a surface radius and the reference radius.</summary>
    public ddouble MaximumRadialError => ddouble.Max(ddouble.Abs(MinimumRadius - ReferenceRadius), ddouble.Abs(MaximumRadius - ReferenceRadius));
}
