using Game.API.Data;
using Game.API.Endpoints;
using Game.API.Extensions;
using Game.API.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var frontendUrl = builder.Configuration["FrontendUrl"] ?? "http://localhost:3000";

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(80);
});

builder.Services.AddGameServices();
builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontend",
            policy =>
            {
                policy.WithOrigins(frontendUrl, "http://localhost:3000")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
    }); 

//builder.Services.AddSignalR();
builder.Services.AddSignalR().AddAzureSignalR();

builder.Services.AddMediatR(cfg=> cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();

var app = builder.Build();

app.UseCors("AllowFrontend");
app.MapControllers();
app.MapTaskEndpoints();
app.MapRoomEndpoints();
app.MapAssetEndpoints();
app.MapHub<GameHub>("/hubs/session");

app.Run();
