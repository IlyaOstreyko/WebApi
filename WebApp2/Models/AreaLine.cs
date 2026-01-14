using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace WebApp2.Models;

public partial class AreaLine
{
    public MultiLineString? Geom { get; set; }

    public string Uid { get; set; } = null!;
}
