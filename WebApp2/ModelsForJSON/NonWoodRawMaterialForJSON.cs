using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Недревесное сырье(Layout16)
/// </summary>
public partial class NonWoodRawMaterialForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? OrderNumber { get; set; }

    public int? MaterialGroup { get; set; }

    public int? WoodSpecies { get; set; }

    public int? Age { get; set; }

    public decimal? Height { get; set; }

    public int? MeasureUnit { get; set; }

    public int? Yield { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
