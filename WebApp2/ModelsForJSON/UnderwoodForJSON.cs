using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Подлесок(Layout32)
/// </summary>
public partial class UnderwoodForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? DensityDegree { get; set; }

    public int? FirstSpecies { get; set; }

    public int? SecondSpecies { get; set; }

    public int? ThirdSpecies { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
