using Game.API.Features.Tasks.Queries.GetTaskChoicesAnswers;
using MediatR;

namespace Game.API.Features.Tasks.Queries;

public record GetTaskChoicesAnswersQuery() : IRequest<List<GetTaskChoicesAnswersDto>>
{
    
}