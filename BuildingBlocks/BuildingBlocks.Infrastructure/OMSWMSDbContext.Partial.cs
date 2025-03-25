
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace OMS.WMS.Data;

public partial class OMSWMSDbContext
{
    public virtual DbSet<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> ProcessWorkflowProcedureResult { get; set; }
    public virtual DbSet<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse> GetApprovalsForUserResponse { get; set; }

    /// <summary>
    /// NB! DO NOT REMOVE!
    /// to prevent overwriting during context regeneration...
    /// </summary>
    /// <param name="modelBuilder">modelBuilder instance</param>
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse>().HasNoKey();
        modelBuilder.Entity<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse>().HasNoKey();
    }

    public async Task<T?> GetAsync<T>(Expression<Func<T, bool>> filter) where T : class
    {
        return await this.Set<T>().FirstOrDefaultAsync(filter);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLazyLoadingProxies(false);
    }

    public async Task<List<T>> GetAllAsync<T>(Expression<Func<T, bool>>? filter, CancellationToken token = default) where T : class
    {
        IQueryable<T> query = this.Set<T>();
        if (filter != null)
        {
            query = query.Where(filter);
        }

        return await query.ToListAsync(token);
    }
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

    [DbFunction("fn_GetNextTellerNumber", "dbo")]
    public static string fn_GetNextTellerNumber(string input)
    {
        throw new NotImplementedException();
    }

    [DbFunction("fn_GetNextTerminalNumber", "dbo")]
    public static string fn_GetNextTerminalNumber(string input)
    {
        throw new NotImplementedException();
    }

}
