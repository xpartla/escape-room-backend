using MediatR;

namespace Game.API.Features.Sessions.Commands.CreateLeaderboardRecord;

public class CreateLeaderboardRecordCommand : IRequest<int>
{
    public int SessionId { get; set; }
}