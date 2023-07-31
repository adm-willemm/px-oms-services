using System.Linq.Expressions;

namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

public interface IRepositoryService<TEntity>
    where TEntity : class
{
    Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default);
    Task<List<TEntity>> GetAllAsync(CancellationToken token = default);
    Task<List<TEntity>> GetAllAsync(int page, int pageSize, Expression<Func<TEntity, bool>>? filter, CancellationToken token = default);
    Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default);
    Task<TEntity?> InsertAsync(TEntity model, CancellationToken token = default);
    Task<bool> InsertBulkAsync(List<TEntity> model, CancellationToken token = default);
    Task<bool> UpdateAsync(TEntity model, CancellationToken token = default);
    Task<bool> DeleteAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken token = default);
}