using Microsoft.Extensions.Logging;
using API_Connected_Database_App.Services;
using API_Connected_Database_App.Repositories;
using System.IO;
using Microsoft.Extensions.DependencyInjection;

namespace API_Connected_Database_App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // ✅ Fix for AddHttpClient extension
            builder.Services.AddHttpClient();

            // ✅ Register custom services
            builder.Services.AddSingleton<IApiService, ApiService>();

            // ✅ Configure SQLite database path
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "posts.db3");
            builder.Services.AddSingleton<IRepository<Models.Post>>(s =>
                new SqliteRepository(dbPath));

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
