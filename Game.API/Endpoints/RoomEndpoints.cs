using System.Text.Json;
using Game.Core.Interfaces;
using Game.Core.Models;

namespace Game.API.Endpoints;

public static class RoomEndpoints
{
    public static void MapRoomEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/rooms/{roomId}", (string roomId) =>
        {
            var filePath = Path.Combine("Data", "Rooms", $"{roomId}.json");
            if (!File.Exists(filePath)) return Results.NotFound();
            
            var json = File.ReadAllText(filePath);
            var room = JsonSerializer.Deserialize<RoomModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return Results.Ok(room);
        });

        app.MapGet("/rooms", (IWebHostEnvironment env) =>
        {
            var dataPath = Path.Combine(env.ContentRootPath, ".", "Data", "Rooms");
            if (!Directory.Exists(dataPath)) return Results.NotFound("Data directory not present");
            var RoomFiles = Directory
                .GetFiles(dataPath, "*.json")
                .Select(Path.GetFileNameWithoutExtension)
                .ToList();
            return Results.Ok(RoomFiles);
        });
    }
}