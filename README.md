# SphereMeshing

Double-double precision meshes for the unit sphere centered at the origin. Each method returns a closed `Polyhedron3D` with outward-facing faces, shared edges, and vertices of length 1 to `ddouble` precision.

## Requirement

.NET 10.0  
[DoubleDoubleGeometry](https://github.com/tk-yoshimura/DoubleDoubleGeometry)

## Install

Add a project reference to [SphereMeshing.csproj](SphereMeshing/SphereMeshing.csproj).

## Usage

```csharp
using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;
using System.Collections.ObjectModel;

Polyhedron3D mesh = IcosahedralSphere.Create(divisions: 4);
ReadOnlyCollection<Vector3D> vertices = mesh.Vertex;
ReadOnlyCollection<Cycle> faces = mesh.Faces;
```

Both latitude–longitude methods require `longitudeSegments >= 3` and `latitudeSegments >= 2`. For meshes built from a polyhedron, `divisions >= 1` sets the number of segments along each edge of the seed. The Fibonacci method accepts an exact `vertexCount >= 4`.

## Face Options

The default preserves all quadrilaterals. Pass `triangulate: true` to `UvSphere`, `EqualAreaUvSphere`, or `CubedSphere` to get only triangles. Use the same option with `EstimateCounts` to count the resulting faces.

```csharp
Polyhedron3D mesh = UvSphere.Create(24, 12, triangulate: true);
SphereMeshCounts counts = UvSphere.EstimateCounts(24, 12, triangulate: true);
```

The static `GuaranteesPlanarPolygons` property describes planarity before triangulation. It is `true` for `UvSphere` and `EqualAreaUvSphere`, whose quadrilaterals have parallel opposite edges. It is `false` for `CubedSphere`, whose default output retains nonplanar quadrilaterals. Use `triangulate: true` for cubed-sphere operations that require planar faces. The tetrahedral, octahedral, icosahedral, and Fibonacci generators produce triangular faces.

![Triangulated latitude–longitude mesh](sample_svgs/uv-sphere-triangulated.svg)

## Mesh Counts

Each generator provides `EstimateCounts` with the same parameters as `Create`. It returns exact counts for vertices, edges, and polygons, including separate triangle and quadrilateral counts, without building the mesh.

```csharp
SphereMeshCounts counts = IcosahedralSphere.EstimateCounts(divisions: 4);
int polygons = counts.PolygonCount; // 320
int vertices = counts.VertexCount;  // 162
long edges = counts.EdgeCount;     // 480
```

## Sample Meshes

| Latitude–Longitude | Equal-Area Latitude–Longitude |
| ---- | ---- |
| ![Latitude–longitude mesh](sample_svgs/uv-sphere.svg) | ![Equal-area latitude–longitude mesh](sample_svgs/equal-area-uv-sphere.svg) |
| `UvSphere.Create(24, 12)` | `EqualAreaUvSphere.Create(24, 12)` |
| Rings are evenly spaced by polar angle, with triangular caps and quadrilateral bands. | Rings are evenly spaced in height. Successive meridians and parallels bound equal-area cells on the sphere. |

| Cubed Sphere | Tetrahedral Sphere |
| ---- | ---- |
| ![Cubed sphere mesh](sample_svgs/cubed-sphere.svg) | ![Tetrahedral sphere mesh](sample_svgs/tetrahedral-sphere.svg) |
| `CubedSphere.Create(5)` | `TetrahedralSphere.Create(8)` |
| Each cube face is split into a 5 × 5 grid and projected onto the sphere. Every grid cell is a quadrilateral. | Each tetrahedron face is split into 64 triangles. The vertices are projected onto the sphere. |

| Octahedral Sphere | Icosahedral Sphere |
| ---- | ---- |
| ![Octahedral sphere mesh](sample_svgs/octahedral-sphere.svg) | ![Icosahedral sphere mesh](sample_svgs/icosahedral-sphere.svg) |
| `OctahedralSphere.Create(6)` | `IcosahedralSphere.Create(4)` |
| Each octahedron face is split into 36 triangles. The vertices are projected onto the sphere. | Each icosahedron face is split into 16 triangles. The vertices are projected onto the sphere. |

| Fibonacci Sphere |
| ---- |
| ![Fibonacci sphere mesh](sample_svgs/fibonacci-sphere.svg) |
| `FibonacciSphere.Create(162)` |
| Points are evenly spaced in height and advance by the golden angle. Their convex hull gives a triangular mesh. |

Run `dotnet run --file sample_svgs/generate.cs` from the repository root to regenerate the SVGs.

## Licence

[MIT](LICENSE)

## Author

[T.Yoshimura](https://github.com/tk-yoshimura)
