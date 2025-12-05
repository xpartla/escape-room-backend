namespace Game.API.Data.Models;

public class PlayerState
{
    public int Id {get; set;}
    public int PlayerId {get; set;}
    public Player Player {get; set;}
    
    public int SessionId {get; set;}
    public Session Session {get; set;}
    
    public int PositionX {get; set;}
    public int PositionY {get; set;}
}