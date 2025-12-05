using Game.Core.Entities;
using Game.Core.Interfaces;

namespace Game.API.Repositories;

public class MockTaskRepository : ITaskRepository
{
    private static readonly List<TaskItem> _tasks = new()
    {
        new TaskItem(1, "Čo znamená skratka API?", new List<string>() { "Application programming interface", "Application processing interface", "Advanced protocol interaction", "Automated program integration" }),
        new TaskItem(2, "Čo znamená skratka MVP?",new List<string>() { "Minimum viable product", "Maximum value product", "Managed value portfolio", "Most valuable proposition" }),
        new TaskItem(3, "Ktorá z týchto databáz je NoSQL?", new List<string>() { "MongoDB", "MySQL", "PostgreSQL", "Oracle" }),
        new TaskItem(4, "Maximálne koľko stĺpcov má štandardný CSS grid?", new List<string>() { "12", "6", "8", "Neobmedzene" }),
        new TaskItem(5, "Aká je funkcia Scrum Mastera?", new List<string>() { "Pomáha tímu a odstraňuje blockery", "Píše user stories", "Spravuje rozpočet", "Schvaľuje releasy" })
    };
    public Task<IEnumerable<TaskItem>> GetAllTasksAsync() => Task.FromResult(_tasks.AsEnumerable());
}