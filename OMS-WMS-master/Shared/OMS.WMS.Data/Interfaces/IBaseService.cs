using OMS.WMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Data.Interfaces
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
