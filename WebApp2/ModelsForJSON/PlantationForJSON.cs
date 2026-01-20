using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Плантации(Layout25)
/// </summary>
public partial class PlantationForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("purpose")]
    public int? Purpose { get; set; }
    [JsonPropertyName("laying_year")]
    public int? LayingYear { get; set; }
    [JsonPropertyName("row_spacing")]
    public decimal? RowSpacing { get; set; }
    [JsonPropertyName("spacing_in_row")]
    public decimal? SpacingInRow { get; set; }
    [JsonPropertyName("tree_amount")]
    public decimal? TreeAmount { get; set; }
    [JsonPropertyName("area")]
    public decimal? Area { get; set; }
    [JsonPropertyName("pl25")]
    public string? Pl25 { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
