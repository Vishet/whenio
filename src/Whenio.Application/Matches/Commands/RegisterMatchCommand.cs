using SharedKernel.Application.Messaging;
using Whenio.Application.Matches.Queries;

namespace Whenio.Application.Matches.Commands;

public sealed record RegisterMatchCommand(
    Guid? PlayerId,
    Guid? ChallengeId,
    int? GuessedSecond) : ICommand<MatchResponse>;
