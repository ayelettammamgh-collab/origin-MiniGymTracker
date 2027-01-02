using System.Windows.Input;
using MiniGymTracker.Models;
using MiniGymTracker.Services;
using System.Collections.ObjectModel;

namespace MiniGymTracker.ViewModels;

public class AddRoutineViewModel:BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    
    private string _workoutName = string.Empty;
    private string _workoutType=string.Empty;
    private string _errorMessage = string.Empty;
    private string _exerciseName=string.Empty;
    
    public ObservableCollection<Exercise> Exercises { get; } =new ObservableCollection<Exercise>();

    public string WorkoutName
    {
        get=>_workoutName;
        set
        { 
            if (_workoutName == value) return; 
            _workoutName = value; 
            OnPropertyChanged(); 
        }
    }

    public string WorkoutType
    {
        get=>_workoutType;
        set
        {
            if(_workoutType == value) return;
            _workoutType = value;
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
    
    public string ExerciseName
    {
        get=>_exerciseName; 
        set
        { 
            if (_exerciseName == value) return; 
            _exerciseName = value; 
            OnPropertyChanged(); 
        }
    }
    
    public ICommand? AddExerciseCommand { get; }
    public ICommand? SaveRoutineCommand { get; }
    public ICommand? RemoveExerciseCommand { get; }
    public ICommand? CancelCommand { get; }
    
    
    
    
    

    public AddRoutineViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "Add Routine";
        AddExerciseCommand = new Command(AddExerciseToList);
        SaveRoutineCommand = new Command(async () => await AddRoutineAsync());
        RemoveExerciseCommand=new Command<Exercise>(RemoveExerciseFromList);
        CancelCommand=new Command(async ()=> await Shell.Current.GoToAsync(".."));
        
    }
    
    private void AddExerciseToList()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(ExerciseName))
        {
            ErrorMessage = "Exercise name is required";
            return;
        }

        string cleanType = WorkoutType.Trim();
        string muscleGroup = string.IsNullOrWhiteSpace(cleanType) ? "כללי" : cleanType;

        var exercise = new Exercise
        {
            Name = ExerciseName.Trim(),
            MuscleGroup = muscleGroup,
            RecommendedRestTime = 90
        };

        Exercises.Add(exercise);
        ExerciseName = string.Empty;
    } 
    
    private void RemoveExerciseFromList(Exercise? exercise)
    {
        if (exercise == null) return;
        Exercises.Remove(exercise);
    }

    public async Task AddRoutineAsync()
    {
        ErrorMessage=string.Empty;
        if (string.IsNullOrWhiteSpace(WorkoutName))
        {
            ErrorMessage="Workout name is required";
            return;
        }
        if (string.IsNullOrWhiteSpace(WorkoutType)) 
        {
            ErrorMessage="Workout type is required";
            return;
        }

        if (Exercises.Count == 0)
        {
            ErrorMessage="Add at least one exercise";
            return;
        }
        int currentUserId = Preferences.Get("CurrentUserId", 0);
        if (currentUserId == 0)
        {
            ErrorMessage = "User is not found";
            return;
        }

        var routine = new WorkoutRoutine()
        {
            UserId = currentUserId,
            WorkoutName = WorkoutName,
            WorkoutType = WorkoutType,
        };
        await _databaseService.SaveWorkoutRoutineAsync(routine);

        foreach (var e in Exercises)
        {
            await _databaseService.SaveExerciseAsync(e);
        }
        await Shell.Current.DisplayAlert("הצלחה", "תוכנית האימון נשמרה", "אישור");
        await Shell.Current.GoToAsync("..");

    }
}