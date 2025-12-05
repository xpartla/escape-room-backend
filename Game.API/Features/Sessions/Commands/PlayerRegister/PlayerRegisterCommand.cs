using MediatR;

namespace Game.API.Features.Sessions.Commands.PlayerRegister;

public class PlayerRegisterCommand : IRequest<int>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Pin { get; set; }
}