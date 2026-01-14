using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Данные предыдущего лесоустройства(Layout27)
/// </summary>
public partial class PreviousForestManagementDatumForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? Subcompartment { get; set; }

    public decimal? Area { get; set; }

    public int? SoilCategory { get; set; }

    public int? StructureCoeff { get; set; }

    public int? DominantSpecies { get; set; }

    public int? MainSpecies { get; set; }

    public decimal? Fullness { get; set; }

    public int? DesignedEconomicEvent { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
