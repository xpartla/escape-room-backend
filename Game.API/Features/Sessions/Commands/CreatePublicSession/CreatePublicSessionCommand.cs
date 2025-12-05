using MediatR;

namespace Game.API.Features.Sessions.Commands.CreatePublicSession;

public class CreatePublicSessionCommand: IRequest<int>
{
    public string Name { get; set; }
    public int LeaderId { get; set; }
    public string MapPath { get; set; }
}