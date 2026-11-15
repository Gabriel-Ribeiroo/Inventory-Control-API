namespace Core.Out;

public interface IUnitOfWork
{
    Task CommitAsync(CancellationToken ct); 
}
