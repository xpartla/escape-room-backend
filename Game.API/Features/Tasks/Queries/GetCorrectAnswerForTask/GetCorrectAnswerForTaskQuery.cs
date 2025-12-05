using MediatR;

namespace Game.API.Features.Tasks.Queries.GetCorrectAnswerForTask;

public class GetCorrectAnswerForTaskQuery : IRequest<GetCorrectAnswerForTaskDto>
{
    public int TaskId { get; set; }
}