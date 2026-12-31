using Discord;
using Discord.WebSocket;
using GranolaSyncBot.Services;
using Serilog;
using System.Text.Json;

namespace GranolaSyncBot
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File($"{AppContext.BaseDirectory}/Data/logs/service-log_.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
                .CreateLogger();
            try
            {
                Log.Information("Starting Discord Bot host");
                var builder = Host.CreateApplicationBuilder(args);
                builder.Configuration.AddEnvironmentVariables();
                var discordConfig = new DiscordSocketConfig()
                {
                    GatewayIntents = GatewayIntents.MessageContent,
                };
                builder.Services.AddSingleton(discordConfig);
                builder.Services.AddSingleton<DiscordSocketClient>();
                builder.Services.AddSingleton<LocalDbService>();
                builder.Services.AddHttpClient<GranolaApiService>(config => config.BaseAddress = new Uri("https://public-api.granola.ai/v1"));
                builder.Services.AddSingleton<StringEncryptionService>();

                builder.Services.AddHostedService<Worker>();
                builder.Logging.AddSerilog();
                var host = builder.Build();
                host.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Host terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
