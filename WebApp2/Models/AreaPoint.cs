using System;
using System.Collections.Generic;

namespace WebApp2.Models;

public partial class AreaPoint
{
    public Guid AreaUid { get; set; }

    public int PointNumber { get; set; }

    public string PointX { get; set; } = null!;

    public string PointY { get; set; } = null!;

    public string PointType { get; set; } = null!;
}
