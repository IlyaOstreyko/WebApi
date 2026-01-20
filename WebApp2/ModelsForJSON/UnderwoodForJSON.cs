using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Подлесок(Layout32)
/// </summary>
public partial class UnderwoodForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("density_degree")]
    public int? DensityDegree { get; set; }
    [JsonPropertyName("first_species")]
    public int? FirstSpecies { get; set; }
    [JsonPropertyName("second_species")]
    public int? SecondSpecies { get; set; }
    [JsonPropertyName("third_species")]
    public int? ThirdSpecies { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
