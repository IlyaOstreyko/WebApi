using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace WebApp2.Models_leshoz;

public partial class Forestry
{
    [JsonPropertyName("code")]
    public long Code { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("db_name")]
    public string? DbName { get; set; }
    [JsonPropertyName("version")]
    public string? Version { get; set; }
}
