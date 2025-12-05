using MediatR;

namespace Game.API.Features.Sessions.Commands.SeedRandomSessionTasks;

public class SeedRandomSessionTasksCommand : IRequest<int>
{
    public int SessionId { get; set; }
    public int NumberOfTasks { get; set; } = 5;
}