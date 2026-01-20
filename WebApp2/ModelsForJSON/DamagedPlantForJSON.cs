using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Повреждение насаждения(Layout12)
/// </summary>
public partial class DamagedPlantForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("damage_type")]
    public int? DamageType { get; set; }
    [JsonPropertyName("damage_year")]
    public int? DamageYear { get; set; }
    [JsonPropertyName("damaged_species")]
    public int? DamagedSpecies { get; set; }
    [JsonPropertyName("first_pest")]
    public int? FirstPest { get; set; }
    [JsonPropertyName("first_damage_level")]
    public int? FirstDamageLevel { get; set; }
    [JsonPropertyName("second_pest")]
    public int? SecondPest { get; set; }
    [JsonPropertyName("second_damage_level")]
    public int? SecondDamageLevel { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
