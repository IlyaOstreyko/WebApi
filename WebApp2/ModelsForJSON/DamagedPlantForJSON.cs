using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Повреждение насаждения(Layout12)
/// </summary>
public partial class DamagedPlantForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? OrderNumber { get; set; }

    public int? DamageType { get; set; }

    public int? DamageYear { get; set; }

    public int? DamagedSpecies { get; set; }

    public int? FirstPest { get; set; }

    public int? FirstDamageLevel { get; set; }

    public int? SecondPest { get; set; }

    public int? SecondDamageLevel { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
