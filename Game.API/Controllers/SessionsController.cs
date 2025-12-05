using Game.API.Features.Sessions.Commands.CreateLeaderboardRecord;
using Game.API.Features.Sessions.Commands.CreatePrivateSession;
using Game.API.Features.Sessions.Commands.CreatePublicSession;
using Game.API.Features.Sessions.Commands.DeleteSessionTasks;
using Game.API.Features.Sessions.Commands.JoinSession;
using Game.API.Features.Sessions.Commands.MarkSessionTaskCompleted;
using Game.API.Features.Sessions.Commands.MarkSessionTaskStarted;
using Game.API.Features.Sessions.Commands.ResetPlayerPositions;
using Game.API.Features.Sessions.Commands.SeedRandomSessionTasks;
using Game.API.Features.Sessions.Queries.GetAmountCompletedSessionTasks;
using Game.API.Features.Sessions.Queries.GetAvailableSessions;
using Game.API.Features.Sessions.Queries.GetIsSessionTaskCompleted;
using Game.API.Features.Sessions.Queries.GetLeaderboard;
using Game.API.Features.Sessions.Queries.GetSessionDetails;
using Game.API.Features.Sessions.Queries.GetSessionTasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Game.API.Controllers;

[ApiController]
[Route("[controller]")]
public class SessionsController : ControllerBase
{
    private readonly IMediator _mediator;
    public SessionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create-public")]
    public async Task<IActionResult> CreatePublicSession([FromBody] CreatePublicSessionCommand command)
    {
        var sessionId = await _mediator.Send(command);
        return Ok(sessionId);
    }

    [HttpPost("create-private")]
    public async Task<IActionResult> CreatePrivateSession([FromBody] CreatePrivateSessionCommand command)
    {
        var sessionId = await _mediator.Send(command);
        return Ok(sessionId);   
    }

    [HttpPost("{sessionId}/join")]
    public async Task<IActionResult> JoinSession(int sessionId, [FromBody] JoinSessionCommand command)
    {
        var success = await _mediator.Send(command);

        if (!success)
        {
            return BadRequest("Unable to join session");
        }
        return Ok("Joined Session successfully");   
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<AvailableSessionsDto>>> GetAvailableSessions()
    {
        var sessions = await _mediator.Send(new GetAvailableSessionsQuery());
        return Ok(sessions);   
    }
    
    [HttpGet("{sessionId}")]
    public async Task<ActionResult<SessionDetailsDto>> GetSessionDetails(int sessionId)
    {
        var session = await _mediator.Send(new GetSessionDetailsQuery {SessionId = sessionId});
        return Ok(session);   
    }

    [HttpPost("{sessionId}/seed-tasks")]
    public async Task<IActionResult> SeedRandomSessionTasks(int sessionId,
        [FromBody] SeedRandomSessionTasksCommand command)
    {
        command.SessionId = sessionId;
        var count = await _mediator.Send(command);
        return Ok(new { TaskSeeded = count });
    }

    [HttpPost("{sessionId}/tasks/{taskId}/start")]
    public async Task<IActionResult> MarkTaskStarted(int sessionId, int taskId)
    {
        var success = await _mediator.Send(new MarkSessionTaskStartedCommand
        {
            SessionId = sessionId,
            SessionTaskId = taskId
        });
        if (!success)
        {
            return NotFound("Session Task not found");
        }

        return Ok("Task marked as started");
    }

    [HttpPost("{sessionId}/tasks/{taskId}/complete")]
    public async Task<IActionResult> MarkAsCompleted(int sessionId, int taskId)
    {
        var success = await _mediator.Send(new MarkSessionTaskCompletedCommand
        {
            SessionId = sessionId,
            SessionTaskId = taskId
        });
        
        if (!success)
        {
            return NotFound("Session Task not found");
        }

        return Ok("Task marked as completed");
    }

    [HttpGet("{sessionId}/task-amount-completed")]
    public async Task<IActionResult> AmountOfCompletedTasks(int sessionId)
    {
        var tasks = await _mediator.Send(new GetAmountCompletedSessionTasksQuery{SessionId = sessionId});
        return Ok(tasks);
    }

    [HttpGet("{sessionId}/get-tasks")]
    public async Task<IActionResult> GetTasks(int sessionId)
    {
        var tasks = await _mediator.Send(new GetSessionTasksQuery { SessionId = sessionId });
        return Ok(tasks);
    }

    [HttpGet("{sessionId}/tasks/{taskId}/is-completed")]
    public async Task<IActionResult> GetIsTaskCompleted(int sessionId, int taskId)
    {
        var isCompleted = await _mediator.Send(new GetIsSessionTaskCompletedQuery
            { SessionId = sessionId, TaskId = taskId });
        return Ok(isCompleted);
    }
    
    [HttpDelete("{sessionId}/tasks")]
    public async Task<IActionResult> DeleteSessionTasks(int sessionId)
    {
        var command = new DeleteSessionTasksCommand { SessionId = sessionId };
        var deletedCount = await _mediator.Send(command);

        return Ok(new { TasksDeleted = deletedCount });
    }

    [HttpPost("{sessionId}/reset-players")]
    public async Task<IActionResult> ResetPlayers(int sessionId)
    {
        var command = new ResetPlayerPositionsCommand{SessionId = sessionId};
        var resetCount = await _mediator.Send(command);
        return Ok(new { PlayersResetted = resetCount });
    }

    [HttpPost("{sessionId}/write-leaderboard")]
    public async Task<IActionResult> WriteToLeaderboard(int sessionId)
    {
        var command = new CreateLeaderboardRecordCommand{SessionId = sessionId};
        var success = await _mediator.Send(command);
        return Ok(new { LeaderboardRecordWritten = success });   
    }

    [HttpGet("get-leaderboard")]
    public async Task<IActionResult> GetLeaderboard()
    {
        var leaderboard = await _mediator.Send(new GetLeaderboardQuery());
        return Ok(leaderboard);    }
}