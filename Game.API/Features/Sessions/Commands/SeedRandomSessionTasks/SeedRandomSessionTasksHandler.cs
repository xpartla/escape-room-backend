using Game.API.Data;
using Game.API.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.SeedRandomSessionTasks;

public class SeedRandomSessionTasksHandler : IRequestHandler<SeedRandomSessionTasksCommand, int>
{
    private readonly GameDbContext _context;

    public SeedRandomSessionTasksHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(SeedRandomSessionTasksCommand request, CancellationToken cancellationToken)
    {
        var usedTaskIds = await _context.SessionTasks
            .Where(st => st.SessionId == request.SessionId)
            .Select(st => st.TaskId)
            .ToListAsync(cancellationToken);

        var randomTasks = await _context.Tasks
            .Where(t => !usedTaskIds.Contains(t.Id))
            .OrderBy(t => Guid.NewGuid())
            .Take(request.NumberOfTasks)
            .ToListAsync(cancellationToken);

        var newSessionTasks = new List<SessionTask>();
        foreach (var task in randomTasks)
        {
            if (!usedTaskIds.Contains(task.Id))
            {
                newSessionTasks.Add(new SessionTask
                {
                    SessionId = request.SessionId,
                    TaskId = task.Id,
                    IsCompleted = false
                });
            }
        }

        if (newSessionTasks.Count > 0)
        {
            _context.SessionTasks.AddRange(newSessionTasks);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return newSessionTasks.Count;
    }
}