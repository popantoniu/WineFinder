using Microsoft.Extensions.Logging;
using VinSiPlec.Views;
using VinSiPlec.Services;
using VinSiPlec.ViewModel;
using VinSiPlec.Converters;
using CommunityToolkit.Maui;
using VinSiPlec.ViewModels;
using Microcharts.Maui;


namespace VinSiPlec
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            
            var builder = MauiApp.CreateBuilder();
            try
            {
                builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiMaps()
                .UseMicrocharts()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            }
            catch(Exception ex)
            {
                Console.WriteLine("Startup error: " + ex);
                throw;
            }
            


            // Register pages for navigation
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<WineShopsPage>();

            builder.Services.AddTransient<WineShopsViewModel>();

            // register services
            builder.Services.AddSingleton<DatabaseService>(provider =>
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, "VinSiPlec.db3");
                return new DatabaseService(dbPath);
            });

            // register converter
            builder.Services.AddSingleton<ColorToBrushConverter>();
            

#if DEBUG
            
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
