namespace Game.API.Features.Tasks.Queries.GetCorrectAnswerForTask;

public class GetCorrectAnswerForTaskDto
{
    public int AnswerId { get; set; }
    public int TaskId { get; set; }
    public string Answer { get; set; }
}  