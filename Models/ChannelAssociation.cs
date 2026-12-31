namespace GranolaSyncBot.Models;

public record ChannelAssociation(ulong UserId, string FolderId, string ChannelName)
{
    public Guid Id { get; init; } = Guid.NewGuid();
}