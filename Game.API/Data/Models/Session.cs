namespace Game.API.Data.Models;

public class Session
{
    public int Id {get; set;}
    public string Name {get; set;}
    public bool IsPublic {get; set;}
    public string? PasswordHash {get; set;}
    public int LeaderId {get; set;}
    public Player Leader {get; set;}
    public string MapPath {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public string Status {get; set;}
    
    public DateTime? StartedAt {get; set;}
    
    public ICollection<SessionPlayer> Players {get; set;}
    public ICollection<SessionTask> SessionTasks {get; set;}
    
}