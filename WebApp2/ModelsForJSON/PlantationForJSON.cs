using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Плантации(Layout25)
/// </summary>
public partial class PlantationForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? Purpose { get; set; }

    public int? LayingYear { get; set; }

    public decimal? RowSpacing { get; set; }

    public decimal? SpacingInRow { get; set; }

    public decimal? TreeAmount { get; set; }

    public decimal? Area { get; set; }

    public string? Pl25 { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
