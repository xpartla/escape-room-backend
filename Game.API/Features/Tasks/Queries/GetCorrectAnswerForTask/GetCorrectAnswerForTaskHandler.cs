using Game.API.Data;
using Game.API.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Tasks.Queries.GetCorrectAnswerForTask;

public class GetCorrectAnswerForTaskHandler : IRequestHandler<GetCorrectAnswerForTaskQuery, GetCorrectAnswerForTaskDto>
{
    private readonly GameDbContext _context;

    public GetCorrectAnswerForTaskHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<GetCorrectAnswerForTaskDto> Handle(
        GetCorrectAnswerForTaskQuery request,
        CancellationToken cancellationToken)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == request.TaskId, cancellationToken);

        if (task == null)
        {
            return null;
        }

        GetCorrectAnswerForTaskDto dto = null;

        if (task.Type == TaskType.MultipleChoice)
        {
            dto = await _context.TaskChoices
                .Where(c => c.TaskEntityId == request.TaskId && c.IsCorrect)
                .Select(c => new GetCorrectAnswerForTaskDto
                {
                    AnswerId = c.Id,
                    TaskId = c.TaskEntityId,
                    Answer = c.Text
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
        else if (task.Type == TaskType.CodeCompletion)
        {
            dto = await _context.TaskCodeAnswers
                .Where(a => a.TaskEntityId == request.TaskId && a.IsCorrect)
                .Select(a => new GetCorrectAnswerForTaskDto
                {
                    AnswerId = a.Id,
                    TaskId = a.TaskEntityId,
                    Answer = a.CodeSnippet
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        return dto;
    }
}