using System.Text.Json.Serialization;

namespace GranolaSyncBot.Models.Granola;


public class NoteListResponse
{
    [JsonPropertyName("notes")]
    public List<NoteListItem> Notes { get; set; } = [];

    [JsonPropertyName("hasMore")] 
    public bool HasMore { get; set; } = false;

    [JsonPropertyName("cursor")] 
    public string Cursor { get; set; } = string.Empty;
}