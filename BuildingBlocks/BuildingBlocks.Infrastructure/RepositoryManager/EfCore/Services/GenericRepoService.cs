using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System.Linq.Expressions;

namespace BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

public class GenericRepoService<TEntity, TDto> : IGenericRepoService<TEntity, TDto>
    where TEntity : class, new()
    where TDto : BaseDtoType<TDto, TEntity>, new()
{
    private readonly OMSWMSDbContext _context;

    public GenericRepoService(OMSWMSDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<List<TDto>> GetAllAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>().AsNoTracking();
        if (filter != null)
        {
            query = query.Where(filter);
        }

        return (await query.ToListAsync(token)).Adapt<List<TDto>>();
    }
    public async Task<List<TDto>> GetAllAsync(CancellationToken token = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        return (await query.ToListAsync(token)).Adapt<List<TDto>>();
    }
    public async Task<List<TDto>> GetAllAsync(int page, int pageSize, Expression<Func<TEntity, bool>> filter, CancellationToken token = default)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();
        if (filter != null)
        {
            query = query.Where(filter);
        }

        query.Skip((page - 1) * pageSize).Take(pageSize);

        return (await query.ToListAsync(token)).Adapt<List<TDto>>();
    }
    public async Task<TDto?> GetAsync(Expression<Func<TEntity, bool>> filter, CancellationToken token = default)
    {
        var model = await _context.Set<TEntity>()
                                .FirstOrDefaultAsync(filter, token);
        return model.Adapt<TDto>();
    }
    public async Task<TDto?> GetByIdAsync(
                                Expression<Func<TEntity, bool>> filter,
                                string? includeProperties = null)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        if (filter != null)
        {
            query = query.Where(filter);
        }
        query = SetJoins(includeProperties, query);

        return (await query.FirstOrDefaultAsync()).Adapt<TDto>();
    }
    private static IQueryable<TEntity> SetJoins(string? includeProperties, IQueryable<TEntity> query)
    {
        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            includeProperties.Split(
                    new char[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries).ForEach(prop =>
                    {
                        query = query.Include(prop);
                    });
        }

        return query;
    }
    public async Task<PageData<TDto>> GetFilteredAndPagedAsync(
                        Expression<Func<TEntity, bool>> filter, int page, int pageSize,
                        string? includeProperties = null, string? orderBy = null)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        if (filter != null)
        {
            query = query.Where(filter);
        }

        query = SetJoins(includeProperties, query);
        if (!string.IsNullOrWhiteSpace(orderBy))
        {
            query.OrderBy(a => orderBy);
        }

        int count = await query.CountAsync();
        var data = (await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync()).Adapt<List<TDto>>();

        return new PageData<TDto> { EntityData = data, TotalCount = count };
    }
    public async Task<PageData<TDto>> GetFilteredAndPagedAsync(
                        Expression<Func<TEntity, bool>> filter,
                        int page, int pageSize)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();

        if (filter != null)
        {
            query = query.Where(filter);
        }

        int count = await query.CountAsync();
        var data = (await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync()).Adapt<List<TDto>>();

        return new PageData<TDto> { EntityData = data, TotalCount = count };
    }

    public async Task<IEnumerable<TDto>> GetPagedAsync(int page, int pageSize)
    {
        return (await _context.Set<TEntity>().Skip((page - 1) * pageSize).Take(pageSize).ToListAsync()).Adapt<List<TDto>>();
    }
    public async Task<TDto?> GetSingleAsync(Expression<Func<TEntity, bool>> filter, bool trackChanges = false, CancellationToken token = default)
    {
        if (!trackChanges)
        {
            return (await _context.Set<TEntity>()
                                .Where(filter)
                                .AsNoTracking()
                                .FirstOrDefaultAsync()).Adapt<TDto>();
        }

        return (await _context.Set<TEntity>()
                                .Where(filter)
                                .FirstOrDefaultAsync(cancellationToken: token)).Adapt<TDto>();
    }
    public async Task<TDto?> InsertAsync(TDto model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        var data = model.Adapt<TEntity>();
        await _context.Set<TEntity>().AddAsync(data);
        await _context.SaveChangesAsync(token);

        return data.Adapt<TDto>();
    }
    public async Task<bool> InsertBulkAsync(List<TDto> model, CancellationToken token = default)
    {
        if (model.IsNullOrEmpty())
            throw new ArgumentNullException(nameof(model));

        await _context.Set<List<TEntity>>().AddRangeAsync(model.Adapt<List<TEntity>>());

        return await _context.SaveChangesAsync(token) > 0;
    }
    public async Task<bool> UpdateAsync(TDto model, CancellationToken token = default)
    {
        if (model == null)
        {
            throw new InvalidDataException("Cannot update a null instance!");
        }

        TEntity instance = await _context.Set<TEntity>().FindAsync(model.Id, token);
        if (instance != null)
        {
            model.Adapt(instance);
            return (await _context.SaveChangesAsync()) > 0;
        }

        return false;
    }
    public async Task<bool> DeleteAsync(TDto model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        _context.Set<TEntity>().Remove(model.Adapt<TEntity>());
        return await _context.SaveChangesAsync(token) > 0;
    }
}

