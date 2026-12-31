using GranolaSyncBot.Models;
using LiteDB;

namespace GranolaSyncBot.Services;

public class LocalDbService
{
    private readonly LiteDatabase _db;
    private readonly ILogger<LocalDbService> _logger;
    private readonly StringEncryptionService _encryptionService;

    public LocalDbService(ILogger<LocalDbService> logger, StringEncryptionService encryptionService)
    {
        Directory.CreateDirectory("Data");
        _logger = logger;
        _encryptionService = encryptionService;
        _db = new LiteDatabase("Data/GranolaSyncBot.db");
        _db.GetCollection<ApiKeyAssociation>().EnsureIndex(x => x.ApiKey, true);
        _db.GetCollection<SyncHistory>().EnsureIndex(x => x.Id, true);
        _db.GetCollection<ChannelAssociation>().EnsureIndex(x => x.Id, true);
    }

    public void SaveSyncHistory(SyncHistory history)
    {
        var collection = _db.GetCollection<SyncHistory>();
        collection.Insert(history);
        _logger.LogInformation("Inserted sync history for user {UserId} at {Timestamp}", history.UserId, history.Timestamp);
    }

    public DateTime? GetLastSyncDate(ulong userId, string channelId)
    {
        var collection = _db.GetCollection<SyncHistory>();
        var lastSync = collection.Find(x => x.UserId == userId && x.ChannelId == channelId)
                                 .OrderByDescending(x => x.Timestamp)
                                 .FirstOrDefault();
        return lastSync?.Timestamp;
    }

    public void SaveApiKeyAssociation(ulong userId, string apiKey)
    {
        var collection = _db.GetCollection<ApiKeyAssociation>();
        var encryptedApiKey = _encryptionService.Encrypt(apiKey);
        var existingAssociation = collection.FindOne(x => x.UserId == userId);
        if (existingAssociation != null)
        {
            existingAssociation.ApiKey = encryptedApiKey;
            collection.Update(existingAssociation);
            _logger.LogInformation("Updated API key for user {UserId}", userId);
        }
        else
        {
            var newAssociation = new ApiKeyAssociation(encryptedApiKey, userId);
            collection.Insert(newAssociation);
            _logger.LogInformation("Inserted new API key for user {UserId}", userId);
        }
    }

    public string? GetApiKeyByUserId(ulong userId)
    {
        var collection = _db.GetCollection<ApiKeyAssociation>();
        var association = collection.FindOne(x => x.UserId == userId);
        return association == null ? null : _encryptionService.Decrypt(association.ApiKey);
    }

    public void SaveChannelAssociation(ChannelAssociation association)
    {
        var collection = _db.GetCollection<ChannelAssociation>();
        var existing = collection.FindOne(x => x.UserId == association.UserId && x.ChannelId == association.ChannelId);
        if (existing != null)
        {
            collection.Update(association);
            _logger.LogInformation("Updated channel association for user {UserId} and channel {FolderId}", association.UserId, association.FolderId);
        }
        else
        {
            collection.Insert(association);
            _logger.LogInformation("Inserted channel association for user {UserId} and channel {FolderId}", association.UserId, association.FolderId);
        }
    }

    public string? GetFolderIdByUserIdAndChannelId(ulong userId, ulong channelId)
    {
        var collection = _db.GetCollection<ChannelAssociation>();
        var association = collection.FindOne(x => x.UserId == userId && x.ChannelId == channelId);
        return association?.FolderId;
    }
}