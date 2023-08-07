using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System.Linq.Expressions;

namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

public class RepositoryService<TEntity> : IRepositoryService<TEntity>
    where TEntity : class
{
    private readonly OMSWMSDbContext _context;

    public RepositoryService(OMSWMSDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<List<TEntity>> GetAllAsync(CancellationToken token = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        return await query.ToListAsync(token);
    }

    public async Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken token = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();
        if (filter != null)
        {
            query = query.Where(filter);
        }

        return await query.ToListAsync(token);
    }

    public async Task<List<TEntity>> GetAllAsync(int page, int pageSize, Expression<Func<TEntity, bool>>? filter, CancellationToken token = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();
        if (filter != null)
        {
            query = query.Where(filter);
        }

        query.Skip((page - 1) * pageSize)
             .Take(pageSize);

        return await query.ToListAsync(token);
    }

    public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default)
    {
        var model = await _context.Set<TEntity>()
                                .FirstOrDefaultAsync(filter, token);
        return model;
    }

    public async Task<TEntity?> InsertAsync(TEntity model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        await _context.Set<TEntity>().AddAsync(model);
        await _context.SaveChangesAsync(token);

        return model;
    }

    public async Task<bool> InsertBulkAsync(List<TEntity> model, CancellationToken token = default)
    {
        if (model.IsNullOrEmpty())
            throw new ArgumentNullException(nameof(model));
        
        await _context.Set<List<TEntity>>().AddRangeAsync(model);
        
        return await _context.SaveChangesAsync(token) > 0;
    }

    public async Task<bool> UpdateAsync(TEntity model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        _context.Set<TEntity>().Update(model);

        return await _context.SaveChangesAsync(token) > 0;
    }

    public async Task<bool> DeleteAsync(Expression<Func<TEntity, bool>>? filter, CancellationToken token = default)
    {
        if (filter == null)
            throw new InvalidOperationException("Must specifically target a record for deletion!");

        var model = await GetAsync(filter, token);
        if (model != null)
        {
            _context.Set<TEntity>().Remove(model);
            return await _context.SaveChangesAsync(token) > 0;
        }

        throw new InvalidDataException("No data to delete!");
    }       

    //#region child entity searches
    //public async Task<T> GetAsync(Expression<Func<T, bool>> filter, CancellationToken token = default, params Expression<Func<T, object>>[] includes)
    //{
    //    var query = _context.Set<T>().AsQueryable();

    //    if (includes != null)
    //    {
    //        query = includes.Aggregate(query, (current, include) => current.Include(include));
    //    }

    //    return await query.FirstOrDefaultAsync(filter, token);
    //}
    //public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter, CancellationToken token = default, params Expression<Func<T, object>>[] includes)
    //{
    //    var query = _context.Set<T>().AsQueryable();

    //    if (includes != null)
    //    {
    //        query = includes.Aggregate(query, (current, include) => current.Include(include));
    //    }

    //    if (filter != null)
    //    {
    //        query = query.Where(filter);
    //    }

    //    return await query.ToListAsync(token);
    //}

    //#endregion
}

