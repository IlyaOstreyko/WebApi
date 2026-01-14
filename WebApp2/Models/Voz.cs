using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace WebApp2.Models;

public partial class Voz
{
    public int Pkey { get; set; }

    public double? Id { get; set; }

    public string? Name { get; set; }

    public Geometry? Geom { get; set; }
}
