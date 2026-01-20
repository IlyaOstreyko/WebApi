using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApp2.Models;

public partial class ForestryBorderForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("geom_list")]
    public List<СoordinatesForGeom>? Geom { get; set; }
    //public MultiLineString? Geom { get; set; }
    public ForestryBorderForJSON(ForestryBorder forestryBorder)
    {
        Id = forestryBorder.Id;
        if (forestryBorder.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(forestryBorder.Geom);
            Geom = coordinates;
        }
    }
}
