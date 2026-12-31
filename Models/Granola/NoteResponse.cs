using System.Text.Json.Serialization;

namespace GranolaSyncBot.Models.Granola;


public class NoteResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;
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
    [JsonPropertyName("web_url")]
    public string WebUrl { get; set; } = string.Empty;
    [JsonPropertyName("calendar_event")]
    public CalendarEvent? CalendarEvent { get; set; }
    [JsonPropertyName("attachments")]
    public List<Attachment> Attachments { get; set; } = [];
    [JsonPropertyName("attendees")]
    public List<Attendee> Attendees { get; set; } = [];
    [JsonPropertyName("folder_membership")]
    public List<FolderMembership> FolderMembership { get; set; } = [];
    [JsonPropertyName("summary_text")]
    public string SummaryText { get; set; } = string.Empty;
    [JsonPropertyName("summary_markdown")]
    public string SummaryMarkdown { get; set; } = string.Empty;
    [JsonPropertyName("private_notes_text")]
    public string PrivateNotesText { get; set; } = string.Empty;
    [JsonPropertyName("private_notes_markdown")]
    public string PrivateNotesMarkdown { get; set; } = string.Empty;
    [JsonPropertyName("transcript")]
    public List<Transcript> Transcript { get; set; } = [];
    [JsonPropertyName("space_membership")]
    public List<SpaceMembership> SpaceMembership { get; set; } = [];
    [JsonPropertyName("links")]
    public List<Link> Links { get; set; } = [];
}

public class CalendarEvent
{
    [JsonPropertyName("event_title")]
    public string EventTitle { get; set; } = string.Empty;
    [JsonPropertyName("invitees")]
    public List<Invitee> Invitees { get; set; } = [];
    [JsonPropertyName("organiser")]
    public string Organiser { get; set; } = string.Empty;
    [JsonPropertyName("calendar_event_id")]
    public string CalendarEventId { get; set; } = string.Empty;
    [JsonPropertyName("scheduled_start_time")]
    public DateTime ScheduledStartTime { get; set; }
    [JsonPropertyName("scheduled_end_time")]
    public DateTime ScheduledEndTime { get; set; }
}

public class Invitee
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}

public class Attachment
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    [JsonPropertyName("width")]
    public int Width { get; set; }
    [JsonPropertyName("height")]
    public int Height { get; set; }
    [JsonPropertyName("url_expires_at")]
    public DateTime UrlExpiresAt { get; set; }
    [JsonPropertyName("captured_at")]
    public DateTime CapturedAt { get; set; }
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}

public class Attendee
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}

public class FolderMembership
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

public class Transcript
{
    [JsonPropertyName("speaker")]
    public Speaker? Speaker { get; set; }
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
    [JsonPropertyName("start_time")]
    public DateTime StartTime { get; set; }
    [JsonPropertyName("end_time")]
    public DateTime EndTime { get; set; }
}

public class Speaker
{
    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;
    [JsonPropertyName("attribution")]
    public string Attribution { get; set; } = string.Empty;
}

public class SpaceMembership
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class Link
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;
}
