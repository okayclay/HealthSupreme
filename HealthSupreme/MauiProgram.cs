using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using HealthSupreme.Models;
using HealthSupreme.Pages;
using Syncfusion.Maui.Core.Hosting;

namespace HealthSupreme
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            }).UseMauiCommunityToolkit();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder.ConfigureSyncfusionCore();

            builder.Services.AddSingleton<AddTraining>();
            builder.Services.AddSingleton<TrainingViewModel>();

            builder.Services.AddSingleton<Profile>();
            builder.Services.AddSingleton<ProfileViewModel>();

            builder.Services.AddTransient<TrainingDetails>();   //okay to be created then destroyed

            builder.Services.AddScoped<ViewModel>();    //keep this around as long as it is needed (by children) to avoid errors
            return builder.Build();
        }
    }
}