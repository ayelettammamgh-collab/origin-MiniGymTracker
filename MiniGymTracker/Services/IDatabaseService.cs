using MiniGymTracker.Models;

namespace MiniGymTracker.Services;

public interface IDatabaseService
{
    // Seed & Clear
    Task SeedSampleDataAsync();
    Task ClearAllDataAsync();

    // Users (CRUD + Auth)
    Task<List<User>> GetUsersAsync();
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByEmailAsync(string email);
    Task<User?> LoginAsync(string email, string password);
    Task<int> SaveUserAsync(User user);
    Task<int> DeleteUserAsync(User user);

    // Exercises (CRUD)
    Task<List<Exercise>> GetExercisesAsync();
    Task<Exercise?> GetExerciseByIdAsync(int id);
    Task<int> SaveExerciseAsync(Exercise exercise);
    Task<int> DeleteExerciseAsync(Exercise exercise);

    // WorkoutRoutines (CRUD)
    Task<List<WorkoutRoutine>> GetWorkoutRoutinesAsync();
    Task<List<WorkoutRoutine>> GetWorkoutRoutinesByUserIdAsync(int userId);
    Task<int> SaveWorkoutRoutineAsync(WorkoutRoutine routine);
    Task<int> DeleteWorkoutRoutineAsync(WorkoutRoutine routine);

    // WorkoutSessions (CRUD)
    Task<List<WorkoutSession>> GetWorkoutSessionsAsync();
    Task<int> SaveWorkoutSessionAsync(WorkoutSession session);
    Task<int> DeleteWorkoutSessionAsync(WorkoutSession session);
    Task<List<WorkoutSet>> GetWorkoutSetsBySessionIdAsync(int sessionId);

    // WorkoutSets (CRUD)
    Task<List<WorkoutSet>> GetWorkoutSetsAsync();
    Task<List<WorkoutSet>> GetWorkoutSetsByUserIdAsync(int userId);
    Task<int> SaveWorkoutSetAsync(WorkoutSet workoutSet);
    Task<int> DeleteWorkoutSetAsync(WorkoutSet workoutSet);
    
    Task<List<WorkoutSet>> GetWorkoutSetsByRoutineIdAsync(int routineId);


    // SQL Aggregations (AVG / SUM)
    Task<double> GetAverageWeightForExerciseAsync(int userId, int exerciseId);
    Task<double> GetTotalVolumeForUserAsync(int userId);
}