using Core.Domain.Exceptions;
using Core.Out;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Out.Db;

public sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{

    public async Task CommitAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("O registro foi alterado por outra operação. Tente novamente.");
        }
    }

}
