using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Рекреационная характеристика(Layout21)
/// </summary>
public partial class RecreationalCharacteristicForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("landscape_type")]
    public int? LandscapeType { get; set; }
    [JsonPropertyName("aesthetic_grade")]
    public int? AestheticGrade { get; set; }
    [JsonPropertyName("sanitary_grade")]
    public int? SanitaryGrade { get; set; }
    [JsonPropertyName("passability")]
    public int? Passability { get; set; }
    [JsonPropertyName("digression_stage")]
    public int? DigressionStage { get; set; }
    [JsonPropertyName("small_archit_forms")]
    public int? SmallArchitForms { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
