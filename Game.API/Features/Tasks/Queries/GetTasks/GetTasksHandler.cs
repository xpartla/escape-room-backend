using Game.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Tasks.Queries.GetTasks;

public class GetTasksHandler : IRequestHandler<GetTasksQuery, List<GetTasksDto>>
{
    private readonly GameDbContext _context;

    public GetTasksHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<List<GetTasksDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _context.Tasks
            .ToListAsync(cancellationToken);
        return tasks.Select(t => new GetTasksDto
        {
            Id = t.Id,
            Question = t.Question,
            ImageUrl = t.ImageUrl
        }).ToList();
    }
}