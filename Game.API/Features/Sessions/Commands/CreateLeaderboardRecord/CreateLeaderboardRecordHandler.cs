using Game.API.Data;
using Game.API.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.CreateLeaderboardRecord;

public class CreateLeaderboardRecordHandler : IRequestHandler<CreateLeaderboardRecordCommand, int>
{
    private readonly GameDbContext _context;

    public CreateLeaderboardRecordHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateLeaderboardRecordCommand request, CancellationToken cancellationToken)
    {
        var session = await _context.Sessions
            .Include(s => s.SessionTasks)
            .FirstOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken);
        
        if (session == null)
        {
            throw new Exception("Session not found");
        }

        if (!session.SessionTasks.All(st => st.IsCompleted))
        {
            throw new Exception("Not all tasks are completed");
        }

        if (session.SessionTasks.Any(st => !st.StartedAt.HasValue || !st.CompletedAt.HasValue))
        {
            throw new Exception("Some tasks are missing timestamps");
        }
        
        var totalTime = session.SessionTasks
            .Where(st => st.IsCompleted && st.StartedAt.HasValue && st.CompletedAt.HasValue)
            .Aggregate(TimeSpan.Zero, (sum, task) => 
                sum + (task.CompletedAt!.Value - task.StartedAt!.Value));
        
        var startedAt = session.SessionTasks.Min(st => st.StartedAt)!;
        var completedAt = session.SessionTasks.Max(st => st.CompletedAt)!;
        
        var entry = new Leaderboard
        {
            SessionId = session.Id,
            TeamName = session.Name,
            TotalTime = totalTime,
            CompletedAt = completedAt.Value,
            SessionTime = completedAt.Value - startedAt.Value
        };
        
        _context.Leaderboards.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);
        return entry.Id;
    }
}