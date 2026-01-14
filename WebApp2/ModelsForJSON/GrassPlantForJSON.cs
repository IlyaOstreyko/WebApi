using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Травянистые растения, ягодники(Layout14)
/// </summary>
public partial class GrassPlantForJSON
{
    public long Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? OrderNumber { get; set; }

    public int? AccountingCategory { get; set; }

    public virtual ICollection<GrassPlantsTypeForJSON> GrassPlantsTypes { get; set; } = new List<GrassPlantsTypeForJSON>();

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
