using SharedKernel.Application.Messaging;

namespace Whenio.Application.Matches.Queries;

public sealed record GetMatchesQuery() : IQuery<List<MatchResponse>>;