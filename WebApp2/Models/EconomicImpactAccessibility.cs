using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Доступность для хозяйственного воздействия(Layout28)
/// </summary>
public partial class EconomicImpactAccessibility
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? AvailabilitySign { get; set; }

    public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
