using System.Text.Json.Serialization;

namespace Domain;

public class OvenJson
{
    [JsonPropertyName("mac_address")]
    public required string MacAddress { get; set; }
    
    [JsonPropertyName("ts")]
    public required DateTime TS { get; set; }
    
    [JsonPropertyName("temperature")]
    public required double Temperature { get; set; }
}