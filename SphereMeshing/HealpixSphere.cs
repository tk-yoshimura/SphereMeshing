using DoubleDouble;
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;

namespace SphereMeshing;

public static class HealpixSphere {
    private const int base_pixels = 12;

    /// <summary>Whether the polygon faces are guaranteed to be planar before triangulation.</summary>
    public static bool GuaranteesPlanarPolygons => false;

    /// <summary>Returns the mesh element counts without generating the mesh.</summary>
    /// <param name="divisions">Number of intervals along a base pixel edge, at least one.</param>
    /// <param name="triangulate">Whether to split each quadrilateral into two triangles.</param>
    public static SphereMeshCounts EstimateCounts(int divisions, bool triangulate = false) =>
        SphereMeshCounts.ForQuadrilateralSubdivision(divisions, base_pixels, triangulate);

    /// <summary>Creates a unit-sphere mesh by connecting the corners of HEALPix pixels.</summary>
    /// <remarks>Mesh edges join pixel corners by straight segments. The HEALPix projection defines equal-area curved cells on the sphere.</remarks>
    /// <param name="divisions">Number of intervals along a base pixel edge, at least one.</param>
    /// <param name="triangulate">Whether to split each quadrilateral into two triangles.</param>
    public static Polyhedron3D Create(int divisions, bool triangulate = false) {
        SphereMeshCounts counts = EstimateCounts(divisions, triangulate);
        List<Vector3D> vertices = new(counts.VertexCount);
        List<Cycle> faces = new(counts.PolygonCount);
        Dictionary<(int LongitudeIndex, int Height), int> cornerIndices = new();
        int[,] grid = new int[divisions + 1, divisions + 1];

        // The twelve base pixels are diamonds with centers in three staggered rows.
        for (int band = -1; band <= 1; band++) {
            int bottom = (band - 1) * divisions;
            for (int sector = 0; sector < 4; sector++) {
                int center = 2 * sector + (band == 0 ? 0 : 1);
                for (int i = 0; i <= divisions; i++) {
                    for (int j = 0; j <= divisions; j++) {
                        int height = bottom + i + j;
                        int ringWidth = Math.Min(divisions, 2 * divisions - Math.Abs(height));

                        // Use ring longitude to identify corners across disconnected projected facets.
                        int longitudeIndex = ringWidth == 0 ? 0 : ((center + 8) * ringWidth + i - j) % (8 * ringWidth);
                        (int LongitudeIndex, int Height) key = (longitudeIndex, height);
                        if (!cornerIndices.TryGetValue(key, out int index)) {
                            index = vertices.Count;
                            cornerIndices.Add(key, index);
                            vertices.Add(ProjectCorner(divisions, height, ringWidth, longitudeIndex));
                        }
                        grid[i, j] = index;
                    }
                }

                for (int i = 0; i < divisions; i++) {
                    for (int j = 0; j < divisions; j++) {
                        QuadrilateralFace.Add(faces, grid[i, j], grid[i + 1, j], grid[i + 1, j + 1], grid[i, j + 1], triangulate);
                    }
                }
            }
        }

        return new Polyhedron3D(new Connection(vertices.Count, faces.ToArray()), vertices);
    }

    private static Vector3D ProjectCorner(int divisions, int height, int ringWidth, int longitudeIndex) {
        if (ringWidth == 0) {
            return (0, 0, Math.Sign(height));
        }

        // Invert the H = 4, K = 3 projection of Calabretta and Roukema (2007), Section 6.
        ddouble z;
        if (ringWidth == divisions) {
            z = 2d * (ddouble)height / (3d * divisions);
        }
        else {
            ddouble sigma = (ddouble)ringWidth / divisions;
            z = Math.Sign(height) * (1d - sigma * sigma / 3d);
        }

        (ddouble sin, ddouble cos) = ddouble.SinCosPi((ddouble)longitudeIndex / (4d * ringWidth));
        ddouble radius = ddouble.Sqrt((1d - z) * (1d + z));
        return new Vector3D(radius * cos, radius * sin, z).Normal;
    }
}
