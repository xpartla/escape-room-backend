using MediatR;

namespace Game.API.Features.Sessions.Queries.GetIsSessionTaskCompleted;

public class GetIsSessionTaskCompletedQuery : IRequest<GetIsSessionTaskCompletedDto>
{
    public int SessionId { get; set; }
    public int TaskId { get; set; }
}