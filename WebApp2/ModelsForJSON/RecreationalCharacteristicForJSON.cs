using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Рекреационная характеристика(Layout21)
/// </summary>
public partial class RecreationalCharacteristicForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? LandscapeType { get; set; }

    public int? AestheticGrade { get; set; }

    public int? SanitaryGrade { get; set; }

    public int? Passability { get; set; }

    public int? DigressionStage { get; set; }

    public int? SmallArchitForms { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
