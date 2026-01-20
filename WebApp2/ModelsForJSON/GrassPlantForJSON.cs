using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebApp2.Models;

/// <summary>
/// Травянистые растения, ягодники(Layout14)
/// </summary>
public partial class GrassPlantForJSON
{
    [JsonPropertyName("id")]
    public long Id { get; set; }
    [JsonPropertyName("subcompartment_characteristics_id")]
    public long SubcompartmentCharacteristicsId { get; set; }
    [JsonPropertyName("order_number")]
    public int? OrderNumber { get; set; }
    [JsonPropertyName("accounting_category")]
    public int? AccountingCategory { get; set; }
    //public virtual ICollection<GrassPlantsTypeForJSON> GrassPlantsTypes { get; set; } = new List<GrassPlantsTypeForJSON>();
    [JsonPropertyName("grass_plants_types")]    
    public virtual GrassPlantsTypeForJSON GrassPlantsTypes { get; set; } = new GrassPlantsTypeForJSON();

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
