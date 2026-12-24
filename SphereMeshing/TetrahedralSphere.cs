using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class TetrahedralSphere {
    /// <summary>Returns the mesh element counts without generating the mesh.</summary>
    /// <param name="divisions">Number of equal intervals along a seed edge before projection.</param>
    public static SphereMeshCounts EstimateCounts(int divisions) => SphereMeshCounts.ForTriangularSubdivision(divisions, 4);

    /// <summary>Creates a radially projected triangular mesh from the faces of a tetrahedron.</summary>
    /// <param name="divisions">Number of equal intervals along a seed edge before projection.</param>
    public static Polyhedron3D Create(int divisions) =>
        GeodesicMesh.Create(Polyhedron3D.Tetrahedron, divisions, EstimateCounts(divisions));
}
