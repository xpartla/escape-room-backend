using Game.API.Features.Sessions.Commands.CreatePlayer;
using Game.API.Features.Sessions.Commands.PlayerLogin;
using Game.API.Features.Sessions.Commands.PlayerRegister;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Game.API.Controllers;

[ApiController]
[Route("[controller]")]
public class PlayersController : ControllerBase
{
    private readonly IMediator _mediator;
    public PlayersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreatePlayer([FromBody] CreatePlayerCommand command)
    {
        var playerId = await _mediator.Send(command);
        return Ok(playerId);   
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginPlayer([FromBody] PlayerLoginCommand command)
    {
        var playerId = await _mediator.Send(command);
        return Ok(playerId);
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterPlayer([FromBody] PlayerRegisterCommand command)
    {
        var playerId = await _mediator.Send(command);
        return Ok(playerId);
    }
}