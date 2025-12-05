namespace Game.API.Data.Models;

public class TaskMatchingPair
{
    public int Id {get; set;}
    public int TaskEntityId {get; set;}
    public TaskEntity Task {get; set;}
    
    public string LeftItem { get; set; }
    public string RightItem { get; set; }
}