using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Земли линейного протяжения(Layout13)
/// </summary>
public partial class LinearExtentLandForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? OrderNumber { get; set; }

    public decimal? Width { get; set; }

    public decimal? Length { get; set; }

    public int? Condition { get; set; }

    public int? Purpose { get; set; }

    public int? CoverageType { get; set; }

    public decimal? RoadWidth { get; set; }

    public int? Season { get; set; }

    public decimal? LengthWithEvent { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
