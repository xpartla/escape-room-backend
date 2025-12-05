using MediatR;

namespace Game.API.Features.Sessions.Commands.ResetPlayerPositions;

public class ResetPlayerPositionsCommand : IRequest<int>
{
    public int SessionId { get; set; }
}