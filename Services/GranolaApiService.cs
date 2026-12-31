using GranolaSyncBot.Models.Granola;

namespace GranolaSyncBot.Services;

public class GranolaApiService(ILogger<GranolaApiService> logger, HttpClient httpClient)
{
    private const string DateFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";
    public async Task<NoteListResponse?> GetNotesForFolder(string folderId, string apiKey, DateTime? since = null)
    {
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        var createdBefore = since ?? DateTime.UtcNow.AddDays(-14); // Default to last 14 days if not provided
        var dateString = createdBefore.ToString(DateFormat);
        return await httpClient.GetFromJsonAsync<NoteListResponse>($"https://public-api.granola.ai/v1/notes?folder_id={folderId}&created_after={dateString}&page_size=10", AppJsonContext.Default.NoteListResponse);
    }

    public async Task<Folder?> GetFolder(string channelName, string apiKey, string? cursor = null)
    {
        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
            var channelsResponse = await httpClient.GetAsync("https://public-api.granola.ai/v1/folders?page_size=10");
            if (!channelsResponse.IsSuccessStatusCode)
            {
                return null;
            }
            var channelsResponseContent = await channelsResponse.Content.ReadFromJsonAsync<FoldersResponse>(AppJsonContext.Default.FoldersResponse);
            if (channelsResponseContent == null)
            {
                logger.LogError("Failed to deserialize folders response.");
                return null;
            }
            var folder = channelsResponseContent.Folders.FirstOrDefault(c => c.Name.Equals(channelName, StringComparison.OrdinalIgnoreCase));
            switch (folder)
            {
                case null when !channelsResponseContent.HasMore:
                    logger.LogError("Folder '{FolderName}' not found.", channelName);
                    break;
                case null when channelsResponseContent.HasMore:
                    logger.LogInformation("Folder '{FolderName}' not found in current page. Fetching next page.", channelName);
                    return await GetFolder(channelName, apiKey, channelsResponseContent.Cursor);
            }
            return folder;
        }
        catch (HttpRequestException hrex)
        {
            logger.LogError(hrex, "Error fetching folders");
        }
        return null;
    }

    public async Task<NoteResponse?> GetNoteById(string noteId, string apiKey)
    {
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        return await httpClient.GetFromJsonAsync<NoteResponse>($"https://public-api.granola.ai/v1/notes/{noteId}", AppJsonContext.Default.NoteResponse);
    }
}