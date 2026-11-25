namespace StarterTemplate.Web.Interfaces.Persistence;

public interface IUnitOfWork
{
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}