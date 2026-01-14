using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NetTopologySuite.Geometries;

namespace WebApp2.Models;

public partial class Subcompartment
{
    public int Id { get; set; }

    public int? NumLch { get; set; }

    public string? Classcode { get; set; }

    public string? NameCode { get; set; }

    public string? Name { get; set; }

    public int? Forestcode { get; set; }

    public int? NumKv { get; set; }

    public int? NumVd { get; set; }

    public int? NumSubVd { get; set; }

    public decimal? Area { get; set; }

    public decimal? Delta { get; set; }

    public decimal? Areadoc { get; set; }

    public string? Notice { get; set; }

    public decimal? NumLhz { get; set; }

    public string? Identity { get; set; }

    public string? CodeLh { get; set; }
    [JsonIgnore]
    public Geometry? Geom { get; set; }
}
