using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace WebApp2.Models;

public partial class Compartment
{
    public int Id { get; set; }

    public int? NumLch { get; set; }

    public string? Classcode { get; set; }

    public string? NameCode { get; set; }

    public string? Name { get; set; }

    public int? NumKv { get; set; }

    public double? Area { get; set; }

    public double? Delta { get; set; }

    public double? Areadoc { get; set; }

    public string? Notice { get; set; }

    public Geometry? Geom { get; set; }
}
