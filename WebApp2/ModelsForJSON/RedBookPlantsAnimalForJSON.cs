using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Растения и животные, занесенные в Красную книгу(Layout30)
/// </summary>
public partial class RedBookPlantsAnimalForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("first_feature")]
    public int? FirstFeature { get; set; }
    [JsonPropertyName("second_feature")]
    public int? SecondFeature { get; set; }
    [JsonPropertyName("third_feature")]
    public int? ThirdFeature { get; set; }
    [JsonPropertyName("fourth_feature")]
    public int? FourthFeature { get; set; }
    [JsonPropertyName("fifth_feature")]
    public int? FifthFeature { get; set; }
    [JsonPropertyName("sixth_feature")]
    public int? SixthFeature { get; set; }
    [JsonPropertyName("seventh_feature")]
    public int? SeventhFeature { get; set; }
    [JsonPropertyName("eighth_feature")]
    public int? EighthFeature { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
