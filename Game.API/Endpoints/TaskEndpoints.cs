using Game.Core.Interfaces;
using Game.Core.Models;

namespace Game.API.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tasks", async (ITaskRepository repo) =>
        {
            var tasks = await repo.GetAllTasksAsync();
            return tasks.Select(t => new TaskModel
            {
                Id = t.Id,
                Question = t.Question,
                Choices = t.Choices.ToArray()
            });
        });
    }
}