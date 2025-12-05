using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Queries.GetAvailableSessions;

public class GetAvailableSessionsHandler : IRequestHandler<GetAvailableSessionsQuery, List<AvailableSessionsDto>>
{
    private readonly GameDbContext _context;
    public GetAvailableSessionsHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<List<AvailableSessionsDto>> Handle(GetAvailableSessionsQuery request,
        CancellationToken cancellationToken)
    {
        var sessions = await _context.Sessions
            .Include(s => s.Players)
            .Where(s=>s.Status=="Waiting for players")
            .Where(s=>s.Players.Count<5)
            .ToListAsync(cancellationToken);
        return sessions.Select(s => new AvailableSessionsDto
        {
            SessionId = s.Id,
            Name = s.Name,
            IsPublic = s.IsPublic,
            CurrentPlayers = s.Players.Count,
            Status = s.Status
        }).ToList();
    }
}