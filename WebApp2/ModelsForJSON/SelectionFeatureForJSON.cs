using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Особенности выдела(Layout23)
/// </summary>
public partial class SelectionFeatureForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? FirstFeature { get; set; }

    public int? SecondFeature { get; set; }

    public int? ThirdFeature { get; set; }

    public int? FourthFeature { get; set; }

    public int? FifthFeature { get; set; }

    public int? SixthFeature { get; set; }

    public int? SeventhFeature { get; set; }

    public int? EighthFeature { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
