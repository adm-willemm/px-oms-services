using OMS.WMS.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Data.Services
{
    public class WarehouseTypeService : IRepositoryService<Models.Entities.WarehouseType>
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

        public Task<WarehouseType?> GetAsync(Expression<Func<WarehouseType, bool>> filter, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<WarehouseType?> InsertAsync(WarehouseType model, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(WarehouseType model, CancellationToken token = default)
        {
            throw new NotImplementedException();
        }
    }
}
