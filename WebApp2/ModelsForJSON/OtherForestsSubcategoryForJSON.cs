using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Другие подкатегории лесов(Layout35)
/// </summary>
public partial class OtherForestsSubcategoryForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("first_forest_subcategory")]
    public int? FirstForestSubcategory { get; set; }
    [JsonPropertyName("second_forest_subcategory")]
    public int? SecondForestSubcategory { get; set; }
    [JsonPropertyName("third_forest_subcategory")]
    public int? ThirdForestSubcategory { get; set; }
    [JsonPropertyName("first_area")]
    public decimal? FirstArea { get; set; }
    [JsonPropertyName("second_area")]
    public decimal? SecondArea { get; set; }
    [JsonPropertyName("third_area")]
    public decimal? ThirdArea { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
