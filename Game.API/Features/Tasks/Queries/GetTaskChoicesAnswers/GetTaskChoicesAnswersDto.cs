namespace Game.API.Features.Tasks.Queries.GetTaskChoicesAnswers;

public class GetTaskChoicesAnswersDto
{
    public int Id { get; set; }
    public string Question { get; set; }
    public List<string> Answers { get; set; }
}