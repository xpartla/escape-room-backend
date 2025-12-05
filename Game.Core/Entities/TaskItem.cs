namespace Game.Core.Entities;

public class TaskItem
{
    public int Id {get; set;}
    public string Question {get; set;}
    public List<string> Choices {get; set;}

    public TaskItem(int id, string question, List<string> choices)
    {
        Id = id;
        Question = question;
        Choices = choices;
    }
}