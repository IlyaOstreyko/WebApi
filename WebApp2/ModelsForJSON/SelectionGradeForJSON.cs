using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Селекционная оценка(Layout26)
/// </summary>
public partial class SelectionGradeForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("selection_grade")]
    public int? SelectionGrade1 { get; set; }

    //public virtual SubcompartmentCharacteristics  SubcompartmentCharacteristics { get; set; } = null!;
}
