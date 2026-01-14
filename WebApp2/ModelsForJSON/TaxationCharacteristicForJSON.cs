using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Таксационная характеристика(Layout10)
/// </summary>
public partial class TaxationCharacteristicForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? OrderNumber { get; set; }

    public int? Layer { get; set; }

    public int? StructureCoeff { get; set; }

    public int? WoodSpecies { get; set; }

    public int? Age { get; set; }

    public int? Height { get; set; }

    public int? Diameter { get; set; }

    public int? MarketClass { get; set; }

    public int? Origin { get; set; }

    public decimal? Fullness { get; set; }

    public int? AreaCutSum { get; set; }

    public int? LayerStock { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
