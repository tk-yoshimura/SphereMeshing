# SphereMeshing

Double-double precision meshes for the unit sphere centered at the origin. Each method returns a closed `Polyhedron3D` with outward-facing faces, shared edges, and vertices of length 1 to `ddouble` precision.

## Requirement

.NET 10.0  
[DoubleDoubleGeometry](https://github.com/tk-yoshimura/DoubleDoubleGeometry)

## Install

[Download DLL](https://github.com/tk-yoshimura/SphereMeshing/releases)\
[Download Nuget](https://www.nuget.org/packages/tyoshimura.spheremeshing/)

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

Both latitude–longitude methods require `longitudeSegments >= 3` and `latitudeSegments >= 2`. Where present, `divisions >= 1` sets the number of segments along each seed edge or base pixel edge. `FibonacciSphere` takes `vertexCount >= 4`, and both Fibonacci Voronoi generators take `siteCount >= 4`. `GoldbergSphere` takes lattice steps `h` and `k`, both nonnegative and at least one positive.

## Face Options

The default preserves polygon faces. Pass `triangulate: true` to the latitude–longitude, cubed-sphere, HEALPix, Goldberg, or Fibonacci Voronoi generators to get only triangles. Use the same option with `EstimateCounts` to count the resulting faces.

```csharp
Polyhedron3D mesh = UvSphere.Create(24, 12, triangulate: true);
SphereMeshCounts counts = UvSphere.EstimateCounts(24, 12, triangulate: true);
```

The static `GuaranteesPlanarPolygons` property describes planarity before triangulation. It is `true` for `UvSphere` and `EqualAreaUvSphere`, whose quadrilaterals have parallel opposite edges. The cubed-sphere, HEALPix, Goldberg, and Fibonacci Voronoi generators return `false`. Use `triangulate: true` for operations that require planar faces. The tetrahedral, octahedral, icosahedral, and `FibonacciSphere` generators produce triangular faces.

![Triangulated latitude–longitude mesh](sample_svgs/uv-sphere-triangulated.svg)

## Mesh Counts

Each generator provides `EstimateCounts` with the same parameters as `Create`. It returns exact counts for vertices, edges, and polygons, with separate counts for triangles, quadrilaterals, pentagons, hexagons, and faces with seven or more sides. Polygon counts by size for the Fibonacci Voronoi generators use the Delaunay hull. `FibonacciCentroidalVoronoiSphere.EstimateCounts` also applies the requested Lloyd updates in polygon mode.

```csharp
SphereMeshCounts counts = IcosahedralSphere.EstimateCounts(divisions: 4);
int polygons = counts.PolygonCount; // 320
int vertices = counts.VertexCount;  // 162
long edges = counts.EdgeCount;     // 480
```

## Mesh Quality

`SphereMeshQuality.Measure` reports surface area, enclosed volume, Wadell sphericity, minimum and maximum surface radii, and the coefficient of variation of face areas. Sphericity is the surface area of an equal-volume sphere divided by the mesh surface area. `SphereMeshQuality.Sphericity` also accepts area and volume directly. [Wadell (1935)](https://doi.org/10.1086/624298)

```csharp
using DoubleDouble;
using SphereMeshing;

SphereMeshMetrics quality = SphereMeshQuality.Measure(IcosahedralSphere.Create(4));
ddouble sphericity = quality.Sphericity;
ddouble radialError = quality.MaximumRadialError;
ddouble faceAreaVariation = quality.FaceAreaCoefficientOfVariation;
```

The radial measurements include face interiors and edges. `MaximumRadialError` is the greatest absolute difference from the reference radius. The default reference is the unit sphere centered at the origin, and `Measure` also accepts a `Sphere3D` for translated or scaled meshes. Each polygon is measured as a triangle fan rooted at the first vertex of its face cycle, including nonplanar faces. The area variation is computed per input face.

## Sample Meshes

### Latitude–Longitude

![Latitude–longitude mesh](sample_svgs/uv-sphere.svg)

`UvSphere.Create(24, 12)`

Rings are evenly spaced by polar angle, with triangular caps and quadrilateral bands.

### Equal-Area Latitude–Longitude

![Equal-area latitude–longitude mesh](sample_svgs/equal-area-uv-sphere.svg)

`EqualAreaUvSphere.Create(24, 12)`

Rings are evenly spaced in height. Successive meridians and parallels bound equal-area cells on the sphere.

### Cubed Sphere

![Cubed sphere mesh](sample_svgs/cubed-sphere.svg)

`CubedSphere.Create(5)`

Each cube face is split into a 5 × 5 grid and projected onto the sphere. Every grid cell is a quadrilateral.

### Tetrahedral Sphere

![Tetrahedral sphere mesh](sample_svgs/tetrahedral-sphere.svg)

`TetrahedralSphere.Create(8)`

Each tetrahedron face is split into 64 triangles. The vertices are projected onto the sphere.

### Equiangular Cubed Sphere

![Equiangular cubed sphere mesh](sample_svgs/equiangular-cubed-sphere.svg)

`EquiangularCubedSphere.Create(5)`

Each cube face is sampled at equal intervals of its two central angles. [Nair et al. (2005)](https://journals.ametsoc.org/view/journals/mwre/133/4/mwr2890.1.xml)

### HEALPix Sphere

![HEALPix sphere mesh](sample_svgs/healpix-sphere.svg)

`HealpixSphere.Create(5)`

Each of the 12 base pixels is subdivided into a 5 × 5 grid. Straight mesh edges join the corners of the equal-area curved pixels. [Calabretta and Roukema (2007)](https://doi.org/10.1111/j.1365-2966.2007.12297.x)

### Octahedral Sphere

![Octahedral sphere mesh](sample_svgs/octahedral-sphere.svg)

`OctahedralSphere.Create(6)`

Each octahedron face is split into 36 triangles. The vertices are projected onto the sphere.

### Icosahedral Sphere

![Icosahedral sphere mesh](sample_svgs/icosahedral-sphere.svg)

`IcosahedralSphere.Create(4)`

Each icosahedron face is split into 16 triangles. The vertices are projected onto the sphere.

### Fibonacci Sphere

![Fibonacci sphere mesh](sample_svgs/fibonacci-sphere.svg)

`FibonacciSphere.Create(162)`

Points are evenly spaced in height and advance by the golden angle. Their convex hull gives a triangular mesh.

### Fibonacci Voronoi Sphere

![Fibonacci Voronoi sphere](sample_svgs/fibonacci-voronoi-sphere.svg)

`FibonacciVoronoiSphere.Create(128)`

128 Voronoi cells

`FibonacciVoronoiSphere` uses the `FibonacciSphere` lattice sites. Each mesh vertex is the spherical circumcenter of a Delaunay triangle. Straight mesh edges join the corners of each Voronoi cell, and triangulation adds diagonals between existing vertices. [Renka (1997)](https://dl.acm.org/doi/10.1145/275323.275329)

### Triangulated Fibonacci Voronoi Sphere

![Triangulated Fibonacci Voronoi sphere](sample_svgs/fibonacci-voronoi-sphere-triangulated.svg)

`FibonacciVoronoiSphere.Create(128, triangulate: true)`

500 triangles

### Fibonacci Centroidal Voronoi Sphere

![Fibonacci centroidal Voronoi sphere](sample_svgs/fibonacci-centroidal-voronoi-sphere.svg)

`FibonacciCentroidalVoronoiSphere.Create(128, iterations: 10)`

128 relaxed Voronoi cells

`FibonacciCentroidalVoronoiSphere` starts from Fibonacci sites and defaults to ten Lloyd updates. Each update computes the uniform-area centroid from the spherical cell's great-circle boundary and projects it onto the unit sphere. Use `iterations: 0` to reproduce `FibonacciVoronoiSphere`. [Du, Gunzburger, and Ju (2003)](https://doi.org/10.1137/S1064827501391576), [Arvo (1995)](https://cim.mcgill.ca/~derek/ecse446/arvo95.pdf)

### Triangulated Fibonacci Centroidal Voronoi Sphere

![Triangulated Fibonacci centroidal Voronoi sphere](sample_svgs/fibonacci-centroidal-voronoi-sphere-triangulated.svg)

`FibonacciCentroidalVoronoiSphere.Create(128, iterations: 10, triangulate: true)`

500 triangles

### Goldberg Sphere

![Goldberg sphere with pentagons and hexagons](sample_svgs/goldberg-sphere.svg)

`GoldbergSphere.Create(2, 1)`

12 pentagons and 60 hexagons

`GoldbergSphere` takes the dual of an icosahedral triangular lattice and normalizes the triangle centroids to place the dual vertices on the unit sphere. For `T = h² + hk + k²`, the default mesh has 12 pentagons and `10(T − 1)` hexagons. Triangulation adds diagonals between existing vertices. [Goldberg (1937)](https://www.jstage.jst.go.jp/article/tmj1911/43/0/43_0_104/_article), [Hart](https://www.georgehart.com/other/Goldberg-DRAFT.pdf)

### Triangulated Goldberg Sphere

![Triangulated Goldberg sphere](sample_svgs/goldberg-sphere-triangulated.svg)

`GoldbergSphere.Create(2, 1, triangulate: true)`

276 triangles

Run `dotnet run --file sample_svgs/generate.cs` from the repository root to regenerate the SVGs.

## Licence

[MIT](LICENSE)

## Author

[T.Yoshimura](https://github.com/tk-yoshimura)
