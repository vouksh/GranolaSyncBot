using System.Text.Json.Serialization;

namespace GranolaSyncBot.Models.Granola;

public class Owner
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}