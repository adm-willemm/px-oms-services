using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.Data;

public partial class OMSWMSDbContext
{
    //public async Task<T?> Get<T>(Expression<Func<T, bool>> filter) where T : class
    //{
    //    return await Set<T>().FirstOrDefaultAsync(filter);
    //}
    //public async Task InsertAsync<T>(T entity) where T : class
    //{
    //    if (entity == null)
    //        throw new ArgumentNullException(nameof(entity));

    //    await Set<T>().AddAsync(entity);
    //    await SaveChangesAsync();
    //}
    //public async Task InsertAsync<T>(IEnumerable<T> entities) where T : class
    //{
    //    if (entities == null)
    //        throw new ArgumentNullException(nameof(entities));

    //    await Set<T>().AddRangeAsync(entities);
    //    await SaveChangesAsync();
    //}
    //public async Task UpdateAsync<T>(T entity) where T : class
    //{
    //    if (entity == null)
    //        throw new ArgumentNullException(nameof(entity));

    //    Set<T>().Update(entity);
    //    await SaveChangesAsync();
    //}
    //public async Task UpdateAsync<T>(IEnumerable<T> entities) where T : class
    //{
    //    if (entities == null)
    //        throw new ArgumentNullException(nameof(entities));

    //    Set<T>().UpdateRange(entities);
    //    await SaveChangesAsync();
    //}

    public async Task<T?> GetAsync<T>(Expression<Func<T, bool>> filter) where T : class
    {
        return await this.Set<T>().FirstOrDefaultAsync(filter);
    }
    //public async Task<List<T>> GetAllAsync<T>(Expression<Func<T, bool>>? filter, CancellationToken token = default) where T : class
    //{
    //    IQueryable<T> query = this.Set<T>();
    //    if (filter != null)
    //    {
    //        query = query.Where(filter);
    //    }
    //    return await query.ToListAsync(token);
    //}

    public async Task<List<T>> GetAllAsync<T>(Expression<Func<T, bool>>? filter, CancellationToken token = default) where T : class
    {
        IQueryable<T> query = this.Set<T>();
        if (filter != null)
        {
            query = query.Where(filter);
        }
        
        return await query.ToListAsync(token);
    }
    
    //public async Task<List<T>> GetAllAsync<T>(Expression<Func<T, bool>> filter, CancellationToken token = default, params Expression<Func<T, object>>[] includes) where T : class
    //{
    //    var query = this.Set<T>().AsQueryable();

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

    public async Task InsertAsync<T>(T entity, CancellationToken token = default) where T : class
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        this.Set<T>().Add(entity);
        await this.SaveChangesAsync(token);
    }
    public async Task InsertAsync<T>(IEnumerable<T> entities, CancellationToken token = default) where T : class
    {
        if (entities == null)
            throw new ArgumentNullException(nameof(entities));

        this.Set<T>().AddRange(entities);
        await this.SaveChangesAsync(token);
    }
    public async Task UpdateAsync<T>(T entity, CancellationToken token = default) where T : class
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        this.Set<T>().Update(entity);
        await this.SaveChangesAsync(token);
    }
    public async Task UpdateAsync<T>(IEnumerable<T> entities, CancellationToken token = default) where T : class
    {
        if (entities == null)
            throw new ArgumentNullException(nameof(entities));

        this.Set<T>().UpdateRange(entities);
        await this.SaveChangesAsync(token);
    }
    public async Task DeleteAsync<T>(T entity, CancellationToken token = default) where T : class
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        this.Set<T>().Remove(entity);
        await this.SaveChangesAsync(token);
    }
    public async Task DeleteAsync<T>(IEnumerable<T> entities, CancellationToken token = default) where T : class
    {
        if (entities == null)
            throw new ArgumentNullException(nameof(entities));

        this.Set<T>().RemoveRange(entities);
        await this.SaveChangesAsync(token);
    }

    #region child entity searches
    //public async Task<T> GetAsync<T>(Expression<Func<T, bool>> filter, params Expression<Func<T, object>>[] includes) where T : class
    //{
    //    var query = this.Set<T>().AsQueryable();

    //    if (includes != null)
    //    {
    //        query = includes.Aggregate(query, (current, include) => current.Include(include));
    //    }

    //    return await query.FirstOrDefaultAsync(filter);
    //}

    #endregion

}
