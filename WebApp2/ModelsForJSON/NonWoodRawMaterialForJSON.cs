using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Недревесное сырье(Layout16)
/// </summary>
public partial class NonWoodRawMaterialForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("material_group")]
    public int? MaterialGroup { get; set; }
    [JsonPropertyName("wood_species")]
    public int? WoodSpecies { get; set; }
    [JsonPropertyName("age")]
    public int? Age { get; set; }
    [JsonPropertyName("height")]
    public decimal? Height { get; set; }
    [JsonPropertyName("measure_unit")]
    public int? MeasureUnit { get; set; }
    [JsonPropertyName("yield")]
    public int? Yield { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
