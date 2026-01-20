using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

public partial class TaxationThematicMapForJSON
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("layer_stock")]
    public int? LayerStock { get; set; }
    [JsonPropertyName("fullness")]
    public decimal? Fullness { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
