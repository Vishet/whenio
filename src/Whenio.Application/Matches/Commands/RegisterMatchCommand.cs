using SharedKernel.Application.DTOs;
using SharedKernel.Application.Messaging;

namespace Whenio.Application.Matches.Commands;

public sealed record RegisterMatchCommand(Guid? PlayerId, int? Score) 
    : ICommand<CreateCommandResponse>;
