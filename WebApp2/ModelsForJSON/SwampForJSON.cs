using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Болота(Layout19)
/// </summary>
public partial class SwampForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("type")]
    public int? Type { get; set; }
    [JsonPropertyName("vegetation")]
    public int? Vegetation { get; set; }
    [JsonPropertyName("peat_layer_cap")]
    public int? PeatLayerCap { get; set; }
    [JsonPropertyName("species")]
    public int? Species { get; set; }
    [JsonPropertyName("overgrowth_percent")]
    public int? OvergrowthPercent { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
