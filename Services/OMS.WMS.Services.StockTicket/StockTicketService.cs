using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Data.Services;
using OMS.WMS.Models.Entities;

namespace OMS.WMS.Services.StockTicketService;

public class StockTicketService : IStockTicketService
{
    private readonly AutoMapper.IMapper autoMapper;
    private readonly OMSWMSDbContext context;

    public StockTicketService(
                        AutoMapper.IMapper mpr,
                        Data.OMSWMSDbContext ctxt)
    {
        this.context = ctxt;
        this.autoMapper = mpr;
    }

    public async Task<List<Models.Entities.StockTicket>> GetAllAsync(CancellationToken token = default)
    {
        return await this.context.StockTickets
                                        .Where(m => m.IsActive)
                                        .ToListAsync(token);
    }
    public async Task<Models.Entities.StockTicket?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == id);
    }
    public async Task<Guid> InsertAsync(Models.Entities.StockTicket model, CancellationToken token = default)
    {
        var instance = await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            this.context.StockTickets.Add(model);
            await this.context.SaveChangesAsync();

            return model.Id;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }
    public async Task<bool> UpdateAsync(Models.Entities.StockTicket model, CancellationToken token = default)
    {
        var instance = await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            autoMapper.Map(model, instance);
            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken token = default)
    {
        var instance = await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            this.context.StockTickets.Remove(instance);

            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }
}
