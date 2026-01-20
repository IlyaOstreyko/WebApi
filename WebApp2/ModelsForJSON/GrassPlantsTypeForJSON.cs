using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Типы для &quot;Травянистые растения, ягодники&quot;(Layout14_dop)
/// </summary>
public partial class GrassPlantsTypeForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("grass_plants_id")]
    public long GrassPlantsId { get; set; }
    [JsonPropertyName("type")]
    public int? Type { get; set; }
    [JsonPropertyName("coverage_percent")]
    public int? CoveragePercent { get; set; }

    //public virtual GrassPlant GrassPlants { get; set; } = null!;
}
