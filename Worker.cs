using Discord;
using Discord.Commands;
using Discord.WebSocket;
using GranolaSyncBot.Models;
using GranolaSyncBot.Services;

namespace GranolaSyncBot
{
    public class Worker(ILogger<Worker> logger, DiscordSocketClient discordClient, LocalDbService localDbService, GranolaApiService granolaApiService, IConfiguration configuration) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var botToken = configuration["DiscordBotToken"];
            discordClient.Log += DiscordClient_Log;
            discordClient.SlashCommandExecuted += DiscordClient_SlashCommandExecuted;
            discordClient.Ready += DiscordClient_Ready;
            await discordClient.LoginAsync(TokenType.Bot, botToken);
            await discordClient.StartAsync();
            while (!stoppingToken.IsCancellationRequested && discordClient.ConnectionState != ConnectionState.Disconnected)
            {
            }
        }
        private async Task DiscordClient_Ready()
        {
            var setApiKeyCommand = new SlashCommandBuilder();
            setApiKeyCommand.WithName(Constants.Commands.AssignApiKey)
                .WithDescription("Set your API key for Granola.")
                .AddOption(Constants.CommandOptions.ApiKey, ApplicationCommandOptionType.String, "Your Granola API key", isRequired: true);
            await discordClient.CreateGlobalApplicationCommandAsync(setApiKeyCommand.Build());
            var checkApiKeyCommand = new SlashCommandBuilder()
                .WithName(Constants.Commands.CheckApiKey)
                .WithDescription("Check if you have set an API key for Granola.");
            await discordClient.CreateGlobalApplicationCommandAsync(checkApiKeyCommand.Build());
            var syncCurrentChannelCommand = new SlashCommandBuilder()
                .WithName(Constants.Commands.SyncCurrentChannel)
                .WithDescription("Sync the current channel with Granola.")
                .AddOption(Constants.CommandOptions.LookBackDays, ApplicationCommandOptionType.Integer, "Number of days to look back for notes", isRequired: false);
            await discordClient.CreateGlobalApplicationCommandAsync(syncCurrentChannelCommand.Build());
            var setSyncChannelCommand = new SlashCommandBuilder()
                .WithName(Constants.Commands.SetSyncChannel)
                .WithDescription("Marks the current or provided channel as a sync channel for Granola.")
                .AddOption(Constants.CommandOptions.FolderName, ApplicationCommandOptionType.String, "The name of the folder in Granola that contains the notes you wish to sync", isRequired: false);
            await discordClient.CreateGlobalApplicationCommandAsync(setSyncChannelCommand.Build());
            logger.LogInformation("Discord bot client ready");
        }

        private async Task DiscordClient_SlashCommandExecuted(SocketSlashCommand arg)
        {
            var startTime = DateTime.UtcNow;
            ulong userId = arg.User.Id;
            switch (arg.Data.Name)
            {
                case Constants.Commands.AssignApiKey:
                    {
                        var apiKey = arg.Data.Options.FirstOrDefault(o => o.Name == Constants.CommandOptions.ApiKey)?.Value?.ToString()?.Trim();
                        if (string.IsNullOrEmpty(apiKey))
                        {
                            await arg.RespondAsync("API Key cannot be empty.", flags: MessageFlags.Ephemeral);
                            return;
                        }
                        localDbService.SaveApiKeyAssociation(userId, apiKey);
                        await arg.RespondAsync("Granola API Key saved", flags: MessageFlags.Ephemeral);
                    }
                    break;
                case Constants.Commands.CheckApiKey:
                    {
                        var apiKey = localDbService.GetApiKeyByUserId(userId);
                        await arg.RespondAsync(apiKey != null ? $"You have set an API Key. It will not be displayed for security reasons." : "You have not set an API Key.", flags: MessageFlags.Ephemeral);
                    }
                    break;
                case Constants.Commands.SyncCurrentChannel:
                    {
                        var apiKeyForSync = localDbService.GetApiKeyByUserId(userId);
                        if (apiKeyForSync == null)
                        {
                            await arg.RespondAsync("You have not set an API Key. Please set it using /set-api-key command.", flags: MessageFlags.Ephemeral);
                            return;
                        }
                        var channel = await arg.GetChannelAsync();
                        var folderId = localDbService.GetFolderIdByUserIdAndChannelId(userId, channel.Id);
                        if (folderId == null)
                        {
                            await arg.RespondAsync("No folder ID found for this channel. Please set the sync channel using /set-sync-channel command.");
                            return;
                        }
                        var lastSyncTime = localDbService.GetLastSyncDate(userId, folderId);
                        if (arg.Data.Options.FirstOrDefault(o => o.Name == Constants.CommandOptions.LookBackDays) is { Value: long lookbackDays })
                        {
                            lastSyncTime = DateTime.UtcNow.AddDays(-lookbackDays);
                        }
                        var syncResult = await granolaApiService.GetNotesForFolder(folderId, apiKeyForSync, lastSyncTime);
                        if (syncResult == null)
                        {
                            await arg.RespondAsync("Failed to sync the channel. Please check your API key and try again.");
                            return;
                        }
                        await arg.RespondAsync("Syncing the channel. This may take a while depending on the number of notes.", flags: MessageFlags.Ephemeral);
                        foreach (var note in syncResult.Notes.OrderBy(n => n.CreatedAt))
                        {
                            var noteData = await granolaApiService.GetNoteById(note.Id, apiKeyForSync);
                            if (noteData != null)
                            {
                                await channel.SendMessageAsync($"# __**{note.Title}**__ ({note.CreatedAt:d})");
                                var messages = MessageParser.ParseGronolaNotes(noteData);
                                var attachments = noteData.Attachments;
                                var embeds = new List<Embed>();
                                foreach (var attachment in attachments)
                                {
                                    var embedBuilder = new EmbedBuilder()
                                        .WithTitle(attachment.Description)
                                        .WithUrl(attachment.Url)
                                        .WithDescription($"Attachment from note: {note.Title}");
                                    embeds.Add(embedBuilder.Build());
                                }
                                for (var i = 0; i < messages.Length; i++)
                                {
                                    var messageContent = messages[i];
                                    if (i != messages.Length - 1)
                                    {
                                        await channel.SendMessageAsync(messageContent);
                                    }
                                    else
                                    {
                                        await channel.SendMessageAsync(messageContent, embeds: [.. embeds]);
                                    }
                                }
                            }
                            localDbService.SaveSyncHistory(new SyncHistory(DateTime.Now, folderId, userId, true));

                        }
                        await channel.SendMessageAsync("Syncing the channel may take a while due to the number of notes. Please check the channel for updates.", flags: MessageFlags.Ephemeral);
                    }
                    break;
                case Constants.Commands.SetSyncChannel:
                    {

                        var apiKey = localDbService.GetApiKeyByUserId(userId);
                        if (apiKey == null)
                        {
                            await arg.RespondAsync("You have not set an API Key. Please set it using /set-api-key command.");
                            return;
                        }
                        var channel = await arg.GetChannelAsync();
                        var granolaFolderNameOption = arg.Data.Options.FirstOrDefault(o => o.Name == Constants.CommandOptions.FolderName);
                        var targetChannelName = "";
                        if (granolaFolderNameOption == null)
                        {
                            targetChannelName = channel.Name;
                        }
                        else
                        {
                            targetChannelName = granolaFolderNameOption.Value.ToString();
                        }
                        if (string.IsNullOrWhiteSpace(targetChannelName))
                        {
                            await arg.RespondAsync("Folder name is empty. Please provide a valid folder name or channel name.", flags: MessageFlags.Ephemeral);
                            return;
                        }
                        targetChannelName = targetChannelName.Trim().Replace("-", " ");
                        await arg.RespondAsync($"Looking for Granola folder '{targetChannelName}'...", flags: MessageFlags.Ephemeral);
                        var granolaFolder = await granolaApiService.GetFolder(targetChannelName, apiKey);
                        if (granolaFolder == null)
                        {
                            await channel.SendMessageAsync($"No folder found with the name '{targetChannelName}'. Please check the folder name and try again.", flags: MessageFlags.Ephemeral);
                            return;
                        }
                        localDbService.SaveChannelAssociation(new ChannelAssociation(userId, granolaFolder.Id, targetChannelName, channel.Id));
                        await channel.SendMessageAsync($"Channel '{targetChannelName}' (ID {channel.Id}) is now associated with Granola folder '{granolaFolder.Name}'.", flags: MessageFlags.Ephemeral);
                    }
                    break;
            }
        }

        private Task DiscordClient_Log(Discord.LogMessage arg)
        {
            switch (arg.Severity)
            {
                case LogSeverity.Critical:
                    logger.LogCritical(arg.Exception, "Discord Client: {Message}", arg.Message);
                    break;
                case LogSeverity.Error:
                    logger.LogError(arg.Exception, "Discord Client: {Message}", arg.Message);
                    break;
                case LogSeverity.Warning:
                    logger.LogWarning(arg.Exception, "Discord Client: {Message}", arg.Message);
                    break;
                case LogSeverity.Info:
                    logger.LogInformation(arg.Exception, "Discord Client: {Message}", arg.Message);
                    break;
                case LogSeverity.Verbose:
                    logger.LogTrace(arg.Exception, "Discord Client: {Message}", arg.Message);
                    break;
                case LogSeverity.Debug:
                    logger.LogDebug(arg.Exception, "Discord Client: {Message}", arg.Message);
                    break;
            }
            return Task.CompletedTask;
        }
    }
}
