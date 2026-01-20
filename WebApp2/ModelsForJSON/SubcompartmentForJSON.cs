using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using WebApp2.Models;

namespace WebApp2.ModelsForJSON;

public partial class SubcompartmentForJSON
{
    //subcompartment выдел

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("num_lch")]
    //[System.Text.Json.Serialization.JsonIgnore]
    public int? NumLch { get; set; }
    //[JsonPropertyName("classcode")]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? Classcode { get; set; }
    //[JsonPropertyName("name_code")]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? NameCode { get; set; }
    //[JsonPropertyName("name")]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? Name { get; set; }
    [JsonPropertyName("forestcode")]
    public int? Forestcode { get; set; }
    [JsonPropertyName("num_kv")]
    //[System.Text.Json.Serialization.JsonIgnore]
    public int? NumKv { get; set; }
    [JsonPropertyName("num_vd")]
    public int? NumVd { get; set; }
    [JsonPropertyName("num_sub_vd")]
    public int? NumSubVd { get; set; }
    [JsonPropertyName("area")]
    public decimal? Area { get; set; }
    [JsonPropertyName("delta")]
    public decimal? Delta { get; set; }
    [JsonPropertyName("areadoc")]
    public decimal? Areadoc { get; set; }
    //[JsonPropertyName("notice")]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? Notice { get; set; }
    [JsonPropertyName("num_lhz")]
    //[System.Text.Json.Serialization.JsonIgnore]
    public decimal? NumLhz { get; set; }
    //[JsonPropertyName("identity")]
    [System.Text.Json.Serialization.JsonIgnore]
    public string? Identity { get; set; }
    [JsonPropertyName("code_lh")]
    //[System.Text.Json.Serialization.JsonIgnore]
    public string? CodeLh { get; set; }
    //[JsonIgnore]
    [JsonPropertyName("geom_list")]
    public List<СoordinatesForGeom>? Geom { get; set; }
    [JsonPropertyName("subcompartments_characteristics")]
    public SubcompartmentCharacteristicsForJSON? SubcompartmentCharacteristicsForJSON { get; set; } = new SubcompartmentCharacteristicsForJSON();
    //[JsonPropertyName("subcompartments_сharacteristics_list")]
    //public List<SubcompartmentCharacteristicsForJSON>? SubcompartmentCharacteristicsForJSON { get; set; }
    public SubcompartmentForJSON(Subcompartment subcompartment)
    {
        Id = subcompartment.Id;
        NumLch = subcompartment.NumLch;
        NumKv = subcompartment.NumKv;
        NumVd = subcompartment.NumVd;
        Forestcode = subcompartment.Forestcode;
        NumSubVd = subcompartment.NumSubVd;
        NumLhz = subcompartment.NumLhz;
        Classcode = subcompartment.Classcode;
        Name = subcompartment.Name;
        NameCode = subcompartment.NameCode;
        Area = subcompartment.Area;
        Delta = subcompartment.Delta;
        Areadoc = subcompartment.Areadoc;
        Notice = subcompartment.Notice;
        Identity = subcompartment.Identity;
        CodeLh = subcompartment.CodeLh;
        if (subcompartment.Geom != null)
        {
            List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(subcompartment.Geom);
            Geom = coordinates;
        }
    }
}
