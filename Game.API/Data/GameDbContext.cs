using Game.API.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Game.API.Data;

public class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) {}
    public DbSet<Player> Players { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<SessionPlayer> SessionPlayers { get; set; }
    public DbSet<PlayerState> PlayerStates { get; set; }
    public DbSet<TaskProgress> TaskProgresses { get; set; }
    
    public DbSet<TaskEntity> Tasks { get; set; }
    public DbSet<TaskChoice> TaskChoices { get; set; }
    public DbSet<TaskMatchingPair> TaskMatchingPairs { get; set; }
    public DbSet<TaskCodeAnswer> TaskCodeAnswers { get; set; }
    
    public DbSet<SessionTask> SessionTasks { get; set; }
    public DbSet<Leaderboard> Leaderboards { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<SessionTask>()
            .HasIndex(st => new { st.SessionId, st.TaskId })
            .IsUnique();

    }
}

