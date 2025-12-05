using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Queries.GetLeaderboard;

public class GetLeaderboardHandler : IRequestHandler<GetLeaderboardQuery, List<GetLeaderboardDto>>
{
    private readonly GameDbContext _context;
    public GetLeaderboardHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<List<GetLeaderboardDto>> Handle(GetLeaderboardQuery request, CancellationToken cancellationToken)
    {
        var results = await _context.Leaderboards
            .Include(l => l.Session)
            .ThenInclude(s => s.Players)
            .ThenInclude(sp => sp.Player)
            .OrderBy(l => l.TotalTime)
            .Select(l => new GetLeaderboardDto
            {
                TeamName = l.TeamName,
                TotalTime = l.TotalTime,
                SessionTime = l.SessionTime,
                Players = l.Session.Players.Select(sp => sp.Player.Name).ToList()
            }).ToListAsync(cancellationToken);
        return results;
    }
}