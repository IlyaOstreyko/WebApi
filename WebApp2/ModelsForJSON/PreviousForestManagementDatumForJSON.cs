using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Данные предыдущего лесоустройства(Layout27)
/// </summary>
public partial class PreviousForestManagementDatumForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("subcompartment")]
    public int? Subcompartment { get; set; }
    [JsonPropertyName("area")]
    public decimal? Area { get; set; }
    [JsonPropertyName("soil_category")]
    public int? SoilCategory { get; set; }
    [JsonPropertyName("structure_coeff")]
    public int? StructureCoeff { get; set; }
    [JsonPropertyName("dominant_species")]
    public int? DominantSpecies { get; set; }
    [JsonPropertyName("main_species")]
    public int? MainSpecies { get; set; }
    [JsonPropertyName("fullness")]
    public decimal? Fullness { get; set; }
    [JsonPropertyName("designed_economic_event")]
    public int? DesignedEconomicEvent { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
