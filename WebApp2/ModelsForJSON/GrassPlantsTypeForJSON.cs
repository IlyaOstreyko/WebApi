using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Типы для &quot;Травянистые растения, ягодники&quot;(Layout14_dop)
/// </summary>
public partial class GrassPlantsTypeForJSON
{
    public int Id { get; set; }

    public long GrassPlantsId { get; set; }

    public int? Type { get; set; }

    public int? CoveragePercent { get; set; }

    //public virtual GrassPlant GrassPlants { get; set; } = null!;
}
