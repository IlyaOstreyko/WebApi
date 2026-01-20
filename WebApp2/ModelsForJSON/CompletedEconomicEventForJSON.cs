using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Выполненные хозяйственные мероприятия(Layout15)
/// </summary>
public partial class CompletedEconomicEventForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("event")]
    public int? Event { get; set; }
    [JsonPropertyName("year")]
    public int? Year { get; set; }
    [JsonPropertyName("wood_species")]
    public int? WoodSpecies { get; set; }
    [JsonPropertyName("stock")]
    public int? Stock { get; set; }
    [JsonPropertyName("execution_analysis")]
    public int? ExecutionAnalysis { get; set; }
    [JsonPropertyName("grade")]
    public int? Grade { get; set; }
    [JsonPropertyName("quality_reduction_factors")]
    public int? QualityReductionFactors { get; set; }
    [JsonPropertyName("area")]
    public decimal? Area { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
