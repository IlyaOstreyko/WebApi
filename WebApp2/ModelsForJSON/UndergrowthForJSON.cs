using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Подрост(Layout31)
/// </summary>
public partial class UndergrowthForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("amount")]
    public decimal? Amount { get; set; }
    [JsonPropertyName("height")]
    public decimal? Height { get; set; }
    [JsonPropertyName("age")]
    public int? Age { get; set; }
    [JsonPropertyName("first_coefficient")]
    public int? FirstCoefficient { get; set; }
    [JsonPropertyName("first_species")]
    public int? FirstSpecies { get; set; }
    [JsonPropertyName("second_coefficient")]
    public int? SecondCoefficient { get; set; }
    [JsonPropertyName("second_species")]
    public int? SecondSpecies { get; set; }
    [JsonPropertyName("third_coefficient")]
    public int? ThirdCoefficient { get; set; }
    [JsonPropertyName("third_species")]
    public int? ThirdSpecies { get; set; }
    [JsonPropertyName("undergrowth_grade")]
    public int? UndergrowthGrade { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
