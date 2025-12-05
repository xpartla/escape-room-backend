namespace Game.API.Features.Sessions.Queries.GetSessionTasks;

public class GetSessionTasksDto
{
    public int Id { get; set; }
    public string Question { get; set; }
    public List<ChoiceDto> Choices { get; set; }
    public bool IsCompleted { get; set; }
}

public class ChoiceDto
{
    public int Id { get; set; }
    public string Text { get; set; }
}