using SQLite;
namespace MiniGymTracker.Models;

[Table("WorkoutSessions")]
public class WorkoutSession:BaseEntity
{
    public int UserId{get;set;}
    
    public DateTime Date{get;set;}=DateTime.Now;
    
    public int WorkoutRoutineId{get;set;}
    
}