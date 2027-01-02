using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniGymTracker.Models;
using MiniGymTracker.Services;
using MiniGymTracker.Views;

namespace MiniGymTracker.ViewModels;

public class MainViewModel:BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    public ObservableCollection<WorkoutRoutine> Routines { get; } = new();

    public ICommand? AddWorkoutRoutineCommand { get; }
    public ICommand? ViewDetailsCommand { get; }

    public MainViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "My Workouts";

        AddWorkoutRoutineCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(AddRoutinePage)));
        ViewDetailsCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(UserDetailsPage)));
    }

    public async Task LoadingAsync()
    {
        int currentUserId = Preferences.Get("CurrentUserId", 0);
        if (currentUserId == 0)
            return;

        var workoutRoutines = await _databaseService.GetWorkoutRoutinesByUserIdAsync(currentUserId);
        Routines.Clear();
        foreach (var w in workoutRoutines)
        {
            Routines.Add(w);
        }
    }
}