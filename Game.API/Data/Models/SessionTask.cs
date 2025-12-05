namespace Game.API.Data.Models;

public class SessionTask
{
    public int Id {get; set;}
    public int SessionId {get; set;}
    public Session Session {get; set;}
    
    public int TaskId {get; set;}
    public TaskEntity Task {get; set;}
    
    public bool IsCompleted {get; set;}
    public DateTime? StartedAt {get; set;}
    public DateTime? CompletedAt {get; set;}
}