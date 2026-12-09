using SharedKernel.Application.Messaging;

namespace Whenio.Application.Matches.Queries;

public sealed record GetMatchQuery(Guid MatchId) : IQuery<MatchResponse>;