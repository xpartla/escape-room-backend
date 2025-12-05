using Game.API.Data.Models;

namespace Game.API.Features.Sessions.Queries.GetSessionDetails;

public class SessionDetailsDto
{
    public int Id {get; set;}
    public string Name {get; set;}
    public bool IsPublic {get; set;}
    public string Status {get; set;}
    public string MapPath {get; set;}
    public DateTime CreatedAt {get; set;}
    public Player Leader {get; set;}
    public List<Player> Players {get; set;}
    public List<TaskEntity> Tasks {get; set;}
}