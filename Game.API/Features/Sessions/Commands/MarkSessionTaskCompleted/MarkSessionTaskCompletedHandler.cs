using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.MarkSessionTaskCompleted;

public class MarkSessionTaskCompletedHandler : IRequestHandler<MarkSessionTaskCompletedCommand, bool>
{
    private readonly GameDbContext _context;

    public MarkSessionTaskCompletedHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(MarkSessionTaskCompletedCommand request, CancellationToken cancellationToken)
    {
        var sessionTask = await _context.SessionTasks
            .FirstOrDefaultAsync(s =>
                    s.SessionId == request.SessionId && s.TaskId == request.SessionTaskId,
                cancellationToken);

        if (sessionTask == null)
        {
            return false;
        }

        if (sessionTask.IsCompleted)
        {
            return true;
        }

        sessionTask.IsCompleted = true;
        sessionTask.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}