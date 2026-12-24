using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

/// <summary>Compatibility entry points for the individual sphere mesh generators.</summary>
public static class SphereMesh {
    /// <inheritdoc cref="UvSphere.Create(int, int)"/>
    public static Polyhedron3D CreateUvSphere(int longitudeSegments, int latitudeSegments) =>
        UvSphere.Create(longitudeSegments, latitudeSegments);

    /// <inheritdoc cref="UvSphere.Create(int, int, bool)"/>
    public static Polyhedron3D CreateUvSphere(int longitudeSegments, int latitudeSegments, bool triangulate) =>
        UvSphere.Create(longitudeSegments, latitudeSegments, triangulate);

    /// <inheritdoc cref="EqualAreaUvSphere.Create(int, int)"/>
    public static Polyhedron3D CreateEqualAreaUvSphere(int longitudeSegments, int latitudeSegments) =>
        EqualAreaUvSphere.Create(longitudeSegments, latitudeSegments);

    /// <inheritdoc cref="EqualAreaUvSphere.Create(int, int, bool)"/>
    public static Polyhedron3D CreateEqualAreaUvSphere(int longitudeSegments, int latitudeSegments, bool triangulate) =>
        EqualAreaUvSphere.Create(longitudeSegments, latitudeSegments, triangulate);

    /// <inheritdoc cref="CubedSphere.Create(int)"/>
    public static Polyhedron3D CreateCubedSphere(int divisions) => CubedSphere.Create(divisions);

    /// <inheritdoc cref="CubedSphere.Create(int, bool)"/>
    public static Polyhedron3D CreateCubedSphere(int divisions, bool triangulate) => CubedSphere.Create(divisions, triangulate);

    /// <inheritdoc cref="TetrahedralSphere.Create(int)"/>
    public static Polyhedron3D CreateTetrahedralSphere(int divisions) => TetrahedralSphere.Create(divisions);

    /// <inheritdoc cref="OctahedralSphere.Create(int)"/>
    public static Polyhedron3D CreateOctahedralSphere(int divisions) => OctahedralSphere.Create(divisions);

    /// <inheritdoc cref="IcosahedralSphere.Create(int)"/>
    public static Polyhedron3D CreateIcosahedralSphere(int divisions) => IcosahedralSphere.Create(divisions);

    /// <inheritdoc cref="FibonacciSphere.Create(int)"/>
    public static Polyhedron3D CreateFibonacciSphere(int vertexCount) => FibonacciSphere.Create(vertexCount);
}
