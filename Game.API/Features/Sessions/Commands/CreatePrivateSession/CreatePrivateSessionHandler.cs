using Game.API.Data;
using Game.API.Data.Models;
using Game.API.Features.Sessions.Queries.GetAvailableSessions;
using Game.API.Hubs;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.CreatePrivateSession;

public class CreatePrivateSessionHandler : IRequestHandler<CreatePrivateSessionCommand, int>
{
    private readonly GameDbContext _context;
    private readonly IHubContext<GameHub> _hubContext;

    public CreatePrivateSessionHandler(GameDbContext context, IHubContext<GameHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }
    public async Task<int> Handle(CreatePrivateSessionCommand request, CancellationToken cancellationToken)
    {
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var leader = await _context.Players.FindAsync(request.LeaderId);
        if (leader == null)
        {
            throw new Exception("Leader not found");
        }
        var session = new Session
        {
            Name = request.Name,
            IsPublic = false,
            PasswordHash = passwordHash,
            Leader = leader,
            MapPath = request.MapPath,
            Status = "Waiting for players",
            CreatedAt = DateTime.UtcNow
        };
        Random r = new Random();
        var sessionPlayer = new SessionPlayer
        {
            Session = session,
            Player = leader,
            Role = "Leader",
            Connected = true,
            X = r.Next(7,15),
            Y = 10
        };
        session.Players = new List<SessionPlayer> { sessionPlayer };
        _context.Sessions.Add(session);

        await _context.SaveChangesAsync(cancellationToken);

        await _hubContext.Clients.All.SendAsync("AvailableSessionsUpdated", await GetAvailableSessions(), cancellationToken);        
        
        return session.Id;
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