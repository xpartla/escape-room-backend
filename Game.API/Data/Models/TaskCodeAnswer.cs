namespace Game.API.Data.Models;

public class TaskCodeAnswer
{
    public int Id {get; set;}
    public int TaskEntityId {get; set;}
    public TaskEntity Task {get; set;}
    
    public string CodeSnippet {get; set;}
    public bool IsCorrect {get; set;}
}