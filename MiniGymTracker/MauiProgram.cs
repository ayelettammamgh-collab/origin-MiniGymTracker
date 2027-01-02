using Microsoft.Extensions.Logging;
using MiniGymTracker.ViewModels;
using MiniGymTracker.Views;
namespace MiniGymTracker;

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

        builder.Services.AddSingleton<MiniGymTracker.Services.IDatabaseService, MiniGymTracker.Services.DatabaseService>();
        builder.Services.AddTransient<WelcomeViewModel>();
        builder.Services.AddTransient<WelcomePage>();
        builder.Services.AddTransient<RegistrationViewModel>();
        builder.Services.AddTransient<RegistrationPage>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<AddRoutineViewModel>();
        builder.Services.AddTransient<AddRoutinePage>();
        builder.Services.AddTransient<UserDetailsViewModel>();
        builder.Services.AddTransient<UserDetailsPage>();

        
        
        

        return builder.Build();
    }
}