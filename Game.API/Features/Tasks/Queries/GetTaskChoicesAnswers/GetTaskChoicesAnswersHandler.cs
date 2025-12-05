using Game.API.Data;
using Game.API.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Tasks.Queries.GetTaskChoicesAnswers;

public class GetTaskChoicesAnswersHandler : IRequestHandler<GetTaskChoicesAnswersQuery, List<GetTaskChoicesAnswersDto>>
{
    private readonly GameDbContext _context;

    public GetTaskChoicesAnswersHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<List<GetTaskChoicesAnswersDto>> Handle(
        GetTaskChoicesAnswersQuery request,
        CancellationToken cancellationToken)
    {
        var answers = await _context.TaskChoices
            .Where(t => t.TaskEntity.Type == TaskType.MultipleChoice)
            .GroupBy(t => new { t.TaskEntityId, t.TaskEntity.Question })
            .Select(g => new GetTaskChoicesAnswersDto
            {
                Id = g.Key.TaskEntityId,
                Question = g.Key.Question,
                Answers = g.Select(c => c.Text).ToList()
            })
            .ToListAsync(cancellationToken);

        return answers;
    }
}