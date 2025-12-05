using Game.API.Data;
using Game.API.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Queries.GetSessionTasks;

public class GetSessionTasksHandler : IRequestHandler<GetSessionTasksQuery, List<GetSessionTasksDto>>
{
    private readonly GameDbContext _context;

    public GetSessionTasksHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<List<GetSessionTasksDto>> Handle(GetSessionTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _context.SessionTasks
            .Where(st => st.SessionId == request.SessionId)
            .Select(st => new GetSessionTasksDto
            {
                Id = st.Task.Id,
                Question = st.Task.Question,
                Choices = st.Task.Type == TaskType.MultipleChoice ? st.Task.Choices
                    .Select(c => new ChoiceDto
                    {
                        Id = c.Id,
                        Text = c.Text
                    }).ToList() : new List<ChoiceDto>(),
                IsCompleted = st.IsCompleted,
                
            })
            .ToListAsync(cancellationToken);
        return tasks;
    }
}