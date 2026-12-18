using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Markup;
using Hebrew.Quiz.ViewModels;
using Hebrew.Quiz.Views;
using Microsoft.Extensions.Logging;

namespace Hebrew.Quiz
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitMarkup()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<App>();
            builder.Services.AddSingleton<AppShell>();
      //      builder.Services.AddTransientWithShellRoute<HomePage, HomeViewModel>($"//{nameof(HomePage)}");


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
