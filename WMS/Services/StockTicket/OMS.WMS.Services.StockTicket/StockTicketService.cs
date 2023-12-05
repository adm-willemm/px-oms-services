using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Services.StockTicketService;

public class StockTicketService : IStockTicketService
{
    private readonly OMSWMSDbContext context;

    public StockTicketService(
                        Data.OMSWMSDbContext ctxt)
    {
        this.context = ctxt;
    }

    public async Task<List<StockTicket>> GetAllAsync(CancellationToken token = default)
    {
        return await this.context.StockTickets
                                        .Where(m => m.IsActive)
                                        .ToListAsync(token);
    }
    public async Task<StockTicket?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == id);
    }


    public async Task<StockTicket?> GetStockTicketByJobCardId(Guid id, CancellationToken token = default)
    {
        return await this.context.StockTickets.SingleOrDefaultAsync(m => m.JobCards.Any(j => j.Id == id));
    }

    public async Task<Guid> InsertAsync(StockTicket model, CancellationToken token = default)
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
    public async Task<bool> UpdateAsync(StockTicket model, CancellationToken token = default)
    {
        var instance = await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            model.Adapt(instance);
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
