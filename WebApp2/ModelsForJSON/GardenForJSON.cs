using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Сады(Layout22)
/// </summary>
public partial class GardenForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("category")]
    public int? Category { get; set; }
    [JsonPropertyName("laying_year")]
    public int? LayingYear { get; set; }
    [JsonPropertyName("species")]
    public int? Species { get; set; }
    [JsonPropertyName("row_spacing")]
    public decimal? RowSpacing { get; set; }
    [JsonPropertyName("spacing_in_row")]
    public decimal? SpacingInRow { get; set; }
    [JsonPropertyName("tree_amount")]
    public int? TreeAmount { get; set; }
    [JsonPropertyName("fertile_tree_amount")]
    public int? FertileTreeAmount { get; set; }
    [JsonPropertyName("yield")]
    public int? Yield { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
