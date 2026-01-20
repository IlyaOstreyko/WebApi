using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Сельскохозяйственные земли(Layout17)
/// </summary>
public partial class AgriculturalLandForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("user_number")]
    public int? UserNumber { get; set; }
    [JsonPropertyName("land_quality")]
    public int? LandQuality { get; set; }
    [JsonPropertyName("type")]
    public int? Type { get; set; }
    [JsonPropertyName("condition")]
    public int? Condition { get; set; }
    [JsonPropertyName("species")]
    public int? Species { get; set; }
    [JsonPropertyName("overgrowth_percent")]
    public int? OvergrowthPercent { get; set; }
    [JsonPropertyName("yield")]
    public int? Yield { get; set; }
    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
