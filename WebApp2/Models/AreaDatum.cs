using System;
using System.Collections.Generic;

namespace WebApp2.Models;

public partial class AreaDatum
{
    public Guid AreaUid { get; set; }

    public short TableType { get; set; }

    public short CoordType { get; set; }

    public string BindingPointX { get; set; } = null!;

    public string BindingPointY { get; set; } = null!;

    public float? MagneticInclination { get; set; }
}
