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
    private string _ageText = string.Empty;
    private string _experienceYearsText = string.Empty;
    private string _bodyWeightText = string.Empty;
    private string _targetWeightText = string.Empty;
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
    }public string AgeText
    {
        get=>_ageText;
        set
        { 
            if (_ageText == value) return; 
            _ageText = value; 
            OnPropertyChanged(); 
        }
        
    }public string ExperienceYearsText
    {
        get=>_experienceYearsText;
        set
        { 
            if (_experienceYearsText == value) return; 
            _experienceYearsText = value; 
            OnPropertyChanged(); 
        } 
    }public string BodyWeightText
    {
        get=>_bodyWeightText; 
        set
        { 
            if (_bodyWeightText == value) return; 
            _bodyWeightText = value; 
            OnPropertyChanged(); 
        }
    }public string TargetWeightText
    {
        get=>_targetWeightText; 
        set
        { 
            if (_targetWeightText == value) return; 
            _targetWeightText = value; 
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
        if (_name == ""||_name==null)
        {
            ErrorMessage = "לא הוזן שם";
            return;
        }
        if (_email == ""||_email==null)
        {
            ErrorMessage = "לא הוזן אימייל";
            return;
        }

        if (!_email.Contains('@')||!_email.Contains('.'))
        {
            ErrorMessage = "האימייל לא תקין";
            return;
        }
        if (_password == ""||_password==null)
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
        if (!int.TryParse(AgeText, out int age) || age <= 0)
        {
            ErrorMessage = "נא להזין גיל תקין";
            return;
        }

        int.TryParse(ExperienceYearsText, out int expYears);
        double.TryParse(BodyWeightText, out double bodyWeight);
        double.TryParse(TargetWeightText, out double targetWeight);

        var existingUser = await _databaseService.GetUserByEmailAsync(Email);
        if (existingUser != null)
        {
            ErrorMessage = "משתמש עם אימייל זה כבר קיים במערכת";
            return;
        }

        var newUser = new User();
        newUser.Email = Email;
        newUser.Password = Password;
        newUser.Age = age;
        newUser.ExperienceYears = expYears;
        newUser.BodyWeight = bodyWeight;
        newUser.TargetWeight = targetWeight;
        newUser.Name = _name;
        await _databaseService.SaveUserAsync(newUser);
        Preferences.Set("CurrentUserId", newUser.Id);
        await Shell.Current.DisplayAlert("הצלחה", "נרשמת בהצלחה למערכת!", "אישור");
        await Shell.Current.GoToAsync(nameof(MainPage));

    }
    
}