using MediatR;

namespace Game.API.Features.Sessions.Queries.GetSessionDetails;

public class GetSessionDetailsQuery : IRequest<SessionDetailsDto>
{
    public int SessionId { get; set; }
}