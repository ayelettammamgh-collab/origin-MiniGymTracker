using MiniGymTracker.Models;
using System.Windows.Input;
using MiniGymTracker.Services;
namespace MiniGymTracker.ViewModels;

public class RegistrationViewModel:BaseViewModel
{
    //שומר את המידע ממסד הנתונים
    private readonly IDatabaseService _databaseService;

    //שומרים את המידע שהמשתמש מקליד
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private int _age;
    private string _verifyPassword = string.Empty;
    private int _experienceYears;
    private double _bodyWeight;
    private double _targetWeight;
    private string _errorMessage = string.Empty;


    public string Name
    {
        get=>_name;
        set
        { 
            if (_name == value) return; 
            _name = value; 
            OnPropertyChanged(); 
        }
        
    }
    public string Email
    {
        get=>_email;
        set
        { 
            if (_email == value) return; 
            _email = value; 
            OnPropertyChanged(); 
        }
    }public string Password
    {
        get=>_password;
        set
        { 
            if (_password == value) return; 
            _password = value; 
            OnPropertyChanged(); 
        }
    }public int Age
    {
        get=>_age;
        set
        { 
            if (_age == value) return; 
            _age = value; 
            OnPropertyChanged(); 
        }
        
    }public int ExperienceYears
    {
        get=>_experienceYears;
        set
        { 
            if (_experienceYears == value) return; 
            _experienceYears = value; 
            OnPropertyChanged(); 
        } 
    }public double BodyWeight
    {
        get=>_bodyWeight; 
        set
        { 
            if (_bodyWeight == value) return; 
            _bodyWeight = value; 
            OnPropertyChanged(); 
        }
    }
    public double TargetWeight
    {
        get=>_targetWeight; 
        set
        { 
            if (_targetWeight == value) return; 
            _targetWeight = value; 
            OnPropertyChanged(); 
        }
    }
    public string VerifyPassword
    {
        get=>_verifyPassword; 
        set
        { 
            if (_verifyPassword == value) return; 
            _verifyPassword = value; 
            OnPropertyChanged(); 
        }
    }
    public string ErrorMessage
    {
        get=>_errorMessage; 
        set
        { 
            if (_errorMessage == value) return; 
            _errorMessage = value; 
            OnPropertyChanged(); 
        }
    }

    public ICommand? RegisterCommand { get; }
    
    public RegistrationViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "הרשמה";
        RegisterCommand = new Command(async()=> await RegisterAsync());
    }

    public async Task RegisterAsync()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage="Name is required";
            return;
        }
        
        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Email is required";
            return;
        }

        if (!Email.Trim().ToLower().Contains('@')||!Email.Trim().ToLower().Contains('.'))
        {
            ErrorMessage = "Email is not valid";
            return;
        }
        
        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "לא הוזנה סיסמה";
            return;
        }
        if (_password.Length<4)
        {
            ErrorMessage = "חסרים תווים";
            return;
        }
        if (!Password.Any(char.IsUpper))
        {
            ErrorMessage = "הסיסמה חייבת להכיל לפחות אות גדולה אחת באנגלית";
            return;
        }

        // בדיקה שיש לפחות אות קטנה אחת
        if (!Password.Any(char.IsLower))
        {
            ErrorMessage = "הסיסמה חייבת להכיל לפחות אות קטנה אחת באנגלית";
            return;
        }

        // בדיקה שיש לפחות ספרה אחת
        if (!Password.Any(char.IsDigit))
        {
            ErrorMessage = "הסיסמה חייבת להכיל לפחות מספר אחד";
            return;
        }
        if (Password!=VerifyPassword)
        {
            ErrorMessage = "Passwords do not match";
            return;
        }
        if ( Age <= 0)
        {
            ErrorMessage = "נא להזין גיל תקין";
            return;
        }
        if ( ExperienceYears < 0)
        {
            ErrorMessage = "can not be negative";
            return;
        }
        if ( BodyWeight <= 0)
        {
            ErrorMessage = "must be positive";
            return;
        }
        if ( TargetWeight <= 0)
        {
            ErrorMessage = "must be positive";
            return;
        }


        var existingUser = await _databaseService.GetUserByEmailAsync(Email.Trim().ToLower());
        if (existingUser != null)
        {
            ErrorMessage = "משתמש עם אימייל זה כבר קיים במערכת";
            return;
        }

        var newUser = new User();
        newUser.Email = Email.Trim().ToLower();
        newUser.Password = Password;
        newUser.Age = Age;
        newUser.ExperienceYears = ExperienceYears;
        newUser.BodyWeight = BodyWeight;
        newUser.TargetWeight = TargetWeight;
        newUser.Name = _name.Trim();
        await _databaseService.SaveUserAsync(newUser);
        Preferences.Set("CurrentUserId", newUser.Id);
        await Shell.Current.DisplayAlert("הצלחה", "נרשמת בהצלחה למערכת!", "אישור");
        await Shell.Current.GoToAsync(nameof(MainPage));

    }
    
}