using BuildingBlocks.Domain.Models.Response;
using System.Linq.Expressions;

namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

public interface IRepositoryService<TEntity>
    where TEntity : class
{
    Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default);
    Task<List<TEntity>> GetAllAsync(CancellationToken token = default);
    Task<List<TEntity>> GetAllAsync(int page, int pageSize, Expression<Func<TEntity, bool>> filter, CancellationToken token = default);
    Task<TEntity?> GetByIdAsync(
    Expression<Func<TEntity, bool>> filter,
    string? includeProperties = null);
    Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default);
    Task<PageData<TEntity>> GetFilteredAndPagedAsync(
        Expression<Func<TEntity, bool>> filter,
        int page,
        int pageSize,
        string? includeProperties = null,
        string? orderBy = null);
    Task<TEntity?> InsertAsync(TEntity model, CancellationToken token = default);
    Task<bool> InsertBulkAsync(List<TEntity> model, CancellationToken token = default);
    Task<bool> UpdateAsync(TEntity model, CancellationToken token = default);
    Task<bool> DeleteAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken token = default);
    Task<int> CreateAsync(TEntity model);
    Task<IEnumerable<TEntity>> GetPagedAsync(int page, int pageSize);
    Task<PageData<TEntity>> GetFilteredAndPagedAsync(Expression<Func<TEntity, bool>> filter, int page, int pageSize);
    Task<TEntity?> GetSingleAsync(Expression<Func<TEntity, bool>> filter, bool trackChanges = false, CancellationToken token = default);
    Task<bool> UpdateEntityAsync(TEntity entity);
} 