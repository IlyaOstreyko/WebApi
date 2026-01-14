using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Лесные культуры(Layout11)
/// </summary>
public partial class ForestCultureForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? OrderNumber { get; set; }

    public int? CreationYear { get; set; }

    public int? TillageMethod { get; set; }

    public int? CreationMethod { get; set; }

    public decimal? RowSpacing { get; set; }

    public decimal? SpacingInRow { get; set; }

    public decimal? Amount { get; set; }

    public int? Condition { get; set; }

    public int? DeathReason { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
