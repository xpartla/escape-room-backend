namespace Game.Core.Models;

public class TaskModel
{
    public int Id { get; set; }
    public string Question { get; set; }
    public string[] Choices { get; set; }
}