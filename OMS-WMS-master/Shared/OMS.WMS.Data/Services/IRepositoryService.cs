using OMS.WMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Data.Services;

public interface IRepositoryService<TEntity>
    where TEntity : class
{
    Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken token = default);
    Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default);

    Task<TEntity?> InsertAsync(TEntity model, CancellationToken token = default);
    Task<bool> UpdateAsync(TEntity model, CancellationToken token = default);
    Task<bool> DeleteAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken token = default);
}
