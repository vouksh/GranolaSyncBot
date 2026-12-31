namespace GranolaSyncBot.Models;

public record ApiKeyAssociation
{
    public Guid Id { get; init; }
    public string ApiKey { get; set; } = string.Empty;
    public ulong UserId { get; init; }
    public ApiKeyAssociation(string apiKey, ulong userId)
    {
        Id = Guid.NewGuid();
        ApiKey = apiKey;
        UserId = userId;
    }
}