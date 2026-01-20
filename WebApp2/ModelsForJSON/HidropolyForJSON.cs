using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;

namespace WebApp2.Models;

public partial class HidropolyForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("num_lch")]
    public int? NumLch { get; set; }
    [JsonPropertyName("classcode")]
    public string? Classcode { get; set; }
    [JsonPropertyName("name_code")]
    public string? NameCode { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("width")]
    public decimal? Width { get; set; }
    [JsonPropertyName("notice")]
    public string? Notice { get; set; }

    [JsonPropertyName("geom_list")]
    public List<СoordinatesForGeom>? Geom { get; set; }
    public HidropolyForJSON(Hidropoly hidropoly)
    {
        Id = hidropoly.Id;
        NumLch = hidropoly.NumLch;
        Classcode = hidropoly.Classcode;
        NameCode = hidropoly.NameCode;
        Name = hidropoly.Name;
        Width = hidropoly.Width;
        Notice = hidropoly.Notice;
        if (hidropoly.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(hidropoly.Geom);
            Geom = coordinates;
        }
    }
}
