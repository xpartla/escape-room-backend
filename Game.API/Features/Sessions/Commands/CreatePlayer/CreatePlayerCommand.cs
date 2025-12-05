using MediatR;

namespace Game.API.Features.Sessions.Commands.CreatePlayer;

public class CreatePlayerCommand : IRequest<int>
{
    public int Id { get; set; }
    public string Name { get; set; }
}