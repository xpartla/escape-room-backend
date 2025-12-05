namespace Game.API.Data.Models;

public class TaskEntity
{
    public int Id {get; set;}
    public TaskType Type {get; set;}
    
    public string Question {get; set;}
    public string ImageUrl {get; set;}
    public bool IsCompleted {get; set;}
    
    public ICollection<TaskChoice> Choices {get; set;}
    public ICollection<TaskMatchingPair> MatchingPairs {get; set;}
    public ICollection<TaskCodeAnswer> CodeAnswers {get; set;}
}