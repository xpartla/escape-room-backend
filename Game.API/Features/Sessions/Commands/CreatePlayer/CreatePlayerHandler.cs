using Game.API.Data;
using Game.API.Data.Models;
using MediatR;

namespace Game.API.Features.Sessions.Commands.CreatePlayer;

public class CreatePlayerHandler : IRequestHandler<CreatePlayerCommand, int>
{
    private readonly GameDbContext _context;
    public CreatePlayerHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreatePlayerCommand request, CancellationToken cancellationToken)
    {
        var player = new Player
        {
            Name = request.Name
        };
        _context.Players.Add(player);
        await _context.SaveChangesAsync(cancellationToken);
        return player.Id;
    }
}