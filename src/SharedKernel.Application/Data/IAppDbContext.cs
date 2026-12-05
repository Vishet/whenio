namespace SharedKernel.Application.Data;
using Microsoft.EntityFrameworkCore;

public interface IAppDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}