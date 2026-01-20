using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;
using Newtonsoft.Json;
using WebApp2.Models;

namespace WebApp2.ModelsForJSON
{

    //
    public class CompartmentForJSON
    {
        // compartment квартал
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("num_lch")]
        public int? NumLch { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public string? Classcode { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public string? NameCode { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public string? Name { get; set; }
        [JsonPropertyName("num_kv")]
        public int? NumKv { get; set; }
        [JsonPropertyName("area")]
        public double? Area { get; set; }
        [JsonPropertyName("delta")]
        public double? Delta { get; set; }
        [JsonPropertyName("areadoc")]
        public double? Areadoc { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public string? Notice { get; set; }
        [JsonPropertyName("geom_list")]
        public List<СoordinatesForGeom>? Geom { get; set; }
        [JsonPropertyName("forest_cultures_area_list")]
        public List<ForestCulturesAreaForJSON>? ForestCulturesAreasForJSON { get; set; }
        [JsonPropertyName("subcompartments_list")]
        public List<SubcompartmentForJSON>? SubcompartmentsForJSON { get; set; }
        public CompartmentForJSON(Compartment compartment)
        {
            Id = compartment.Id;
            NumLch = compartment.NumLch;
            Classcode = compartment.Classcode;
            NameCode = compartment.NameCode;
            Name = compartment.Name;
            NumKv = compartment.NumKv;
            Area = compartment.Area;
            Delta = compartment.Delta;
            Areadoc = compartment.Areadoc;
            Notice = compartment.Notice;
            if (compartment.Geom != null)
            {
                List<СoordinatesForGeom> coordinates = Converter.ConvertGeomToСoordinates(compartment.Geom);
                Geom = coordinates;
            }
        }
    }

}
