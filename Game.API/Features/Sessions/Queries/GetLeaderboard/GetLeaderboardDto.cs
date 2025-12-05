namespace Game.API.Features.Sessions.Queries.GetLeaderboard;

public class GetLeaderboardDto
{
    public string TeamName { get; set; }
    public TimeSpan TotalTime { get; set; }
    public TimeSpan SessionTime { get; set; }
    public List<String> Players { get; set; }
}