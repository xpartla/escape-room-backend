using MediatR;

namespace Game.API.Features.Sessions.Queries.GetLeaderboard;

public record GetLeaderboardQuery() : IRequest<List<GetLeaderboardDto>>
{
    
}