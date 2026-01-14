using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Другие подкатегории лесов(Layout35)
/// </summary>
public partial class OtherForestsSubcategoryForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? FirstForestSubcategory { get; set; }

    public int? SecondForestSubcategory { get; set; }

    public int? ThirdForestSubcategory { get; set; }

    public decimal? FirstArea { get; set; }

    public decimal? SecondArea { get; set; }

    public decimal? ThirdArea { get; set; }

    //public virtual SubcompartmentCharacteristics SubcompartmentCharacteristics { get; set; } = null!;
}
