using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Лесные культуры(Layout11)
/// </summary>
public partial class ForestCultureForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("creation_year")]
    public int? CreationYear { get; set; }
    [JsonPropertyName("tillage_method")]
    public int? TillageMethod { get; set; }
    [JsonPropertyName("creation_method")]
    public int? CreationMethod { get; set; }
    [JsonPropertyName("row_spacing")]
    public decimal? RowSpacing { get; set; }
    [JsonPropertyName("spacing_in_row")]
    public decimal? SpacingInRow { get; set; }
    [JsonPropertyName("amount")]
    public decimal? Amount { get; set; }
    [JsonPropertyName("condition")]
    public int? Condition { get; set; }
    [JsonPropertyName("death_reason")]
    public int? DeathReason { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
