namespace Game.API.Data.Models;

public class Leaderboard
{
    public int Id {get; set;}
    public int SessionId {get; set;}
    public Session Session {get; set;}
    public string TeamName {get; set;}
    public TimeSpan TotalTime {get; set;}
    public TimeSpan SessionTime {get; set;}
    public DateTime CompletedAt {get; set;}
    
}