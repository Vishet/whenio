using SharedKernel.Application.Messaging;

namespace Whenio.Application.Challenges.Queries;

public sealed record GetDailyChallengeQuery() : IQuery<DailyChallengeResponse>;