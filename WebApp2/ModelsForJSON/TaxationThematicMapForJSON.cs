using System;
using System.Collections.Generic;

namespace WebApp2.Models;

public partial class TaxationThematicMapForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? LayerStock { get; set; }

    public decimal? Fullness { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
