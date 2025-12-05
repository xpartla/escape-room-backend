namespace Game.API.Features.Sessions.Queries.GetAvailableSessions;

public class AvailableSessionsDto
{
    public int SessionId {get; set;}
    public string Name {get; set;}
    public bool IsPublic {get; set;}
    public int CurrentPlayers {get; set;}
    public int MaxPlayers { get; set; } = 5;
    public string Status {get; set;}
}