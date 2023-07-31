using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Contract;

namespace OMS.WMS.WareHouse.Service.Service;

public class WarehouseService : IWarehouseService
{
    private readonly OMSWMSDbContext context;

    public WarehouseService(
                        Data.OMSWMSDbContext ctxt)
    {
        context = ctxt;
    }

    public async Task<List<BuildingBlocks.Domain.Entities.WareHouse>> GetAllAsync(CancellationToken token = default)
    {
        return await context.Warehouses
                                        .Where(m => m.IsActive)
                                        .ToListAsync(token);
    }
    public async Task<BuildingBlocks.Domain.Entities.WareHouse?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await context.Warehouses.SingleOrDefaultAsync(m => m.Id == id);
    }
    public async Task<Guid> InsertAsync(BuildingBlocks.Domain.Entities.WareHouse model, CancellationToken token = default)
    {
        var instance = await context.Warehouses.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            context.Warehouses.Add(model);
            await context.SaveChangesAsync();

            return model.Id;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }
    public async Task<bool> UpdateAsync(BuildingBlocks.Domain.Entities.WareHouse model, CancellationToken token = default)
    {
        var instance = await context.Warehouses.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            model.Adapt(instance);
            return await context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken token = default)
    {
        var instance = await context.Warehouses.SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            context.Warehouses.Remove(instance);

            return await context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }
}