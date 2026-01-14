using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Болота(Layout19)
/// </summary>
public partial class SwampForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? Type { get; set; }

    public int? Vegetation { get; set; }

    public int? PeatLayerCap { get; set; }

    public int? Species { get; set; }

    public int? OvergrowthPercent { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
