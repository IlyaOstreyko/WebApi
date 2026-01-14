using System;
using System.Collections.Generic;

namespace WebApp2.Models;

/// <summary>
/// Селекционная оценка(Layout26)
/// </summary>
public partial class SelectionGradeForJSON
{
    public int Id { get; set; }

    public long SubcompartmentCharacteristicsId { get; set; }

    public int? SelectionGrade1 { get; set; }

    //public virtual SubcompartmentCharacteristics  SubcompartmentCharacteristics { get; set; } = null!;
}
