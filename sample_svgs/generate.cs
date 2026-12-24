#:property TargetFramework=net10.0
#:property PublishAot=false
#:project ../SphereMeshing/SphereMeshing.csproj

using DoubleDoubleGeometry;
using DoubleDoubleGeometry.Geometry3D;
using SphereMeshing;
using System.Globalization;
using System.Xml;

const string svgNamespace = "http://www.w3.org/2000/svg";
const int center = 144;
const int scale = 126;

DirectoryInfo output = Directory.CreateDirectory("sample_svgs");
WriteSvg("uv-sphere", "Latitude–longitude sphere", UvSphere.Create(24, 12));
WriteSvg("uv-sphere-triangulated", "Triangulated latitude–longitude sphere", UvSphere.Create(24, 12, triangulate: true));
WriteSvg("equal-area-uv-sphere", "Equal-area latitude–longitude sphere", EqualAreaUvSphere.Create(24, 12));
WriteSvg("cubed-sphere", "Cubed sphere", CubedSphere.Create(5));
WriteSvg("equiangular-cubed-sphere", "Equiangular cubed sphere", EquiangularCubedSphere.Create(5));
WriteSvg("healpix-sphere", "HEALPix sphere", HealpixSphere.Create(5));
WriteSvg("tetrahedral-sphere", "Tetrahedral sphere", TetrahedralSphere.Create(8));
WriteSvg("octahedral-sphere", "Octahedral sphere", OctahedralSphere.Create(6));
WriteSvg("icosahedral-sphere", "Icosahedral sphere", IcosahedralSphere.Create(4));
WriteSvg("fibonacci-sphere", "Fibonacci sphere", FibonacciSphere.Create(162));
WriteSvg("fibonacci-voronoi-sphere", "Fibonacci Voronoi sphere", FibonacciVoronoiSphere.Create(128));
WriteSvg("fibonacci-voronoi-sphere-triangulated", "Triangulated Fibonacci Voronoi sphere", FibonacciVoronoiSphere.Create(128, triangulate: true));
WriteSvg("fibonacci-centroidal-voronoi-sphere", "Fibonacci centroidal Voronoi sphere after 10 Lloyd updates",
    FibonacciCentroidalVoronoiSphere.Create(128, iterations: 10));
WriteSvg("fibonacci-centroidal-voronoi-sphere-triangulated", "Triangulated Fibonacci centroidal Voronoi sphere after 10 Lloyd updates",
    FibonacciCentroidalVoronoiSphere.Create(128, iterations: 10, triangulate: true));
WriteSvg("goldberg-sphere", "Goldberg sphere (2, 1)", GoldbergSphere.Create(2, 1));
WriteSvg("goldberg-sphere-triangulated", "Triangulated Goldberg sphere (2, 1)", GoldbergSphere.Create(2, 1, triangulate: true));

void WriteSvg(string name, string title, Polyhedron3D mesh) {
    Vector3D view = new Vector3D(3, 2, 1.6).Normal;
    Vector3D up = new(0, 0, 1);
    Vector3D right = Vector3D.Cross(up, view).Normal;
    Vector3D screenUp = Vector3D.Cross(view, right);
    Vector3D light = (view - 0.9 * right + 1.1 * screenUp).Normal;

    (double X, double Y, double Z)[] projected = mesh.Vertex.Select(v => (
        X: center + scale * (double)Vector3D.Dot(right, v),
        Y: center - scale * (double)Vector3D.Dot(screenUp, v),
        Z: (double)Vector3D.Dot(view, v)
    )).ToArray();

    IOrderedEnumerable<(Cycle Face, Vector3D Normal)> visibleFaces = mesh.Faces
        .Zip(mesh.Planes, (face, plane) => (Face: face, Normal: plane.plane.Normal))
        .Where(item => Vector3D.Dot(item.Normal, view) > 0)
        .OrderBy(item => item.Face.Average(i => projected[i].Z));

    string path = Path.Combine(output.FullName, name + ".svg");
    using XmlWriter svg = XmlWriter.Create(path, new XmlWriterSettings { Indent = true, OmitXmlDeclaration = true, NewLineChars = "\n" });
    svg.WriteStartElement("svg", svgNamespace);
    svg.WriteAttributeString("width", "288");
    svg.WriteAttributeString("height", "288");
    svg.WriteAttributeString("viewBox", "0 0 288 288");
    svg.WriteElementString("title", svgNamespace, title);
    svg.WriteStartElement("g", svgNamespace);
    svg.WriteAttributeString("stroke", "#214f70");
    svg.WriteAttributeString("stroke-width", "0.85");
    svg.WriteAttributeString("stroke-linejoin", "round");

    foreach ((Cycle face, Vector3D normal) in visibleFaces) {
        double intensity = Math.Max(0, (double)Vector3D.Dot(light, normal));
        int r = (int)(80 + 104 * intensity);
        int g = (int)(143 + 86 * intensity);
        int b = (int)(183 + 62 * intensity);
        string points = string.Join(' ', face.Select(i =>
            string.Create(CultureInfo.InvariantCulture, $"{projected[i].X:F3},{projected[i].Y:F3}")));

        svg.WriteStartElement("polygon", svgNamespace);
        svg.WriteAttributeString("points", points);
        svg.WriteAttributeString("fill", $"#{r:x2}{g:x2}{b:x2}");
        svg.WriteEndElement();
    }

    svg.WriteEndElement();
    svg.WriteEndElement();
}
