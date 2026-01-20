using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;

namespace WebApp2.Models;

public partial class VozForJSON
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
    public VozForJSON(Voz voz)
    {
        Pkey = voz.Pkey;
        Id = voz.Id;
        Name = voz.Name;
        if (voz.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(voz.Geom);
            Geom = coordinates;
        }
    }
}
