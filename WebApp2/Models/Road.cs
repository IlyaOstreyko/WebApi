using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace WebApp2.Models;

public partial class Road
{
    public int Id { get; set; }

    public int? NumLch { get; set; }

    public string? Classcode { get; set; }

    public int? Priority { get; set; }
    public Geometry? Geom { get; set; }
    //public MultiLineString? Geom { get; set; }
}
