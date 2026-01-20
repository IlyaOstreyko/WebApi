using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using WebApp2.ModelsForJSON;

namespace WebApp2.Models;

public partial class ForestCulturesAreaForJSON
{
    [JsonPropertyName("uid")]
    public string Uid { get; set; } = null!;
    [JsonPropertyName("num_lch")]
    public long? NumLch { get; set; }
    [JsonPropertyName("num_kv")]
    public string? NumKv { get; set; }
    [JsonPropertyName("area")]
    public double? Area { get; set; }
    [JsonPropertyName("leshos")]
    public long? Leshos { get; set; }
    [JsonPropertyName("num")]
    public string? Num { get; set; }
    [JsonPropertyName("usetype")]
    public string? Usetype { get; set; }
    [JsonPropertyName("cuttingtyp")]
    public string? Cuttingtyp { get; set; }
    [JsonPropertyName("fio")]
    public string? Fio { get; set; }
    [JsonPropertyName("date")]
    public string? Date { get; set; }
    [JsonPropertyName("info")]
    public string? Info { get; set; }
    [JsonPropertyName("num_vds")]
    public string? NumVds { get; set; }
    [JsonPropertyName("leshos_text")]
    public string? LeshosText { get; set; }
    [JsonPropertyName("lesnich_text")]
    public string? LesnichText { get; set; }
    [JsonPropertyName("vedomstvo_text")]
    public string? VedomstvoText { get; set; }

    //public MultiPolygon? Geom { get; set; }
    [JsonPropertyName("geom_list")]
    public List<СoordinatesForGeom>? Geom { get; set; }
    public ForestCulturesAreaForJSON(ForestCulturesArea forestCulturesArea)
    {
        Uid = forestCulturesArea.Uid;
        NumLch = forestCulturesArea.NumLch;
        NumKv = forestCulturesArea.NumKv;
        Area = forestCulturesArea.Area;
        Leshos = forestCulturesArea.Leshos;
        Num = forestCulturesArea.Num;
        Usetype = forestCulturesArea.Usetype;
        Cuttingtyp = forestCulturesArea.Cuttingtyp;
        Fio = forestCulturesArea.Fio;
        Date = forestCulturesArea.Date;
        Info = forestCulturesArea.Info;
        NumVds = forestCulturesArea.NumVds;
        LeshosText = forestCulturesArea.LeshosText;
        LesnichText = forestCulturesArea.LesnichText;
        VedomstvoText = forestCulturesArea.VedomstvoText;
        if (forestCulturesArea.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(forestCulturesArea.Geom);
            Geom = coordinates;
        }
    }
}
