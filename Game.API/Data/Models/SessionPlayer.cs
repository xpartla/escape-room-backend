namespace Game.API.Data.Models;

public class SessionPlayer
{
    public int Id {get; set;}
    public int SessionId {get; set;}
    public Session Session {get; set;}
    
    public int PlayerId {get; set;}
    public Player Player {get; set;}
    
    public string Role {get; set;}
    public bool Connected {get; set;}
    public int X {get; set;}
    public int Y {get; set;}
}