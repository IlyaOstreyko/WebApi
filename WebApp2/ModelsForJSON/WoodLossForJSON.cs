using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Потери древесины(Layout20)
/// </summary>
public partial class WoodLossForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("category")]
    public int? Category { get; set; }
    [JsonPropertyName("aband_wood_place")]
    public int? AbandWoodPlace { get; set; }
    [JsonPropertyName("species")]
    public int? Species { get; set; }
    [JsonPropertyName("stock")]
    public int? Stock { get; set; }
    [JsonPropertyName("liquid_stock")]
    public int? LiquidStock { get; set; }
    [JsonPropertyName("business_stock")]
    public int? BusinessStock { get; set; }
    [JsonPropertyName("losses_area")]
    public decimal? LossesArea { get; set; }
    [JsonPropertyName("small_wood_volume")]
    public decimal? SmallWoodVolume { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
