using Game.API.Data;
using Game.API.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.PlayerLogin;

public class PlayerLoginHandler : IRequestHandler<PlayerLoginCommand, int>
{
    private readonly GameDbContext _context;

    public PlayerLoginHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(PlayerLoginCommand request, CancellationToken cancellationToken)
    {
        var player = await _context.Players
            .FirstOrDefaultAsync(p => p.Name == request.Name, cancellationToken);

        if (player == null)
        {
            throw new UnauthorizedAccessException("Invalid name or PIN.");
        }

        var hasher = new PasswordHasher<Player>();
        var verifyResult = hasher.VerifyHashedPassword(player, player.PinHash, request.Pin);

        if (verifyResult == PasswordVerificationResult.Success ||
            verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            return player.Id;
        }

        throw new UnauthorizedAccessException("Invalid name or PIN.");
    }
}