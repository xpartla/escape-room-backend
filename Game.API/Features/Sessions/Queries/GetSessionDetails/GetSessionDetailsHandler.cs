using Game.API.Data;
using Game.API.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Queries.GetSessionDetails;

public class GetSessionDetailsHandler : IRequestHandler<GetSessionDetailsQuery, SessionDetailsDto>
{
    private readonly GameDbContext _context;
    public GetSessionDetailsHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<SessionDetailsDto> Handle(GetSessionDetailsQuery request, CancellationToken cancellationToken)
    {
        var session = await _context.Sessions
            .Include(s => s.Leader)
            .Include(s => s.Players)
            .ThenInclude(p => p.Player)
            .Include(s => s.SessionTasks)
            .ThenInclude(st => st.Task)
            .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken);
        
        if (session == null)
        {
            throw new KeyNotFoundException("Session not found");
        }

        return new SessionDetailsDto
        {
            Id = session.Id,
            Name = session.Name,
            IsPublic = session.IsPublic,
            Status = session.Status,
            MapPath = session.MapPath,
            CreatedAt = session.CreatedAt,
            Leader = new Player
            {
                Id = session.Leader.Id,
                Name = session.Leader.Name
            },
            Players = session.Players.Select(sp => new Player
            {
                Id = sp.Player.Id,
                Name = sp.Player.Name
            }).ToList(),
            Tasks = session.SessionTasks.Select(st => new TaskEntity
            {
                Id = st.TaskId,
                Type = st.Task.Type,
                IsCompleted = st.IsCompleted,
            }).ToList()
        };

    }
}