using System.Text.Json.Serialization;

namespace GranolaSyncBot;

public struct Constants
{
    public struct Commands
    {
        public const string AssignApiKey = "set-api-key";
        public const string CheckApiKey = "check-api-key";
        public const string SyncCurrentChannel = "sync-current-channel";
        public const string SetSyncChannel = "set-sync-channel";
    }

    public struct CommandOptions
    {
        public const string ApiKey = "api-key";
        public const string FolderName = "folder-name";
        public const string LookBackDays = "look-back-days";
    }
}

[JsonSourceGenerationOptions(WriteIndented = true, GenerationMode = JsonSourceGenerationMode.Default)]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.Folder))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.FoldersResponse))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.NoteListItem))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.NoteListResponse))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.Owner))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.NoteResponse))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.Link))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.Invitee))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.FolderMembership))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.Attachment))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.Attendee))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.CalendarEvent))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.SpaceMembership))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.Speaker))]
[JsonSerializable(typeof(GranolaSyncBot.Models.Granola.Transcript))]
public partial class AppJsonContext : JsonSerializerContext
{
}