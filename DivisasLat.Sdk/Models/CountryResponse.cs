using System.Text.Json.Serialization;

namespace DivisasLat.Sdk.Models;

public class CountryResponse
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
