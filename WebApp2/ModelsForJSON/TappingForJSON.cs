using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Подсочка(Layout18)
/// </summary>
public partial class TappingForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? StartYear { get; set; }

    public int? EndYear { get; set; }

    public int? ActualEndYear { get; set; }

    public int? Condition { get; set; }

    public int? BadConditionReason { get; set; }

    public int? TechnViolation { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
