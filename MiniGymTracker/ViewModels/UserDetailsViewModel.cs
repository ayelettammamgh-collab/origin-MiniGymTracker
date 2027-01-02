using System.Windows.Input;
using MiniGymTracker.Models;
using MiniGymTracker.Views;
using MiniGymTracker.Services;

namespace MiniGymTracker.ViewModels;

public class UserDetailsViewModel:BaseViewModel
{
    
    private readonly IDatabaseService _databaseService;
    private User? CurrentUser;
    
    private string _name=string.Empty;
    private string _email=string.Empty;
    private int _age;
    private int _experienceYears;
    private string _currentPassword=string.Empty;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;
    private string _newPassword=string.Empty;
    private string _newPassword2=string.Empty;
    
    private double _bodyWeight;
    private double _targetWeight;

    public string Name
    {
        get=>_name;
        set
        {
            if (_name == value)return;
            _name = value;
            OnPropertyChanged();
        }
    }
    
    public string Email
    {
        get=>_email;
        set
        {
            if (_email == value)return;
            _email = value;
            OnPropertyChanged();
        }
    }
    public int Age
    {
        get=>_age;
        set
        {
            if (_age == value)return;
            _age= value;
            OnPropertyChanged();
        }
    }
    public double BodyWeight
    {
        get=>_bodyWeight;
        set
        {
            if (_bodyWeight == value)return;
            _bodyWeight = value;
            OnPropertyChanged();
        }
    }
    public double TargetWeight
    {
        get=>_targetWeight;
        set
        {
            if (_targetWeight == value)return;
            _targetWeight = value;
            OnPropertyChanged();
        }
    }
    public int ExperienceYears
    {
        get=>_experienceYears;
        set
        {
            if (_experienceYears == value)return;
            _experienceYears = value;
            OnPropertyChanged();
        }
    }
    
    public string CurrentPassword
    {
        get=>_currentPassword;
        set
        {
            if (_currentPassword == value)return;
            _currentPassword = value;
            OnPropertyChanged();
        }
    }
    
    public string NewPassword
    {
        get=>_newPassword;
        set
        {
            if (_newPassword == value)return;
            _newPassword = value;
            OnPropertyChanged();
        }
    }
    public string NewPassword2
    {
        get=>_newPassword2;
        set
        {
            if (_newPassword2 == value)return;
            _newPassword2 = value;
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
    public string SuccessMessage
    {
        get=>_successMessage; 
        set
        { 
            if (_successMessage == value) return; 
            _successMessage = value; 
            OnPropertyChanged(); 
        }
    }
    
    
    
    public ICommand? SaveDetailsCommand { get; }
    public ICommand? ChangePasswordCommand { get; }
    public ICommand? LogoutCommand { get; }
    
    public ICommand? CancelCommand { get; }
    
    
    

    public UserDetailsViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "User Details";
        SaveDetailsCommand = new Command(async() => await SaveDetailsAsync());
        ChangePasswordCommand = new Command(async () => await ChangePasswordAsync());
        LogoutCommand = new Command(async () => await LogoutAsync());
        CancelCommand=new Command(async ()=> await Shell.Current.GoToAsync(".."));

    }

    public async Task SaveDetailsAsync()
    {
        ErrorMessage=string.Empty;
        SuccessMessage = string.Empty;
        
        if (CurrentUser==null) return;
        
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

        if (Email.Trim().ToLower() != CurrentUser.Email&&await _databaseService.GetUserByEmailAsync(Email.Trim().ToLower()) != null)
        {
            ErrorMessage = "Email is already in use";
            return;
        }
        
        if (Age < 1)
        {
            ErrorMessage="Age must be greater than 0";
            return;
        }
        
        if (ExperienceYears < 0)
        {
            ErrorMessage="Number cant be less than 0";
            return;
        }
        
        if (BodyWeight < 1)
        {
            ErrorMessage="Weight must be greater than 0";
            return;
        }
        
        if (TargetWeight < 1)
        {
            ErrorMessage="Weight must be greater than 0";
            return;
        }
        CurrentUser.Name = Name.Trim();
        CurrentUser.Email = Email.Trim().ToLower();
        CurrentUser.Age = Age;
        CurrentUser.ExperienceYears = ExperienceYears;
        CurrentUser.BodyWeight = BodyWeight;
        CurrentUser.TargetWeight = TargetWeight;

        await _databaseService.SaveUserAsync(CurrentUser);
        SuccessMessage = "Details saved";
    }

    public async Task ChangePasswordAsync()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        
        if(CurrentUser==null)return;
        
        if (string.IsNullOrWhiteSpace(CurrentPassword))
        {
            ErrorMessage = "Password is required";
            return;
        }

        if (CurrentPassword != CurrentUser.Password)
        {
            ErrorMessage = "Passwords do not match";
            return;
        }
        
        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            ErrorMessage = "New Password is required";
            return;
        }
        
        if (CurrentPassword==NewPassword)
        {
            ErrorMessage ="New Password is required, not same as current password";
            return;
        }
        if (NewPassword.Length<4)
        {
            ErrorMessage = "חסרים תווים";
            return;
        }
        if (!NewPassword.Any(char.IsUpper))
        {
            ErrorMessage = "הסיסמה חייבת להכיל לפחות אות גדולה אחת באנגלית";
            return;
        }

        // בדיקה שיש לפחות אות קטנה אחת
        if (!NewPassword.Any(char.IsLower))
        {
            ErrorMessage = "הסיסמה חייבת להכיל לפחות אות קטנה אחת באנגלית";
            return;
        }

        // בדיקה שיש לפחות ספרה אחת
        if (!NewPassword.Any(char.IsDigit))
        {
            ErrorMessage = "הסיסמה חייבת להכיל לפחות מספר אחד";
            return;
        }

        if (NewPassword!=NewPassword2)
        {
            ErrorMessage = "Passwords do not match";
            return;
        }
        CurrentUser.Password=NewPassword;
        await _databaseService.SaveUserAsync(CurrentUser);
        SuccessMessage="Password changed";
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
        NewPassword2 = string.Empty;
    }

    public async Task LogoutAsync()
    {
        Preferences.Remove("CurrentUserId");
        CurrentUser = null;
        await Shell.Current.GoToAsync(nameof(WelcomePage));
    }

    public async Task LoadUserAsync()
    {
        int userId = Preferences.Get("CurrentUserId", 0);
        if (userId == 0)
        {
            return;
        }
        CurrentUser = await _databaseService.GetUserByIdAsync(userId);
        if (CurrentUser == null)
        {
            return;
        }
        Name = CurrentUser.Name;
        Email = CurrentUser.Email;
        Age = CurrentUser.Age;
        BodyWeight = CurrentUser.BodyWeight;
        TargetWeight = CurrentUser.TargetWeight;
        ExperienceYears = CurrentUser.ExperienceYears;
        

    }
    
    
    
}