using MediatR;

namespace Game.API.Features.Sessions.Queries.GetAvailableSessions;

public record GetAvailableSessionsQuery() : IRequest<List<AvailableSessionsDto>>
{
    
}