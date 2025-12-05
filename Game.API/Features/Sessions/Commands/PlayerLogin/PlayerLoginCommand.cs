using MediatR;

namespace Game.API.Features.Sessions.Commands.PlayerLogin;

public class PlayerLoginCommand  : IRequest<int>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Pin { get; set; }
}