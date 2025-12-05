using Game.API.Data;
using Game.API.Data.Models;
using Game.API.Features.Sessions.Queries.GetAvailableSessions;
using Game.API.Hubs;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.JoinSession;

public class JoinSessionHandler : IRequestHandler<JoinSessionCommand, bool>
{
    private readonly GameDbContext _context;
    private readonly IHubContext<GameHub> _hubContext;
    public JoinSessionHandler(GameDbContext context,  IHubContext<GameHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }
    public async Task<bool> Handle(JoinSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _context.Sessions
            .Include(s => s.Players)
            .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken);
        
        if (session == null)
        {
            throw new Exception("Session not found");
        }

        if (session.Players.Any(p => p.PlayerId == request.PlayerId))
        {
            return true;
        }

        if (!session.IsPublic)
        {
            if (string.IsNullOrEmpty(request.Password) || (!BCrypt.Net.BCrypt.Verify(request.Password, session.PasswordHash)))
            {
                throw new Exception("Invalid password");
            }
        }

        Random r = new Random();
        var sessionPlayer = new SessionPlayer
        {
            SessionId = session.Id,
            PlayerId = request.PlayerId,
            Role = "Player",
            Connected = true,
            X = r.Next(7,15),
            Y = 10
        };
        _context.SessionPlayers.Add(sessionPlayer);
        await _context.SaveChangesAsync(cancellationToken);
        
        await _hubContext.Clients.All.SendAsync("AvailableSessionsUpdated", await GetAvailableSessions(), cancellationToken);        
        
        return true;
    }
    
    private async Task<List<AvailableSessionsDto>> GetAvailableSessions()
    {
        var sessions = await _context.Sessions
            .Include(s => s.Players)
            .Where(s => s.Status == "Waiting for players" && s.Players.Count < 5)
            .ToListAsync();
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