using MediatR;

namespace Game.API.Features.Sessions.Commands.JoinSession;

public class JoinSessionCommand : IRequest<bool>
{
    public int SessionId { get; set; }
    public int PlayerId { get; set; }
    public string? Password { get; set; }
}