using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Таксационная характеристика(Layout10)
/// </summary>
public partial class TaxationCharacteristicForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("layer")]
    public int? Layer { get; set; }
    [JsonPropertyName("structure_coeff")]
    public int? StructureCoeff { get; set; }
    [JsonPropertyName("wood_species")]
    public int? WoodSpecies { get; set; }
    [JsonPropertyName("age")]
    public int? Age { get; set; }
    [JsonPropertyName("height")]
    public int? Height { get; set; }
    [JsonPropertyName("diameter")]
    public int? Diameter { get; set; }
    [JsonPropertyName("market_class")]
    public int? MarketClass { get; set; }
    [JsonPropertyName("origin")]
    public int? Origin { get; set; }
    [JsonPropertyName("fullness")]
    public decimal? Fullness { get; set; }
    [JsonPropertyName("area_cut_sum")]
    public int? AreaCutSum { get; set; }
    [JsonPropertyName("layer_stock")]
    public int? LayerStock { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
