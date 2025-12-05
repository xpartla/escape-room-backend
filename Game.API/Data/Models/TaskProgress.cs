using Game.Core.Entities;

namespace Game.API.Data.Models;

public class TaskProgress
{
    public int Id {get; set;}
    public int SessionId {get; set;}
    public Session Session {get; set;}

    public int TaskId {get; set;}
    public int Status {get; set;}
}