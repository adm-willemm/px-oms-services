using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Models.Response;
using System.Linq.Expressions;

namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

public interface IGenericRepoService<TEntity, TDto>
    where TEntity : class, new()
    where TDto : BaseORMType<TDto, TEntity>, new()
{
    Task<List<TDto>> GetAllAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default);
    Task<List<TDto>> GetAllAsync(CancellationToken token = default);
    Task<List<TDto>> GetAllAsync(int page, int pageSize, Expression<Func<TEntity, bool>> filter, CancellationToken token = default);
    Task<TDto?> GetByIdAsync(Expression<Func<TEntity, bool>> filter, string? includeProperties = null);
    Task<TDto?> GetAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default);
    Task<PageData<TDto>> GetFilteredAndPagedAsync(
                            Expression<Func<TEntity, bool>> filter, int page,int pageSize,
                            string? includeProperties = null, string? orderBy = null);
    Task<IEnumerable<TDto>> GetPagedAsync(int page, int pageSize);
    Task<PageData<TDto>> GetFilteredAndPagedAsync(Expression<Func<TEntity, bool>> filter, int page, int pageSize);
    Task<TDto?> GetSingleAsync(Expression<Func<TEntity, bool>> filter, bool trackChanges = false, CancellationToken token = default);
    Task<TDto?> InsertAsync(TDto model, CancellationToken token = default);
    Task<bool> InsertBulkAsync(List<TDto> model, CancellationToken token = default);
    Task<bool> UpdateAsync(TDto model, CancellationToken token = default);
    Task<bool> DeleteAsync(TDto model, CancellationToken token = default);
} 