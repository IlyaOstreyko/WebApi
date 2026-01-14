using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Потери древесины(Layout20)
/// </summary>
public partial class WoodLossForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? OrderNumber { get; set; }

    public int? Category { get; set; }

    public int? AbandWoodPlace { get; set; }

    public int? Species { get; set; }

    public int? Stock { get; set; }

    public int? LiquidStock { get; set; }

    public int? BusinessStock { get; set; }

    public decimal? LossesArea { get; set; }

    public decimal? SmallWoodVolume { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
