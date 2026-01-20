using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Земли линейного протяжения(Layout13)
/// </summary>
public partial class LinearExtentLandForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("width")]
    public decimal? Width { get; set; }
    [JsonPropertyName("length")]
    public decimal? Length { get; set; }
    [JsonPropertyName("condition")]
    public int? Condition { get; set; }
    [JsonPropertyName("purpose")]
    public int? Purpose { get; set; }
    [JsonPropertyName("coverage_type")]
    public int? CoverageType { get; set; }
    [JsonPropertyName("road_width")]
    public decimal? RoadWidth { get; set; }
    [JsonPropertyName("season")]
    public int? Season { get; set; }
    [JsonPropertyName("length_with_event")]
    public decimal? LengthWithEvent { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
