using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using NumberPlateApp.Data.Interfaces;
using NumberPlateApp.Data.Services;
using NumberPlateApp.Lib.ViewModels;
using NumberPlateApp.BL;

namespace NumberPlateApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddSingleton<ListViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<IRepository>(new DatabaseRepository());
            builder.Services.AddSingleton<ICheck>(new Checker());

#if DEBUG
            builder.Logging.AddDebug();
            
#endif

            return builder.Build();
        }
    }
}
