using BuildingBlocks.Domain.Entities;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using System.Linq.Expressions;

namespace OMS.WMS.WareHouse.Service.Core.Implementation
{
    public class WarehouseTypeService : IWarehouseTypeService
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
