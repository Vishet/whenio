using Microsoft.EntityFrameworkCore;
using Whenio.Domain.Challenges;
using Whenio.Domain.Matches;

namespace Whenio.Application.Data;

public interface IAppDbContext
{
    DbSet<Match> Matches { get; }
    DbSet<Challenge> Challenges { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}