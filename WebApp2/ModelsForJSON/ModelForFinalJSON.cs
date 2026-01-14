using System.Text.Json.Serialization;

namespace WebApp2.ModelsForJSON
{
    public class ModelForFinalJSON
    {
        [JsonPropertyName("version_db")]
        public string? VersionBD { get; set; }
        [JsonPropertyName("date_update")]
        public string? DateUpdate { get; set; }
        [JsonPropertyName("compartments_list")]        
        public List<CompartmentForJSON>? CompartmentsForJSON { get; set; }
    }
}
