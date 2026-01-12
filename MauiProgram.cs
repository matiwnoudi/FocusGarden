using FocusGarden.ViewModels;
using FocusGarden.Views;
using FocusGarden.Services;
using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio;

namespace FocusGarden;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Dependency Injection kayıtları
        
        // Services
        builder.Services.AddSingleton(AudioManager.Current);
        builder.Services.AddSingleton<ISoundService, SoundService>();
        builder.Services.AddSingleton<LocalDatabaseService>();
        
        // Auth Pages
        builder.Services.AddTransient<WelcomeViewModel>();
        builder.Services.AddTransient<WelcomePage>();
        
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<RegisterPage>();
        
        // Main App
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddTransient<MainPage>();
        
        builder.Services.AddSingleton<ShopViewModel>();
        builder.Services.AddTransient<ShopPage>();
        
        // CRITICAL FIX: GardenViewModel must be Singleton to preserve state
        builder.Services.AddSingleton<GardenViewModel>();
        builder.Services.AddTransient<GardenPage>();

        return builder.Build();
    }
}

