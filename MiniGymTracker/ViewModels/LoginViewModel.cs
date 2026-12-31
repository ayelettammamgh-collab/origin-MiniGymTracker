using MiniGymTracker.Models;
using System.Windows.Input;
using MiniGymTracker.Services;

namespace MiniGymTracker.ViewModels;

public class LoginViewModel:BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    

    public string Name
    {
        get => _name;
        set
        {
            if (_name==value)return;
            _name = value;
            OnPropertyChanged(); 
        }
    }
    public string Email
    {
        get => _email;
        set
        {
            if (_email==value)return;
            _email = value;
            OnPropertyChanged(); 
        }
    }public string Password
    {
        get => _password;
        set
        {
            if (_password==value)return;
            _password = value;
            OnPropertyChanged(); 
            
        }
    }
    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage==value)return;
            _errorMessage = value;
            OnPropertyChanged(); 
        }
    }

    public Command? LoginCommand { get; }
    public LoginViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title="Login";
        LoginCommand = new Command(async () => await LoginAsync());
    }

    public async Task LoginAsync()
    {
        ErrorMessage=string.Empty;
        
        if (_email == ""||_email==null)
        {
            ErrorMessage = "לא הוזן אימייל";
            return;
        }
        if (_password == ""||_password==null)
        {
            ErrorMessage = "לא הוזנה סיסמה";
            return;
        }

        try
        {
            var user = await _databaseService.GetUserByEmailAsync(_email.Trim());
            if (user == null)
            {
                ErrorMessage = "האימייל לא קיים, צור חדש";
                return;
            }
            if (user.IsBlocked)
            {
                ErrorMessage = "החשבון שלך חסום. פני למנהל המערכת.";
                return;
            }


            if (user.Password!=_password)
            {
                ErrorMessage = "סיסמה לא תקינה";
                return;
            }
            Preferences.Set("CurrentUserId", user.Id);
            await Shell.Current.DisplayAlert("הצלחה", $"ברוך הבא, {user.Name}!", "אישור");
            await Shell.Current.GoToAsync(nameof(MainPage));
        }
        catch (Exception e)
        {
            ErrorMessage = "Login Error";
        }
        
    }
}