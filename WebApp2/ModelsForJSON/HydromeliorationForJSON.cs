using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Гидромелиорация(Layout29)
/// </summary>
public partial class HydromeliorationForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? NetworkType { get; set; }

    public int? CommissioningYear { get; set; }

    public int? LandType { get; set; }

    public int? Species { get; set; }

    public string? Bonitet { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
