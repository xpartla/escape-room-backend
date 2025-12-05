using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.DeleteSessionTasks;

public class DeleteSessionTasksHandler : IRequestHandler<DeleteSessionTasksCommand, int>
{
    private readonly GameDbContext _context;

    public DeleteSessionTasksHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(DeleteSessionTasksCommand request, CancellationToken cancellationToken)
    {
        var tasksToDelete = await _context.SessionTasks
            .Where(st => st.SessionId == request.SessionId)
            .ToListAsync(cancellationToken);

        if (!tasksToDelete.Any())
            return 0;

        _context.SessionTasks.RemoveRange(tasksToDelete);
        await _context.SaveChangesAsync(cancellationToken);

        return tasksToDelete.Count;
    }
}