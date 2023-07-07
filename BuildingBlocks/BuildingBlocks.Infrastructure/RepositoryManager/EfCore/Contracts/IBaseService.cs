using BuildingBlocks.Domain.Models.Response;

namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Contracts
{
    //public interface IBaseService<TModel>
    //where TModel : class
    public interface IBaseService<TModel>
    {
        Task<List<TModel>> GetAllAsync(CancellationToken token = default);
        Task<TModel?> GetAsync(Guid id, CancellationToken token = default);

        Task<Guid> InsertAsync(TModel model, CancellationToken token = default);
        Task<bool> UpdateAsync(TModel model, CancellationToken token = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken token = default);
    }
}
