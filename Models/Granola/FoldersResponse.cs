using System.Text.Json.Serialization;

namespace GranolaSyncBot.Models.Granola;


public class FoldersResponse
{
    [JsonPropertyName("folders")]
    public List<Folder> Folders { get; set; } = [];
    [JsonPropertyName("hasMore")]
    public bool HasMore { get; set; }
    [JsonPropertyName("cursor")]
    public string Cursor { get; set; } = string.Empty;
}