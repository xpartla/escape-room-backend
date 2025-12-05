using MediatR;

namespace Game.API.Features.Sessions.Commands.MarkSessionTaskStarted;

public class MarkSessionTaskStartedCommand : IRequest<bool>
{
    public int SessionTaskId { get; set; }
    public int SessionId { get; set; }
}