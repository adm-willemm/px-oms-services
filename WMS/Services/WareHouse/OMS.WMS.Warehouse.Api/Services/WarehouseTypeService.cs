using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using System.Linq.Expressions;

namespace OMS.WMS.Warehouse.Api.Services
{
    public class WarehouseTypeService : IRepositoryService<WarehouseType>
    {
        public WarehouseTypeService()
        {
        }

        public Task<bool> DeleteAsync(Expression<Func<WarehouseType, bool>>? filter, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<List<WarehouseType>> GetAllAsync(Expression<Func<WarehouseType, bool>>? filter, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<List<WarehouseType>> GetAllAsync(CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<List<WarehouseType>> GetAllAsync(int page, int pageSize, Expression<Func<WarehouseType, bool>>? filter, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<WarehouseType?> GetAsync(Expression<Func<WarehouseType, bool>> filter, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<WarehouseType?> InsertAsync(WarehouseType model, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> InsertBulkAsync(List<WarehouseType> model, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(WarehouseType model, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }
    }
}
