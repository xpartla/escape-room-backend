using MediatR;

namespace Game.API.Features.Sessions.Queries.GetAmountCompletedSessionTasks;

public class GetAmountCompletedSessionTasksQuery : IRequest<GetAmountCompletedSessionTasksDto>
{
    public int SessionId { get; set; }
}