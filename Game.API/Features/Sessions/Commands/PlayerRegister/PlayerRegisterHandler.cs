using Game.API.Data;
using Game.API.Data.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Features.Sessions.Commands.PlayerRegister;

public class PlayerRegisterHandler : IRequestHandler<PlayerRegisterCommand, int>
{
    private readonly GameDbContext _context;

    public PlayerRegisterHandler(GameDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(PlayerRegisterCommand request, CancellationToken cancellationToken)
    {
        var existing = await _context.Players
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Name == request.Name, cancellationToken);

        if (existing != null)
        {
            throw new InvalidOperationException($"Player with name '{request.Name}' already exists.");
        }

        var player = new Player
        {
            Name = request.Name
        };

        var hasher = new PasswordHasher<Player>();
        player.PinHash = hasher.HashPassword(player, request.Pin);

        _context.Players.Add(player);
        await _context.SaveChangesAsync(cancellationToken);

        return player.Id;
    }
}