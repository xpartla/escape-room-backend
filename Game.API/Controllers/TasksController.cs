using Game.API.Features.Tasks.Queries;
using Game.API.Features.Tasks.Queries.GetCorrectAnswerForTask;
using Game.API.Features.Tasks.Queries.GetTaskChoicesAnswers;
using Game.API.Features.Tasks.Queries.GetTasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Game.API.Controllers;
[ApiController]
[Route("[controller]")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("get-tasks")]
    public async Task<ActionResult<List<GetTasksDto>>> GetTasks()
    {
        var tasks = await _mediator.Send(new GetTasksQuery());
        return Ok(tasks);
    }

    [HttpGet("get-choice-answers")]
    public async Task<ActionResult<List<GetTaskChoicesAnswersDto>>> GetTaskChoicesAnswers()
    {
        var answers = await _mediator.Send(new GetTaskChoicesAnswersQuery());
        return Ok(answers);
    }

    [HttpGet("get-correct-answer/{taskId:int}")]
    public async Task<ActionResult<List<GetCorrectAnswerForTaskDto>>> GetCorrectAnswer(int taskId)
    {
        var correctAnswer = await _mediator.Send(new GetCorrectAnswerForTaskQuery{TaskId = taskId});
        return Ok(correctAnswer);
    }
}