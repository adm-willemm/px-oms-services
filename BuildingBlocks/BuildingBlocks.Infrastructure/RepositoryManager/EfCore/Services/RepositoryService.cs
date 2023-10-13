using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System.Linq;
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

    public async Task<List<TEntity>> GetAllAsync(int page, int pageSize, Expression<Func<TEntity, bool>> filter, CancellationToken token = default)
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
    public async Task<TEntity?> GetSingleAsync(Expression<Func<TEntity, bool>> filter, bool trackChanges = false, CancellationToken token = default)
    {
        if (!trackChanges)
        {
            return await _context.Set<TEntity>()
                                .Where(filter).AsNoTracking().FirstOrDefaultAsync();
        }
        return await _context.Set<TEntity>()
                                .Where(filter).FirstOrDefaultAsync(cancellationToken: token);
    }

    public async Task<TEntity?> InsertAsync(TEntity model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        await _context.Set<TEntity>().AddAsync(model);
        await _context.SaveChangesAsync(token);

        return model;
    }

    public async Task<int> CreateAsync(TEntity model) 
    {
        if (model.IsNull())
            throw new ArgumentNullException(nameof(model));

        await _context.Set<TEntity>().AddAsync(model);
        return await _context.SaveChangesAsync();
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

    public async Task<bool> UpdateEntityAsync(TEntity entity)
    {
        //var result = await Task.Run(() => _context.Set<TEntity>().Update(entity).Entity);
        var result = _context.Set<TEntity>().Update(entity);
        return await _context.SaveChangesAsync() > 0;
    }

    //public async Task<bool> UpdateAsync<TKey>(TEntity model, TKey Id)
    //{
    //    if (model == null)
    //        throw new ArgumentNullException(nameof(model));


    //    if (existingEntity != null)
    //    {
    //        //_context.Entry(existingEntity).CurrentValues.SetValues(model);
    //        _context.Set<TEntity>().Update(model);
    //        return await _context.SaveChangesAsync() > 0;
    //    }

    //    return false;
    //}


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

    public async Task<IEnumerable<TEntity>> GetPagedAsync(int page, int pageSize)
    {
        return await _context.Set<TEntity>().Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(
    Expression<Func<TEntity, bool>> filter,
    string? includeProperties = null)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        if (filter != null)
        {
            query = query.Where(filter);
        }

        // Include related entities
        query = SetJoins(includeProperties, query);
        return await query.FirstOrDefaultAsync();
    }

    public async Task<PageData<TEntity>> GetFilteredAndPagedAsync(
        Expression<Func<TEntity, bool>> filter,
        int page,
        int pageSize,
        string? includeProperties = null,
        string? orderBy = null)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        int countQuery = 0;

        // Exclude deleted items from the query if the IsDeleted property exists
        if (typeof(TEntity).GetProperty("IsDeleted") != null)
        {
            countQuery = await query.Where(e => EF.Property<bool?>(e, "IsDeleted") != true).CountAsync(); 
        }

        if (filter != null)
        {
            query = query.Where(filter);
        }

        // Include related entities
        query = SetJoins(includeProperties, query);

        if (!string.IsNullOrWhiteSpace(orderBy))
        {
            query.OrderBy(a => orderBy);
        } 
        return new PageData<TEntity> { EntityData = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(), TotalCount = countQuery };
    }

    private static IQueryable<TEntity> SetJoins(string? includeProperties, IQueryable<TEntity> query)
    {
        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }
        }

        return query;
    }

    public async Task<PageData<TEntity>> GetFilteredAndPagedAsync(Expression<Func<TEntity, bool>> filter, int page, int pageSize)
    {
        var query = _context.Set<TEntity>();
        int countQuery = 0;
        // Exclude deleted items from the query if the IsDeleted property exists
        if (typeof(TEntity).GetProperty("IsDeleted") != null)
        {
            countQuery = await query.Where(e => EF.Property<bool?>(e, "IsDeleted") != true).CountAsync();
        }
        return new PageData<TEntity> { EntityData = await query.Where(filter).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(), TotalCount = countQuery };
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

