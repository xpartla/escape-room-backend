using MediatR;

namespace Game.API.Features.Sessions.Commands.MarkSessionTaskCompleted;

public class MarkSessionTaskCompletedCommand : IRequest<bool>
{
    public int SessionTaskId { get; set; }
    public int SessionId { get; set; }
}