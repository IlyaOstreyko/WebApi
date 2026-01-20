using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Подсочка(Layout18)
/// </summary>
public partial class TappingForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("start_year")]
    public int? StartYear { get; set; }
    [JsonPropertyName("end_year")]
    public int? EndYear { get; set; }
    [JsonPropertyName("actual_end_year")]
    public int? ActualEndYear { get; set; }
    [JsonPropertyName("condition")]
    public int? Condition { get; set; }
    [JsonPropertyName("bad_condition_reason")]
    public int? BadConditionReason { get; set; }
    [JsonPropertyName("techn_violation")]
    public int? TechnViolation { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
