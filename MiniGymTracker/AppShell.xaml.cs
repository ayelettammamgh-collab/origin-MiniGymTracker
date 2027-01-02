using MiniGymTracker.ViewModels;
using MiniGymTracker.Views;

namespace MiniGymTracker;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        Routing.RegisterRoute(nameof(RegistrationPage), typeof(RegistrationPage));
        Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        Routing.RegisterRoute(nameof(AddRoutinePage), typeof(AddRoutinePage));
        Routing.RegisterRoute(nameof(UserDetailsPage), typeof(UserDetailsPage));
    }
}