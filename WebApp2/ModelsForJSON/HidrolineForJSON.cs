using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;

namespace WebApp2.Models;

public partial class HidrolineForJSON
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
    public HidrolineForJSON(Hidroline hidroline)
    {
        Id = hidroline.Id;
        NumLch = hidroline.NumLch;
        Classcode = hidroline.Classcode;
        Priority = hidroline.Priority;
        if (hidroline.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(hidroline.Geom);
            Geom = coordinates;
        }
    }
}
