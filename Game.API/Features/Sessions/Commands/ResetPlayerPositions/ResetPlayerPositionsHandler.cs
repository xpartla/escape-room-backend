using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.ResetPlayerPositions;

public class ResetPlayerPositionsHandler : IRequestHandler<ResetPlayerPositionsCommand, int>
{
    private readonly GameDbContext _context;

    public ResetPlayerPositionsHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(ResetPlayerPositionsCommand request, CancellationToken cancellationToken)
    {
        var players = await _context.SessionPlayers
            .Where(s => s.SessionId == request.SessionId)
            .ToListAsync(cancellationToken);
        
        var random = new Random();
        foreach (var player in players)
        {
            player.Y = 10;
            player.X = random.Next(7, 15);
        }
        await _context.SaveChangesAsync(cancellationToken);
        return players.Count;
    }
}