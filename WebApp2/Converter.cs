

using System.Globalization;
using System.Text.RegularExpressions;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;

namespace WebApp2
{
    public static class Converter
    {
        public static List<СoordinatesForGeom> ConvertGeomToСoordinates(Geometry geom)
        {
            List<СoordinatesForGeom> coordinates = new List<СoordinatesForGeom>();
            string geomToString = geom.ToString();
            var matches = Regex.Matches(geomToString, @"([-\d.]+)\s+([-\d.]+)");
            foreach (Match match in matches)
            {
                double longitude = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                double latitude = double.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
                coordinates.Add(new СoordinatesForGeom(latitude, longitude));
            }
            return coordinates;
        }
    }
}
