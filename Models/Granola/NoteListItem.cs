using System.Text.Json.Serialization;

namespace GranolaSyncBot.Models.Granola;

public class NoteListItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    [JsonPropertyName("object")]
    public string ObjectType { get; set; } = string.Empty;
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    [JsonPropertyName("owner")]
    public Owner Owner { get; set; } = null!;
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }
    [JsonPropertyName("deleted_at")]
    public DateTime? DeletedAt { get; set; }
}