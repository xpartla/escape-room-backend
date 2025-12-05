namespace Game.API.Data.Models;

public class TaskChoice
{
    public int Id {get; set;}
    public int TaskEntityId {get; set;}
    public TaskEntity TaskEntity {get; set;}
    
    public string Text {get; set;}
    public bool IsCorrect {get; set;}
}