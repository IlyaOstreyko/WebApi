using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Сады(Layout22)
/// </summary>
public partial class GardenForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? Category { get; set; }

    public int? LayingYear { get; set; }

    public int? Species { get; set; }

    public decimal? RowSpacing { get; set; }

    public decimal? SpacingInRow { get; set; }

    public int? TreeAmount { get; set; }

    public int? FertileTreeAmount { get; set; }

    public int? Yield { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
