using Microsoft.EntityFrameworkCore;
using Whenio.Domain.Matches;

namespace Whenio.Application.Data;

public interface IAppDbContext
{
    DbSet<Match> Matches { get; set; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}