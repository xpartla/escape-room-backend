using MediatR;

namespace Game.API.Features.Sessions.Commands.DeleteSessionTasks;

public class DeleteSessionTasksCommand : IRequest<int>
{
    public int SessionId { get; set; }
}