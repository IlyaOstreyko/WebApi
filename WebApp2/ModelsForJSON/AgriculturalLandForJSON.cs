using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Сельскохозяйственные земли(Layout17)
/// </summary>
public partial class AgriculturalLandForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? UserNumber { get; set; }

    public int? LandQuality { get; set; }

    public int? Type { get; set; }

    public int? Condition { get; set; }

    public int? Species { get; set; }

    public int? OvergrowthPercent { get; set; }

    public int? Yield { get; set; }
    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
