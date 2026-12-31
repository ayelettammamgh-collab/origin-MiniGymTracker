using System.Collections.ObjectModel;
using MiniGymTracker.Models;
using MiniGymTracker.Services;

namespace MiniGymTracker.ViewModels;

public class MainViewModel:BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    public ObservableCollection<WorkoutRoutine> Routines { get; } = new();

    public MainViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task LoadingAsync()
    {
        int currentUserId = Preferences.Get("CurrentUserId", 0);
        if (currentUserId == 0)
            return;

        var workoutRoutines = await _databaseService.GetWorkoutRoutinesAsync();
        Routines.Clear();
        foreach (var w in workoutRoutines)
        {
            Routines.Add(w);
        }
    }
}