using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace WebApp2.Models;

public partial class ForestCulturesArea
{
    public string Uid { get; set; } = null!;

    public long? NumLch { get; set; }

    public string? NumKv { get; set; }

    public double? Area { get; set; }

    public long? Leshos { get; set; }

    public string? Num { get; set; }

    public string? Usetype { get; set; }

    public string? Cuttingtyp { get; set; }

    public string? Fio { get; set; }

    public string? Date { get; set; }

    public string? Info { get; set; }

    public string? NumVds { get; set; }

    public string? LeshosText { get; set; }

    public string? LesnichText { get; set; }

    public string? VedomstvoText { get; set; }

    public MultiPolygon? Geom { get; set; }
}
