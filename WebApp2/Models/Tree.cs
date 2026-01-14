using System;
using System.Collections.Generic;

namespace WebApp2.Models;

public partial class Tree
{
    public int IdEnum { get; set; }

    public Guid AreaUuid { get; set; }

    public int CodeSpecies { get; set; }

    public int Dmr { get; set; }

    public int NumInd { get; set; }

    public int NumFuel { get; set; }
}
