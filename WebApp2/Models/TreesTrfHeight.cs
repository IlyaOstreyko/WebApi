using System;
using System.Collections.Generic;

namespace WebApp2.Models;

public partial class TreesTrfHeight
{
    public Guid AreaUuid { get; set; }

    public short CodeSpecies { get; set; }

    public short CodeTrfHeight { get; set; }

    public long Id { get; set; }
}
