using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Выполненные хозяйственные мероприятия(Layout15)
/// </summary>
public partial class CompletedEconomicEventForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? OrderNumber { get; set; }

    public int? Event { get; set; }

    public int? Year { get; set; }

    public int? WoodSpecies { get; set; }

    public int? Stock { get; set; }

    public int? ExecutionAnalysis { get; set; }

    public int? Grade { get; set; }

    public int? QualityReductionFactors { get; set; }

    public decimal? Area { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
