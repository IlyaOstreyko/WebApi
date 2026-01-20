using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;

namespace WebApp2.Models;

public partial class RoadForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("num_lch")]
    public int? NumLch { get; set; }
    [JsonPropertyName("classcode")]
    public string? Classcode { get; set; }
    [JsonPropertyName("priority")]
    public int? Priority { get; set; }

    [JsonPropertyName("geom_list")]
    public List<СoordinatesForGeom>? Geom { get; set; }
    public RoadForJSON(Road road)
    {
        Id = road.Id;
        NumLch = road.NumLch;
        Classcode = road.Classcode;
        Priority = road.Priority;
        if (road.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(road.Geom);
            Geom = coordinates;
        }
    }
}
