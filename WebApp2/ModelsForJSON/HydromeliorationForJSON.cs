using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Гидромелиорация(Layout29)
/// </summary>
public partial class HydromeliorationForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("network_type")]
    public int? NetworkType { get; set; }
    [JsonPropertyName("commissioning_year")]
    public int? CommissioningYear { get; set; }
    [JsonPropertyName("land_type")]
    public int? LandType { get; set; }
    [JsonPropertyName("species")]
    public int? Species { get; set; }
    [JsonPropertyName("bonitet")]
    public string? Bonitet { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
