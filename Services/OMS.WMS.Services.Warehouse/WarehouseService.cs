
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using OMS.WMS.Data;

namespace OMS.WMS.Services.Warehouse;

public class WarehouseService : IWarehouseService
{
    private readonly AutoMapper.IMapper autoMapper;
    private readonly OMSWMSDbContext context;

    public WarehouseService(
                        AutoMapper.IMapper mpr,
                        Data.OMSWMSDbContext ctxt)
    {
        this.context = ctxt;
        this.autoMapper = mpr;
    }

    public async Task<List<Models.Entities.Warehouse>> GetAllAsync(CancellationToken token = default)
    {
        return await this.context.Warehouses
                                        .Where(m => m.IsActive)
                                        .ToListAsync(token);
    }
    public async Task<Models.Entities.Warehouse?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await this.context.Warehouses.SingleOrDefaultAsync(m => m.Id == id);
    }
    public async Task<Guid> InsertAsync(Models.Entities.Warehouse model, CancellationToken token = default)
    {
        var instance = await this.context.Warehouses.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            this.context.Warehouses.Add(model);
            await this.context.SaveChangesAsync();

            return model.Id;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }
    public async Task<bool> UpdateAsync(Models.Entities.Warehouse model, CancellationToken token = default)
    {
        var instance = await this.context.Warehouses.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            autoMapper.Map(model, instance);
            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken token = default)
    {
        var instance = await this.context.Warehouses.SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            this.context.Warehouses.Remove(instance);
            
            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }
}