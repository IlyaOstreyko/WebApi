using System.Text.Json.Serialization;
using WebApp2.Models;

namespace WebApp2.ModelsForJSON
{
    public class LeshozForJSON
    {
        [JsonPropertyName("version_db")]
        public string? VersionBD { get; set; }
        [JsonPropertyName("date_update")]
        public string? DateUpdate { get; set; }
        [JsonPropertyName("num_lhz")]
        public string? NumLhz { get; set; }    
        [JsonPropertyName("code_lh")]
        public string? CodeLhz { get; set; }
        [JsonPropertyName("hidroline")]
        public List<HidrolineForJSON>? Hidroline { get; set; }
        [JsonPropertyName("hidropoly")]
        public List<HidropolyForJSON>? Hidropoly { get; set; }
        [JsonPropertyName("road")]
        public List<RoadForJSON>? Road { get; set; }
        [JsonPropertyName("forestry_borders")]
        public List<ForestryBorderForJSON>? ForestryBorder { get; set; }
        [JsonPropertyName("pp")]
        public List<PpForJSON>? Pp { get; set; }
        [JsonPropertyName("settlements")]
        public List<SettlementForJSON>? Settlements { get; set; }
        [JsonPropertyName("voz")]
        public List<VozForJSON>? Voz { get; set; }
        [JsonPropertyName("compartments_list")]        
        public List<CompartmentForJSON>? CompartmentsForJSON { get; set; }
    }
}
