using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.MarkSessionTaskStarted;

public class MarkSessionTaskStartedHandler : IRequestHandler<MarkSessionTaskStartedCommand, bool>
{
    private readonly GameDbContext _context;

    public MarkSessionTaskStartedHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(MarkSessionTaskStartedCommand request, CancellationToken cancellationToken)
    {
        var sessionTask = await _context.SessionTasks
            .FirstOrDefaultAsync(s =>
                s.SessionId == request.SessionId && s.TaskId == request.SessionTaskId, cancellationToken);
        if (sessionTask == null)
        {
            return false;
        }

        if (sessionTask.StartedAt != null)
        {
            return true;
        }

        sessionTask.StartedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}