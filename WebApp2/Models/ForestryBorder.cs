using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace WebApp2.Models;

public partial class ForestryBorder
{
    public int Id { get; set; }

    public MultiLineString? Geom { get; set; }
}
