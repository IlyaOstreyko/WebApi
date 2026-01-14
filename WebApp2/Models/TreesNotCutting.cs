using System;
using System.Collections.Generic;

namespace WebApp2.Models;

public partial class TreesNotCutting
{
    public Guid AreaUuid { get; set; }

    public short CodeSpecies { get; set; }

    public short SeedTypeCode { get; set; }

    public short SeedDmr { get; set; }

    public short? SeedCount { get; set; }

    public string? SeedNumber { get; set; }

    public int Id { get; set; }
}
