namespace GranolaSyncBot.Models;

public record SyncHistory(DateTime Timestamp, string ChannelId, ulong UserId, bool SyncSuccessful)
{
    public Guid Id { get; init; } = Guid.NewGuid();
}