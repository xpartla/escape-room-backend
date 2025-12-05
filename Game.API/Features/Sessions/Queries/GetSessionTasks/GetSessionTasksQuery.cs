using MediatR;

namespace Game.API.Features.Sessions.Queries.GetSessionTasks;

public class GetSessionTasksQuery : IRequest<List<GetSessionTasksDto>>
{
    public int SessionId { get; set; }
}