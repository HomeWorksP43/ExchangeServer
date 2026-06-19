using System.Text.Json.Serialization;

namespace ExchangeServer;

public class ResponseData
{
    [JsonPropertyName("base")]
    public string Base { get; set; }
    
    [JsonPropertyName("date")]
    public string Date { get; set; }
    
    [JsonPropertyName("rates")]
    public Dictionary<string,decimal> Rates { get; set; }
    
    [JsonPropertyName("time_last_updated")]
    public long TimeLastUpdated { get; set; }
}