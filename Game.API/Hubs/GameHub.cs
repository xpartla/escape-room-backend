using Game.API.Data;
using Game.API.Data.Models;
using Game.API.Features.Sessions.Commands.SeedRandomSessionTasks;
using Game.API.Features.Sessions.Queries.GetAvailableSessions;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Hubs;

public class GameHub : Hub
{
    private readonly GameDbContext _context;
    private readonly IMediator _mediator;
    
    public GameHub(GameDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public async Task JoinSession(int sessionId, int playerId)
    {
        var player = await _context.Players.FindAsync(playerId);
        var session = await _context.Sessions.FindAsync(sessionId);

        if (player == null || session == null) return;

        await Groups.AddToGroupAsync(Context.ConnectionId, $"session-{sessionId}");

        var playersInSession = await _context.SessionPlayers
            .Where(sp => sp.SessionId == sessionId)
            .Include(sp => sp.Player)
            .Select(sp => new 
            { 
                Id = sp.Player.Id, 
                Name = sp.Player.Name, 
                X = sp.X, 
                Y = sp.Y 
            })
            .ToListAsync();

        await Clients.Caller.SendAsync("PlayerList", playersInSession);

        var completedTaskIds = await _context.SessionTasks
            .Where(st => st.SessionId == sessionId && st.IsCompleted)
            .Select(st => st.TaskId)
            .ToListAsync();

        await Clients.Caller.SendAsync("CompletedTasks", completedTaskIds);

        var joinedPlayer = await _context.SessionPlayers
            .Include(sp => sp.Player)
            .FirstOrDefaultAsync(sp => sp.SessionId == sessionId && sp.PlayerId == playerId);

        if (joinedPlayer != null)
        {
            await Clients.GroupExcept($"session-{sessionId}", Context.ConnectionId)
                .SendAsync("PlayerJoined", new
                {
                    Id = joinedPlayer.Player.Id,
                    Name = joinedPlayer.Player.Name,
                    X = joinedPlayer.X,
                    Y = joinedPlayer.Y
                });
        };
        
        var sessionTimers = await _context.Sessions
            .Where(s => s.Id == sessionId)
            .Select(s => new {
                SessionStartedAt = s.StartedAt,
                TaskTimes = s.SessionTasks
                    .Select(t => new { t.TaskId, t.StartedAt, t.CompletedAt, t.IsCompleted })
                    .ToList()
            })
            .FirstAsync();

        await Clients.Caller.SendAsync("TimerSync", sessionTimers);
    }

    public async Task SendMovement(int sessionId, int playerId, int x, int y)
    {
        var sessionPlayer = await _context.SessionPlayers
            .FirstOrDefaultAsync(sp => sp.SessionId == sessionId && sp.PlayerId == playerId);

        if (sessionPlayer != null)
        {
            sessionPlayer.X = x;
            sessionPlayer.Y = y;
            _context.SessionPlayers.Update(sessionPlayer);
            await _context.SaveChangesAsync();
        }

        await Clients.Group($"session-{sessionId}")
            .SendAsync("PlayerMoved", new { playerId, x, y });
    }

    public async Task BroadcastAvailableSessions()
    {
        var sessions = await _context.Sessions
            .Include(s => s.Players)
            .Where(s => s.Status == "Waiting for players")
            .Where(s => s.Players.Count <= 5)
            .ToListAsync();
        var available = sessions.Select(s => new AvailableSessionsDto
        {
            SessionId = s.Id,
            Name = s.Name,
            IsPublic = s.IsPublic,
            CurrentPlayers = s.Players.Count,
            Status = s.Status,
        }).ToList();
        await Clients.Caller.SendAsync("AvailableSessionsUpdated", available);
    }
    
    public async Task CompleteTask(int sessionId, int taskId, int playerId)
    {
        var sessionTask = await _context.SessionTasks
            .FirstOrDefaultAsync(st => st.SessionId == sessionId && st.TaskId == taskId);

        if (sessionTask != null && !sessionTask.IsCompleted)
        {
            sessionTask.IsCompleted = true;
            sessionTask.CompletedAt = DateTime.UtcNow;       
            _context.SessionTasks.Update(sessionTask);
            await _context.SaveChangesAsync();
        }

        await Clients.Group($"session-{sessionId}")
            .SendAsync("TaskCompleted", new { taskId, playerId, completedAt = sessionTask?.CompletedAt });
    }
    
    public async Task BroadcastTaskStarted(int sessionId, int taskId, DateTime startedAt)
    {
        var sessionTask = await _context.SessionTasks
            .FirstOrDefaultAsync(st => st.SessionId == sessionId && st.TaskId == taskId);

        if (sessionTask == null) return;

        var session = await _context.Sessions.FirstAsync(s => s.Id == sessionId);

        if (session.StartedAt == null)
        {
            session.StartedAt = startedAt;
            _context.Sessions.Update(session);
        }

        if (sessionTask.StartedAt == null)
        {
            sessionTask.StartedAt = startedAt;
            _context.SessionTasks.Update(sessionTask);
        }

        await _context.SaveChangesAsync();

        await Clients.Group($"session-{sessionId}")
            .SendAsync("TaskStarted", new { taskId, startedAt });

        if (session.StartedAt == startedAt)
        {
            await Clients.Group($"session-{sessionId}")
                .SendAsync("SessionStarted", new { startedAt });
        }
    }
    
    public async Task ResetRound(int sessionId, int numberOfTasks = 5)
    {
        var players = await _context.SessionPlayers
            .Where(sp => sp.SessionId == sessionId)
            .ToListAsync();

        var random = new Random();
        foreach (var p in players)
        {
            p.Y = 10;
            p.X = random.Next(7, 15);
        }

        await _context.SaveChangesAsync();

        var seedCommand = new SeedRandomSessionTasksCommand
        {
            SessionId = sessionId,
            NumberOfTasks = numberOfTasks
        };
        var tasksSeeded = await _mediator.Send(seedCommand);

        var spawnPositions = players.Select(p => new { playerId = p.PlayerId, x = p.X, y = p.Y });
        await Clients.Group($"session-{sessionId}").SendAsync("RoundReset", new
        {
            sessionId,
            spawnPositions,
            numberOfTasks = tasksSeeded
        });
    }
    
    public async Task SyncSessionTimers(int sessionId)
    {
        var session = await _context.Sessions
            .Include(s => s.SessionTasks)
            .FirstOrDefaultAsync(s => s.Id == sessionId);

        if (session == null)
        {
            await Clients.Caller.SendAsync("Error", "Session not found");
            return;
        }

        var firstTaskStartedAt = session.SessionTasks
            .Where(t => t.StartedAt != null)
            .OrderBy(t => t.StartedAt)
            .Select(t => t.StartedAt)
            .FirstOrDefault();

        var response = new
        {
            sessionId = session.Id,
            sessionStartedAt = session.StartedAt ?? firstTaskStartedAt,
            tasks = session.SessionTasks.Select(t => new
            {
                taskId = t.TaskId,
                startedAt = t.StartedAt,
                completedAt = t.CompletedAt,
                isCompleted = t.IsCompleted
            }),
            totalTaskTime = session.SessionTasks
                .Where(t => t.StartedAt != null)
                .Sum(t =>
                    ((t.CompletedAt ?? DateTime.UtcNow) - t.StartedAt!.Value).TotalSeconds
                )
        };

        await Clients.Caller.SendAsync("TimerSync", response);
    }

    
}