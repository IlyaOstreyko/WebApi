using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;

namespace WebApp2.Models;

public partial class PpForJSON
{
    [JsonPropertyName("pkey")] 
    public int Pkey { get; set; }
    [JsonPropertyName("id")]
    public double? Id { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    //public Geometry? Geom { get; set; }
    [JsonPropertyName("geom_list")]
    public List<СoordinatesForGeom>? Geom { get; set; }
    public PpForJSON(Pp pp)
    {
        Pkey = pp.Pkey;
        Id = pp.Id;
        Name = pp.Name;
        if (pp.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(pp.Geom);
            Geom = coordinates;
        }
    }
}
