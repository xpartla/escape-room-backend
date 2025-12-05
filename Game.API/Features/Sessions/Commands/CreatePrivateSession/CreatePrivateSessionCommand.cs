using MediatR;

namespace Game.API.Features.Sessions.Commands.CreatePrivateSession;

public class CreatePrivateSessionCommand : IRequest<int>
{
    public string Name { get; set; }
    public int LeaderId { get; set; }
    public string MapPath { get; set; }
    public string Password { get; set; }
}