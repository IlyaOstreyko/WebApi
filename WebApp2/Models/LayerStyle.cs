using System;
using System.Collections.Generic;

namespace WebApp2.Models;

public partial class LayerStyle
{
    public int Id { get; set; }

    public string? FTableCatalog { get; set; }

    public string? FTableSchema { get; set; }

    public string? FTableName { get; set; }

    public string? FGeometryColumn { get; set; }

    public string? Stylename { get; set; }

    public string? Styleqml { get; set; }

    public string? Stylesld { get; set; }

    public bool? Useasdefault { get; set; }

    public string? Description { get; set; }

    public string? Owner { get; set; }

    public string? Ui { get; set; }

    public DateTime? UpdateTime { get; set; }
}
