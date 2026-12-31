using System.Text.Json.Serialization;

namespace GranolaSyncBot.Models.Granola;

public class Folder
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("parent_folder_id")]
    public string ParentFolderId { get; set; } = string.Empty;
    [JsonPropertyName("space_id")]
    public string SpaceId { get; set; } = string.Empty;
}