using System.Windows.Input;
using MiniGymTracker.Views;

namespace MiniGymTracker.ViewModels;

public class WelcomeViewModel:BaseViewModel
{
    public ICommand GoToLoginCommand{get;}
    public ICommand GoToRegisterCommand{get;}

    //יש שני כפתורים המשתמש בוחר אם ללכת להתחברות או הרשמה
    public WelcomeViewModel()
    {
        Title = "Welcome to MiniGym Tracker";
        GoToLoginCommand=new Command(async() =>await Shell.Current.GoToAsync(nameof(LoginPage)));
        GoToRegisterCommand=new Command(async() =>await Shell.Current.GoToAsync(nameof(RegistrationPage)));
    }
    
    
}