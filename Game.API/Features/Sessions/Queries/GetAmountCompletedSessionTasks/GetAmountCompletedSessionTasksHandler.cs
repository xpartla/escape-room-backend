using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Queries.GetAmountCompletedSessionTasks;

public class GetAmountCompletedSessionTasksHandler : IRequestHandler<GetAmountCompletedSessionTasksQuery, GetAmountCompletedSessionTasksDto>
{
    private readonly GameDbContext _context;

    public GetAmountCompletedSessionTasksHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<GetAmountCompletedSessionTasksDto> Handle(GetAmountCompletedSessionTasksQuery request,
        CancellationToken cancellationToken)
    {
        var all = await _context.SessionTasks
            .CountAsync(s => s.SessionId == request.SessionId);

        var completed = await _context.SessionTasks
            .CountAsync(s => s.SessionId == request.SessionId && s.IsCompleted);

        return new GetAmountCompletedSessionTasksDto
        {
            Completed = completed,
            All = all
        };
    }
}