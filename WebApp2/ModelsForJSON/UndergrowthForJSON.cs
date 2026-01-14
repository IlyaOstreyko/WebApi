using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Подрост(Layout31)
/// </summary>
public partial class UndergrowthForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public decimal? Amount { get; set; }

    public decimal? Height { get; set; }

    public int? Age { get; set; }

    public int? FirstCoefficient { get; set; }

    public int? FirstSpecies { get; set; }

    public int? SecondCoefficient { get; set; }

    public int? SecondSpecies { get; set; }

    public int? ThirdCoefficient { get; set; }

    public int? ThirdSpecies { get; set; }

    public int? UndergrowthGrade { get; set; }

    public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
