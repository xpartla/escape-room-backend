using MediatR;

namespace Game.API.Features.Tasks.Queries.GetTasks;

public record GetTasksQuery() : IRequest<List<GetTasksDto>>
{
    
}