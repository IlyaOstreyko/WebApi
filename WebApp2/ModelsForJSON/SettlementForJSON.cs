using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;

namespace WebApp2.Models;

public partial class SettlementForJSON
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
    [JsonPropertyName("notice")]
    public string? Notice { get; set; }

    //public Geometry? Geom { get; set; }
    [JsonPropertyName("geom_list")]
    public List<СoordinatesForGeom>? Geom { get; set; }
    public SettlementForJSON(Settlement settlement)
    {
        Id = settlement.Id;
        NumLch = settlement.NumLch;
        Classcode = settlement.Classcode;
        NameCode = settlement.NameCode;
        Name = settlement.Name;
        Notice = settlement.Notice;
        if (settlement.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(settlement.Geom);
            Geom = coordinates;
        }
    }
}
