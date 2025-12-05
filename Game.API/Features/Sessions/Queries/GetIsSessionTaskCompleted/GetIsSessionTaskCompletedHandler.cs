using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Queries.GetIsSessionTaskCompleted;

public class GetIsSessionTaskCompletedHandler : IRequestHandler<GetIsSessionTaskCompletedQuery, GetIsSessionTaskCompletedDto>
{
    private readonly GameDbContext _context;

    public GetIsSessionTaskCompletedHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<GetIsSessionTaskCompletedDto> Handle(GetIsSessionTaskCompletedQuery request,
        CancellationToken cancellationToken)
    {
        var isCompleted = await _context.SessionTasks
            .Where(st => st.SessionId == request.SessionId && st.TaskId == request.TaskId)
            .Select(st => new GetIsSessionTaskCompletedDto
            {
                Completed = st.IsCompleted
            })
            .FirstAsync(cancellationToken);
        return isCompleted;
    }
}